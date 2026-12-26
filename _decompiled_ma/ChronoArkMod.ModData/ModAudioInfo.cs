using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod.ModEditor;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ChronoArkMod.ModData;

public class ModAudioInfo
{
	public class ModAudio
	{
		public string Name;

		public string path;

		public string AssetBundlePath;

		public bool Loop;

		[JsonIgnore]
		public ModInfo modInfo;

		[JsonIgnore]
		public AudioSource source;

		[JsonIgnore]
		public string assetkey;

		[JsonIgnore]
		public DynamicSoundGroup soundGroup;

		[JsonIgnore]
		public DynamicGroupVariation groupVariation;

		public string Bus = "SE";

		public void init()
		{
			if (path.IsNullOrEmpty())
			{
				return;
			}
			soundGroup = Object.Instantiate(groupprefab);
			Object.DontDestroyOnLoad(soundGroup);
			soundGroup.name = Name;
			groupVariation = Object.Instantiate(variationprefab);
			Object.DontDestroyOnLoad(groupVariation);
			groupVariation.name = Name;
			soundGroup.groupVariations.Add(groupVariation);
			soundGroup.busName = Bus;
			source = groupVariation.GetComponent<AudioSource>();
			source.loop = Loop;
			if (!AssetBundlePath.IsNullOrEmpty())
			{
				assetkey = modInfo.assetInfo.ObjectFromAsset<AudioClip>(AssetBundlePath, path);
				AsyncOperationHandle<AudioClip> asyncOperationHandle = Addressables.LoadAssetAsync<AudioClip>(assetkey);
				asyncOperationHandle.Completed += delegate(AsyncOperationHandle<AudioClip> handle)
				{
					source.clip = handle.Result;
					CreateSoundGroup();
				};
			}
			else
			{
				SaveManager.savemanager.StartCoroutine(LoadAudioClip(Path.Combine(modInfo.assetInfo.AssetDirectory, path).PathFix()));
			}
		}

		private IEnumerator LoadAudioClip(string path)
		{
			path = "file:///" + path;
			UnityWebRequest unityWebRequest = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.UNKNOWN);
			yield return unityWebRequest.SendWebRequest();
			if (unityWebRequest.isHttpError || unityWebRequest.isNetworkError)
			{
				Debug.Log("Error: " + path);
				yield break;
			}
			source.clip = DownloadHandlerAudioClip.GetContent(unityWebRequest);
			CreateSoundGroup();
		}

		public void Destroy()
		{
			if (soundGroup?.gameObject != null)
			{
				Object.Destroy(soundGroup.gameObject);
			}
			if (groupVariation?.gameObject != null)
			{
				Object.Destroy(groupVariation.gameObject);
			}
			MasterAudio.DeleteSoundGroup(Name);
		}

		public void CreateSoundGroup()
		{
			if (MasterAudio.CreateSoundGroup(soundGroup, Name) != null)
			{
				Debug.Log("SoundGroupLoaded: " + Name);
			}
			else
			{
				Debug.Log("SoundGroupError: " + Name);
			}
		}
	}

	public enum AudioMixerType
	{
		SFX,
		BGM,
		FieldBGM,
		BattleBGM
	}

	public ModInfo info;

	public Dictionary<string, ModAudio> audios = new Dictionary<string, ModAudio>();

	private static DynamicSoundGroup _groupprefab;

	private static DynamicGroupVariation _variationprefab;

	public static DynamicSoundGroup groupprefab
	{
		get
		{
			if (_groupprefab == null)
			{
				_groupprefab = Resources.FindObjectsOfTypeAll<DynamicSoundGroup>().ToList().Find((DynamicSoundGroup x) => x.name == "DynamicSoundGroup");
			}
			if (_groupprefab == null && ModEditorV2.instance != null)
			{
				_groupprefab = ModEditorV2.instance.groupprefab.GetComponent<DynamicSoundGroup>();
			}
			return _groupprefab;
		}
	}

	public static DynamicGroupVariation variationprefab
	{
		get
		{
			if (_variationprefab == null)
			{
				_variationprefab = Resources.FindObjectsOfTypeAll<DynamicGroupVariation>().ToList().Find((DynamicGroupVariation x) => x.name == "DynamicGroupVariation");
			}
			if (_variationprefab == null && ModEditorV2.instance != null)
			{
				_variationprefab = ModEditorV2.instance.variationprefab.GetComponent<DynamicGroupVariation>();
			}
			return _variationprefab;
		}
	}

	public ModAudioInfo(ModInfo modinfo)
	{
		info = modinfo;
	}

	public void init()
	{
		UnLoad();
		Directory.CreateDirectory(Path.Combine(info.DirectoryName, "Audio"));
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(info.DirectoryName, "Audio"));
		new Dictionary<string, object>();
		FileInfo[] files = directoryInfo.GetFiles("*.json");
		for (int i = 0; i < files.Length; i++)
		{
			ModAudio modAudio = JsonConvert.DeserializeObject<ModAudio>(File.ReadAllText(files[i].FullName));
			modAudio.modInfo = info;
			modAudio.init();
			audios.Add(modAudio.Name, modAudio);
		}
	}

	public void UnLoad()
	{
		foreach (ModAudio value in audios.Values)
		{
			value.Destroy();
		}
		audios.Clear();
	}
}
