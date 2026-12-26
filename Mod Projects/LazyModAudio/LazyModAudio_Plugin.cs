using ChronoArkMod;
using ChronoArkMod.ModData;
using ChronoArkMod.Plugin;
using DarkTonic.MasterAudio;
using HarmonyLib;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

namespace LazyModAudio
{
    [PluginConfig("LazyModAudio", "Feiyap", "1.0.0")]
    public class LazyModAudio_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Initialize()
        {
            harmony = new Harmony(GetGuid());
            harmony.PatchAll();

            MethodInfo playAtVolume = AccessTools.Method(typeof(MasterAudio), "PlaySoundAtVolume");
            if (playAtVolume != null)
            {
                harmony.Patch(
                    playAtVolume,
                    prefix: new HarmonyMethod(typeof(ModAudioLazyLoader), "PlaySoundAtVolumePrefix"));
            }
            else
            {
                Debug.LogError("[LazyModAudio] 未找到 MasterAudio.PlaySoundAtVolume，部分播放路径可能无法触发延迟加载。");
            }

            ModAudioLazyLoader.RefreshAlreadyLoadedMods(ModId);
        }

        public override void Dispose()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
            }

            ModAudioLazyLoader.Clear();
        }
    }

    /// <summary>
    /// 延迟加载 MOD 音频：MOD 启用时只登记 JSON，首次 PlaySound 时再同步加载 Clip 并注册 MasterAudio。
    /// </summary>
    internal static class ModAudioLazyLoader
    {
        private static readonly Dictionary<string, ModAudioInfo.ModAudio> PendingByName =
            new Dictionary<string, ModAudioInfo.ModAudio>();

        private static readonly HashSet<ModAudioInfo.ModAudio> LoadedInstances =
            new HashSet<ModAudioInfo.ModAudio>();

        public static void PlaySoundAtVolumePrefix(string sType)
        {
            EnsureLoaded(sType);
        }

        public static void RegisterPending(ModAudioInfo.ModAudio audio)
        {
            if (audio == null || string.IsNullOrEmpty(audio.Name))
            {
                return;
            }

            PendingByName[audio.Name] = audio;
        }

        public static void UnregisterMod(ModAudioInfo audioInfo)
        {
            if (audioInfo == null || audioInfo.info == null)
            {
                return;
            }

            List<string> keysToRemove = new List<string>();
            foreach (KeyValuePair<string, ModAudioInfo.ModAudio> pair in PendingByName)
            {
                if (pair.Value != null && pair.Value.modInfo == audioInfo.info)
                {
                    keysToRemove.Add(pair.Key);
                    LoadedInstances.Remove(pair.Value);
                }
            }

            foreach (string key in keysToRemove)
            {
                PendingByName.Remove(key);
            }
        }

        public static void Clear()
        {
            PendingByName.Clear();
            LoadedInstances.Clear();
        }

        public static void RefreshAlreadyLoadedMods(string selfModId)
        {
            foreach (string modId in ModManager.LoadedMods.ToArray())
            {
                if (modId == selfModId)
                {
                    continue;
                }

                ModInfo modInfo = ModManager.getModInfo(modId);
                modInfo.audioinfo.UnLoad();
                modInfo.audioinfo.init();
            }
        }

        public static void EnsureLoaded(string soundName)
        {
            if (string.IsNullOrEmpty(soundName) || MasterAudio.SoundGroupExists(soundName))
            {
                return;
            }

            ModAudioInfo.ModAudio audio;
            if (!PendingByName.TryGetValue(soundName, out audio))
            {
                return;
            }

            LoadSync(audio);
        }

        private static void LoadSync(ModAudioInfo.ModAudio audio)
        {
            lock (audio)
            {
                if (MasterAudio.SoundGroupExists(audio.Name) || LoadedInstances.Contains(audio))
                {
                    return;
                }

                if (!LoadModAudioCore(audio))
                {
                    return;
                }

                LoadedInstances.Add(audio);
            }
        }

        private static bool LoadModAudioCore(ModAudioInfo.ModAudio audio)
        {
            if (audio.path.IsNullOrEmpty())
            {
                return false;
            }

            audio.soundGroup = Object.Instantiate(ModAudioInfo.groupprefab);
            Object.DontDestroyOnLoad(audio.soundGroup);
            audio.soundGroup.name = audio.Name;

            audio.groupVariation = Object.Instantiate(ModAudioInfo.variationprefab);
            Object.DontDestroyOnLoad(audio.groupVariation);
            audio.groupVariation.name = audio.Name;

            audio.soundGroup.groupVariations.Add(audio.groupVariation);
            audio.soundGroup.busName = audio.Bus;

            audio.source = audio.groupVariation.GetComponent<AudioSource>();
            audio.source.loop = audio.Loop;

            AudioClip clip = LoadClip(audio);
            if (clip == null)
            {
                Debug.LogWarning("[LazyModAudio] 音频加载失败: " + audio.Name);
                CleanupFailedLoad(audio);
                return false;
            }

            audio.source.clip = clip;

            if (MasterAudio.CreateSoundGroup(audio.soundGroup, audio.Name) != null)
            {
                Debug.Log("[LazyModAudio] SoundGroupLoaded: " + audio.Name);
                return true;
            }

            Debug.LogWarning("[LazyModAudio] CreateSoundGroup 失败: " + audio.Name);
            CleanupFailedLoad(audio);
            return false;
        }

        private static AudioClip LoadClip(ModAudioInfo.ModAudio audio)
        {
            if (!audio.AssetBundlePath.IsNullOrEmpty())
            {
                return audio.modInfo.assetInfo.LoadFromAsset<AudioClip>(audio.AssetBundlePath, audio.path);
            }

            return LoadAudioClipSync(ResolveAudioFilePath(audio));
        }

        private static string ResolveAudioFilePath(ModAudioInfo.ModAudio audio)
        {
            string assetsPath = Path.Combine(audio.modInfo.assetInfo.AssetDirectory, audio.path).PathFix();
            if (File.Exists(assetsPath))
            {
                return assetsPath;
            }

            string modRootPath = Path.Combine(audio.modInfo.DirectoryName, audio.path).PathFix();
            if (File.Exists(modRootPath))
            {
                return modRootPath;
            }

            return assetsPath;
        }

        private static AudioClip LoadAudioClipSync(string path)
        {
            string uri = "file:///" + path;
            UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.UNKNOWN);
            try
            {
                request.SendWebRequest();
                while (!request.isDone)
                {
                }

                if (request.isHttpError || request.isNetworkError)
                {
                    Debug.LogError("[LazyModAudio] 读取音频失败: " + path);
                    return null;
                }

                return DownloadHandlerAudioClip.GetContent(request);
            }
            finally
            {
                request.Dispose();
            }
        }

        private static void CleanupFailedLoad(ModAudioInfo.ModAudio audio)
        {
            if (audio.soundGroup != null && audio.soundGroup.gameObject != null)
            {
                Object.Destroy(audio.soundGroup.gameObject);
            }

            if (audio.groupVariation != null && audio.groupVariation.gameObject != null)
            {
                Object.Destroy(audio.groupVariation.gameObject);
            }

            audio.soundGroup = null;
            audio.groupVariation = null;
            audio.source = null;
        }
    }

    [HarmonyPatch(typeof(ModAudioInfo), "init")]
    internal static class ModAudioInfo_Init_Patch
    {
        private static bool Prefix(ModAudioInfo __instance)
        {
            __instance.UnLoad();

            Directory.CreateDirectory(Path.Combine(__instance.info.DirectoryName, "Audio"));
            DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(__instance.info.DirectoryName, "Audio"));
            FileInfo[] files = directoryInfo.GetFiles("*.json");

            for (int i = 0; i < files.Length; i++)
            {
                ModAudioInfo.ModAudio modAudio =
                    Newtonsoft.Json.JsonConvert.DeserializeObject<ModAudioInfo.ModAudio>(
                        File.ReadAllText(files[i].FullName));

                modAudio.modInfo = __instance.info;
                ModAudioLazyLoader.RegisterPending(modAudio);
                __instance.audios.Add(modAudio.Name, modAudio);
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(ModAudioInfo), "UnLoad")]
    internal static class ModAudioInfo_UnLoad_Patch
    {
        private static void Prefix(ModAudioInfo __instance)
        {
            ModAudioLazyLoader.UnregisterMod(__instance);
        }
    }
}
