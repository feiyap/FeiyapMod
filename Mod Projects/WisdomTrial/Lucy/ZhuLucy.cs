using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ChronoArkMod;
using HarmonyLib;
using Spine.Unity;
using UnityEngine;

namespace WisdomTrial
{
    /// <summary>
    /// 猪露西：用独立的 Spine 替换地图上的露西，并作为可解锁皮肤挂进皮肤列表。
    /// </summary>
    public static class ZhuLucy
    {
        public const string SkinKey = "ZhuLucy";

        public const string UnlockId = "ZhuLucy";

        public const string Wait = "ZhuLucy_Wait";

        public const string Walk = "ZhuLucy_Walk";

        public const string IdleSleep = "ZhuLucy_Sleep";

        public const string IdleSleepLoop = "ZhuLucy_SleepLoop";

        public const string WakeUp = "ZhuLucy_WakeUp_a_140";

        public const string WakeUpAlt = "ZhuLucy_WakeUp_a_110";

        public const string WakeUpLegacy = "ZhuLucy_WakeUp";

        private const string FallbackDir = @"H:\CAMod\智慧试炼\ZhuLucySpineV2.1";

        private const string PortraitFallback = @"H:\CAMod\智慧试炼\ZhuLucy.png";

        private const float SpineScale = 0.8f;

        // 猪露西骨架四足重心相对 root 偏右偏高，加载时校准 root 使其与脚底阴影居中贴合（Spine 像素单位）。
        private const float SpineOffsetX = -46f;

        private const float SpineOffsetY = -26f;

        // 猪露西为宽体四足，相对原版露西 Shadow 的缩放倍率与本地位置偏移。
        private const float ShadowScaleMulX = 1.85f;

        private const float ShadowScaleMulY = 1.55f;

        private static readonly Vector3 ShadowOffset = Vector3.zero;

        private struct ShadowState
        {
            public Vector3 LocalPosition;

            public Vector3 LocalScale;
        }

        private static readonly Dictionary<int, ShadowState> savedShadows = new Dictionary<int, ShadowState>();

        private static SkeletonDataAsset pigAsset;

        private static Sprite portrait;

        // 原版 LucyM/Lucy 槽位立绘标准画布尺寸（与 Lucy_Swimsuit / Lucy_Casino 一致）。
        // 屏幕左下角可见区域对应此画布的 x=[105, 370]、距顶 y=[0, 322]。
        private const int PortraitCanvasWidth = 370;

        private const int PortraitCanvasHeight = 1055;

        // 略微放大靠左贴边构图：猪头与前半身占满左下角，猪背和尾巴自然延伸出屏幕左边界。
        private const int PortraitDrawX = 0;

        private const int PortraitDrawTop = 65;

        private const int PortraitDrawWidth = 362;

        // ZhuLucy_WakeUp 总长 3.70s：0~2.03s 躺睡动耳，2.03~2.80s 翻身坐起并睁眼。
        private const float SleepLoopEnd = 1.9f;

        // 普通起床（LucyWakeUp 中 "wake up" 到黑屏约 1.85s）起播偏移。
        private const float WakeUpStartTime = 1.65f;

        // 噩梦惊醒（LucyDreamWakeUp 中 "wake up2" 到黑屏约 1.06s）起播偏移与倍速。
        private const float DreamWakeStartTime = 1.85f;

        private const float DreamWakeTimeScale = 1.25f;

        // 其他过场起身（"get up"）起播偏移。
        private const float GetUpStartTime = 1.55f;

        // 地图上原地待机超过该秒数后，自动趴下打瞌睡（播 ZhuLucy_Sleep → ZhuLucy_SleepLoop）。
        private const float IdleSleepDelay = 10f;

        private static readonly FieldInfo SpineAnimNameField = AccessTools.Field(typeof(SkeletonAnimation), "_animationName");

        public static string ModDirectory { get; set; }

        public static void RegisterSkinKey()
        {
            if (!CharacterSkinData._lucySkinKeys.Contains(SkinKey))
            {
                CharacterSkinData._lucySkinKeys.Add(SkinKey);
            }
        }

        public static bool IsUnlocked()
        {
            return true;
        }

        /// <summary>
        /// 兼容旧调用：猪露西默认已解锁，只需确保皮肤键已注册。
        /// </summary>
        public static void Unlock()
        {
            RegisterSkinKey();
        }

        /// <summary>
        /// 立刻把地图上的露西换成猪露西，并记到存档里。
        /// </summary>
        public static void Become()
        {
            RegisterSkinKey();
            SaveManager.NowData.LucySkin = SkinKey;
            PlayerController player = FieldSystem.instance != null ? FieldSystem.instance.Playercontrol : null;
            Apply(player);
            RefreshPortraits();
            SaveManager.savemanager.Save();
        }

        /// <summary>
        /// 将猪露西立绘注册进原版 SkinSystem，使领地与战斗左下角头像走原生 UI 管线切换。
        /// </summary>
        public static void EnsurePortraitRegistered(SkinSystem skin)
        {
            if (skin == null || !skin.Lucy)
            {
                return;
            }

            Sprite sprite = LoadPortrait();
            if (sprite == null)
            {
                return;
            }

            if (skin.SkinNames == null)
            {
                skin.SkinNames = new List<string>();
            }

            if (skin.Skins == null)
            {
                skin.Skins = new List<Sprite>();
            }

            while (skin.Skins.Count < skin.SkinNames.Count)
            {
                skin.Skins.Add(skin.NomalSkin);
            }

            int index = skin.SkinNames.IndexOf(SkinKey);
            if (index >= 0)
            {
                skin.Skins[index] = sprite;
                return;
            }

            skin.SkinNames.Add(SkinKey);
            skin.Skins.Add(sprite);
        }

        private static void RefreshPortraits()
        {
            SkinSystem[] systems = UnityEngine.Object.FindObjectsOfType<SkinSystem>();
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].SkinUpdate();
            }

            if (FieldSystem.instance != null && FieldSystem.instance.LucyM != null && FieldSystem.instance.LucyM.Skin != null)
            {
                FieldSystem.instance.LucyM.Skin.SkinUpdate();
            }

            if (BattleSystem.instance != null && BattleSystem.instance.lucyM != null && BattleSystem.instance.lucyM.Skin != null)
            {
                BattleSystem.instance.lucyM.Skin.SkinUpdate();
            }
        }

        private static Sprite LoadPortrait()
        {
            if (portrait != null)
            {
                return portrait;
            }

            string path = FindPortrait();
            if (path == null)
            {
                Debug.LogError("找不到猪露西立绘 ZhuLucy.png。");
                return null;
            }

            Texture2D source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!source.LoadImage(File.ReadAllBytes(path)))
            {
                UnityEngine.Object.Destroy(source);
                Debug.LogError("猪露西立绘读取失败：" + path);
                return null;
            }

            Texture2D canvas = BuildPortraitCanvasTexture(source);
            UnityEngine.Object.Destroy(source);
            portrait = Sprite.Create(
                canvas,
                new Rect(0f, 0f, PortraitCanvasWidth, PortraitCanvasHeight),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect);
            portrait.name = "ZhuLucy";
            return portrait;
        }

        /// <summary>
        /// 将 ZhuLucy.png 按预乘 Alpha 双线性缩放到与原版立绘同规格的 370×1055 透明画布顶部可见区域。
        /// </summary>
        private static Texture2D BuildPortraitCanvasTexture(Texture2D source)
        {
            int srcW = source.width;
            int srcH = source.height;
            Color[] srcPixels = source.GetPixels();
            Color[] dstPixels = new Color[PortraitCanvasWidth * PortraitCanvasHeight];

            int drawW = PortraitDrawWidth;
            int drawH = Mathf.Max(1, Mathf.RoundToInt(drawW * (float)srcH / Mathf.Max(1, srcW)));
            int startX = PortraitDrawX;
            int startYFromBottom = PortraitCanvasHeight - PortraitDrawTop - drawH;

            for (int dy = 0; dy < drawH; dy++)
            {
                int dstY = startYFromBottom + dy;
                if (dstY < 0 || dstY >= PortraitCanvasHeight)
                {
                    continue;
                }

                float sy = ((dy + 0.5f) / drawH) * srcH - 0.5f;
                int y0 = Mathf.Clamp(Mathf.FloorToInt(sy), 0, srcH - 1);
                int y1 = Mathf.Clamp(y0 + 1, 0, srcH - 1);
                float ty = Mathf.Clamp01(sy - y0);

                int dstRow = dstY * PortraitCanvasWidth;
                int srcRow0 = y0 * srcW;
                int srcRow1 = y1 * srcW;

                for (int dx = 0; dx < drawW; dx++)
                {
                    int dstX = startX + dx;
                    if (dstX < 0 || dstX >= PortraitCanvasWidth)
                    {
                        continue;
                    }

                    float sx = ((dx + 0.5f) / drawW) * srcW - 0.5f;
                    int x0 = Mathf.Clamp(Mathf.FloorToInt(sx), 0, srcW - 1);
                    int x1 = Mathf.Clamp(x0 + 1, 0, srcW - 1);
                    float tx = Mathf.Clamp01(sx - x0);

                    Color c00 = srcPixels[srcRow0 + x0];
                    Color c10 = srcPixels[srcRow0 + x1];
                    Color c01 = srcPixels[srcRow1 + x0];
                    Color c11 = srcPixels[srcRow1 + x1];

                    float w00 = (1f - tx) * (1f - ty);
                    float w10 = tx * (1f - ty);
                    float w01 = (1f - tx) * ty;
                    float w11 = tx * ty;

                    float a = c00.a * w00 + c10.a * w10 + c01.a * w01 + c11.a * w11;
                    if (a <= 0.0001f)
                    {
                        continue;
                    }

                    float r = (c00.r * c00.a * w00 + c10.r * c10.a * w10 + c01.r * c01.a * w01 + c11.r * c11.a * w11) / a;
                    float g = (c00.g * c00.a * w00 + c10.g * c10.a * w10 + c01.g * c01.a * w01 + c11.g * c11.a * w11) / a;
                    float b = (c00.b * c00.a * w00 + c10.b * c10.a * w10 + c01.b * c01.a * w01 + c11.b * c11.a * w11) / a;
                    dstPixels[dstRow + dstX] = new Color(r, g, b, a);
                }
            }

            Texture2D canvas = new Texture2D(PortraitCanvasWidth, PortraitCanvasHeight, TextureFormat.RGBA32, false);
            canvas.name = "ZhuLucyPortraitCanvasTex";
            canvas.filterMode = FilterMode.Bilinear;
            canvas.wrapMode = TextureWrapMode.Clamp;
            canvas.SetPixels(dstPixels);
            canvas.Apply(false, false);
            return canvas;
        }

        private static string FindPortrait()
        {
            string modDir = ModDirectory;
            if (string.IsNullOrEmpty(modDir))
            {
                var info = ModManager.getModInfo("WisdomTrial");
                if (info != null)
                {
                    modDir = info.DirectoryName;
                }
            }

            if (!string.IsNullOrEmpty(modDir))
            {
                string inMod = Path.Combine(modDir, "Assets", "ZhuLucy.png");
                if (File.Exists(inMod))
                {
                    return inMod;
                }
            }

            if (File.Exists(PortraitFallback))
            {
                return PortraitFallback;
            }

            return null;
        }

        public static void Apply(PlayerController player)
        {
            if (player == null || player.Spinedata == null)
            {
                return;
            }

            try
            {
                SkeletonDataAsset asset = LoadAsset(player);
                if (asset == null)
                {
                    return;
                }

                SkeletonAnimation spine = player.Spinedata;
                bool keepBedSleep = inBedSleep;
                bool alreadyPigWake = spine.skeletonDataAsset == asset && IsPlayingWakeUp(spine);
                if (alreadyPigWake)
                {
                    ApplyShadow(player);
                    return;
                }

                if (spine.state != null)
                {
                    // 旧的 standing 动画槽位对不上猪的骨架，换骨架前先清掉。
                    spine.state.ClearTracks();
                }

                spine.skeletonDataAsset = asset;
                spine.initialSkinName = "default";
                spine.Initialize(true);
                if (spine.state != null)
                {
                    spine.state.Event -= player.Event;
                    spine.state.Event += player.Event;
                }

                if (keepBedSleep)
                {
                    inIdleSleep = false;
                    idleSeconds = 0f;
                    PlayWakeSegment(spine, true, 0f, SleepLoopEnd, 1f, false);
                }
                else
                {
                    inIdleSleep = false;
                    idleSeconds = 0f;
                    spine.loop = true;
                    spine.AnimationName = Wait;
                }

                ApplyShadow(player);
            }
            catch (Exception ex)
            {
                Debug.LogError("猪露西 Spine 加载失败：" + ex);
            }
        }

        /// <summary>
        /// 调整玩家脚底 Shadow 尺寸以匹配猪露西的四足宽度，并缓存原版参数以便还原。
        /// </summary>
        public static void ApplyShadow(PlayerController player)
        {
            Transform shadow = FindShadow(player);
            if (shadow == null)
            {
                return;
            }

            int id = shadow.GetInstanceID();
            if (!savedShadows.TryGetValue(id, out ShadowState original))
            {
                original = new ShadowState
                {
                    LocalPosition = shadow.localPosition,
                    LocalScale = shadow.localScale
                };
                savedShadows[id] = original;
            }

            shadow.localPosition = original.LocalPosition + ShadowOffset;
            shadow.localScale = new Vector3(
                original.LocalScale.x * ShadowScaleMulX,
                original.LocalScale.y * ShadowScaleMulY,
                original.LocalScale.z);
        }

        /// <summary>
        /// 切回原版露西或其他角色骨骼时，还原脚底 Shadow 的初始位置与缩放。
        /// </summary>
        public static void RestoreShadow(PlayerController player)
        {
            Transform shadow = FindShadow(player);
            if (shadow == null)
            {
                return;
            }

            int id = shadow.GetInstanceID();
            if (savedShadows.TryGetValue(id, out ShadowState original))
            {
                shadow.localPosition = original.LocalPosition;
                shadow.localScale = original.LocalScale;
            }
        }

        private static Transform FindShadow(PlayerController player)
        {
            return player != null ? player.transform.Find("Shadow") : null;
        }

        /// <summary>
        /// 换回原版露西骨架，让随后的原版换肤能找到 skin_1 这些皮肤。
        /// </summary>
        public static void RestoreBeforeVanilla(string skinKey)
        {
            inBedSleep = false;
            inIdleSleep = false;
            idleSeconds = 0f;
            PlayerController player = FieldSystem.instance != null ? FieldSystem.instance.Playercontrol : null;
            if (player == null)
            {
                return;
            }

            RestoreShadow(player);
            if (player.Spinedata == null || pigAsset == null)
            {
                return;
            }

            if (player.Spinedata.skeletonDataAsset != pigAsset)
            {
                return;
            }

            player.Spinedata.skeletonDataAsset = FieldSystem.instance.LucySpineData;
            player.Spinedata.initialSkinName = string.IsNullOrEmpty(skinKey) ? "skin_1" : skinKey;
        }

        private static bool applyingWake;

        private static bool inBedSleep;

        private static bool inCutsceneAniChange;

        private static bool inIdleSleep;

        private static float idleSeconds;

        private static bool IsPigSkin()
        {
            return SaveManager.NowData != null && SaveManager.NowData.LucySkin == SkinKey;
        }

        private static bool IsSpecialWakeAnim(string name)
        {
            return name == "sleeping" || name == "wake up" || name == "wake up2" || name == "get up";
        }

        private static bool IsWakeUpAnimName(string name)
        {
            return name == WakeUp || name == WakeUpAlt || name == WakeUpLegacy;
        }

        private static string ResolveWakeUpName(Spine.SkeletonData data)
        {
            if (data != null)
            {
                if (data.FindAnimation(WakeUp) != null)
                {
                    return WakeUp;
                }

                if (data.FindAnimation(WakeUpAlt) != null)
                {
                    return WakeUpAlt;
                }
            }

            return WakeUpLegacy;
        }

        /// <summary>
        /// 当前骨骼是否正在播放猪露西的躺睡/起床动画（此期间需保持 localScale.x = +1，抵消原版床位 PlayerPos 的 -1 翻转）。
        /// </summary>
        private static bool IsPlayingWakeUp(SkeletonAnimation spine)
        {
            if (!IsPigSkin() || spine == null)
            {
                return false;
            }

            if (inBedSleep && UsesLucyFieldSkeleton(spine))
            {
                return true;
            }

            if (spine.state != null)
            {
                Spine.TrackEntry current = spine.state.GetCurrent(0);
                if (current != null && current.Animation != null && IsWakeUpAnimName(current.Animation.Name))
                {
                    return true;
                }
            }

            return false;
        }

        private static SkeletonAnimation FindSpine(Spine.AnimationState state)
        {
            if (state == null)
            {
                return null;
            }

            FieldSystem field = FieldSystem.instance;
            if (field != null && field.Playercontrol != null && field.Playercontrol.Spinedata != null && field.Playercontrol.Spinedata.state == state)
            {
                return field.Playercontrol.Spinedata;
            }

            SkeletonAnimation[] spines = UnityEngine.Object.FindObjectsOfType<SkeletonAnimation>();
            for (int i = 0; i < spines.Length; i++)
            {
                if (spines[i] != null && spines[i].state == state)
                {
                    return spines[i];
                }
            }

            return null;
        }

        /// <summary>
        /// 这套动画状态已经挂在猪露西骨架上，原版动画名才需要改写。
        /// </summary>
        private static bool ShouldMapState(Spine.AnimationState state)
        {
            if (!IsPigSkin() || state == null || state.Data == null || state.Data.SkeletonData == null)
            {
                return false;
            }

            Spine.SkeletonData data = state.Data.SkeletonData;
            return data.FindAnimation(WakeUp) != null
                || data.FindAnimation(WakeUpAlt) != null
                || data.FindAnimation(WakeUpLegacy) != null;
        }

        /// <summary>
        /// 过场里的起床骨骼不是地图上的玩家骨骼，启用时先换成猪骨架。
        /// </summary>
        /// <summary>
        /// 地图上每帧驱动：猪露西原地静止待机超过 IdleSleepDelay 秒后趴下打瞌睡；一旦移动、跳跃或交互立刻起身。
        /// </summary>
        public static void TickIdleSleep(PlayerController player)
        {
            if (player == null || player.Spinedata == null || !IsPigSkin())
            {
                inIdleSleep = false;
                idleSeconds = 0f;
                return;
            }

            SkeletonAnimation spine = player.Spinedata;
            if (pigAsset == null || spine.skeletonDataAsset != pigAsset || spine.state == null)
            {
                inIdleSleep = false;
                idleSeconds = 0f;
                return;
            }

            if (BattleSystem.instance != null || PlayerStop.IsUsing || !player.enabled || IsPlayingWakeUp(spine))
            {
                if (inIdleSleep && (BattleSystem.instance != null || IsPlayingWakeUp(spine)))
                {
                    ExitIdleSleep(spine, false);
                }

                idleSeconds = 0f;
                return;
            }

            bool moving = player.Movevec.sqrMagnitude > 0.0001f;
            bool jumping = player.Jumpval != null
                && (player.Jumpval.JumpSpeed != 0f || (player.LucyCharMiantr != null && player.LucyCharMiantr.localPosition.y > 0.01f));
            bool currentWalking = spine.state.GetCurrent(0) != null
                && spine.state.GetCurrent(0).Animation != null
                && spine.state.GetCurrent(0).Animation.Name == Walk;

            if (moving || jumping || currentWalking)
            {
                if (inIdleSleep)
                {
                    ExitIdleSleep(spine, !moving && !currentWalking);
                }

                idleSeconds = 0f;
                return;
            }

            if (inIdleSleep)
            {
                return;
            }

            idleSeconds += Time.deltaTime;
            if (idleSeconds >= IdleSleepDelay)
            {
                EnterIdleSleep(spine);
            }
        }

        private static void EnterIdleSleep(SkeletonAnimation spine)
        {
            if (spine == null || spine.state == null || spine.state.Data == null || spine.state.Data.SkeletonData == null)
            {
                return;
            }

            Spine.SkeletonData data = spine.state.Data.SkeletonData;
            bool hasIntro = data.FindAnimation(IdleSleep) != null;
            bool hasLoop = data.FindAnimation(IdleSleepLoop) != null;
            if (!hasIntro && !hasLoop)
            {
                return;
            }

            inIdleSleep = true;
            applyingWake = true;
            try
            {
                if (hasIntro && hasLoop)
                {
                    spine.state.SetAnimation(0, IdleSleep, false);
                    spine.state.AddAnimation(0, IdleSleepLoop, true, 0f);
                }
                else
                {
                    string anim = hasLoop ? IdleSleepLoop : IdleSleep;
                    spine.state.SetAnimation(0, anim, true);
                }

                spine.loop = true;
                if (SpineAnimNameField != null)
                {
                    SpineAnimNameField.SetValue(spine, hasLoop ? IdleSleepLoop : IdleSleep);
                }
            }
            finally
            {
                applyingWake = false;
            }
        }

        /// <summary>
        /// 结束原地打瞌睡，重置骨骼与 Zzz 气泡槽位，防止残影带到走路/待机动画中。
        /// </summary>
        private static void ExitIdleSleep(SkeletonAnimation spine, bool restoreWait)
        {
            inIdleSleep = false;
            idleSeconds = 0f;
            if (spine == null)
            {
                return;
            }

            if (spine.Skeleton != null)
            {
                spine.Skeleton.SetToSetupPose();
            }

            if (restoreWait && spine.state != null)
            {
                applyingWake = true;
                try
                {
                    spine.state.SetAnimation(0, Wait, true);
                    spine.loop = true;
                    if (SpineAnimNameField != null)
                    {
                        SpineAnimNameField.SetValue(spine, Wait);
                    }
                }
                finally
                {
                    applyingWake = false;
                }
            }
        }

        public static void SwapCutsceneSpines(CutSceneMain cutscene)
        {
            if (!IsPigSkin() || cutscene == null)
            {
                return;
            }

            if (inIdleSleep && cutscene.Player != null)
            {
                ExitIdleSleep(cutscene.Player, false);
            }

            SwapSpine(cutscene.Player);
            // 方舟起床过场刚启用时立即切入躺睡姿态，避免 0.05s 前或被初始化重设回 standing 时横站在床上。
            if (cutscene.Player != null && cutscene.MainAni != null)
            {
                AnimatorStateInfo stateInfo = cutscene.MainAni.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.IsName("LucyWakeUp") || stateInfo.IsName("Base Layer.LucyWakeUp"))
                {
                    TryHandleSpecialAnimation(cutscene.Player, "sleeping", false);
                }
            }

            SkeletonAnimation[] spines = cutscene.CharSkeletons;
            if (spines == null)
            {
                return;
            }

            for (int i = 0; i < spines.Length; i++)
            {
                SwapSpine(spines[i]);
            }
        }

        private static void SwapSpine(SkeletonAnimation spine)
        {
            if (!UsesLucyFieldSkeleton(spine))
            {
                return;
            }

            ForceSwap(spine);
        }

        /// <summary>
        /// 确认骨骼为露西或猪露西后换成猪骨架。
        /// </summary>
        private static void ForceSwap(SkeletonAnimation spine)
        {
            if (spine == null)
            {
                return;
            }

            PlayerController player = FieldSystem.instance != null ? FieldSystem.instance.Playercontrol : null;
            SkeletonDataAsset asset = LoadAsset(player);
            if (asset == null || spine.skeletonDataAsset == asset)
            {
                return;
            }

            try
            {
                if (spine.state != null)
                {
                    spine.state.ClearTracks();
                }

                applyingWake = true;
                spine.AnimationName = string.Empty;
                spine.skeletonDataAsset = asset;
                spine.initialSkinName = "default";
                spine.Initialize(true);
                if (player != null && player.Spinedata == spine)
                {
                    if (spine.state != null)
                    {
                        spine.state.Event -= player.Event;
                        spine.state.Event += player.Event;
                    }

                    ApplyShadow(player);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("猪露西过场骨骼替换失败：" + ex);
            }
            finally
            {
                applyingWake = false;
            }
        }

        private static bool UsesLucyFieldSkeleton(SkeletonAnimation spine)
        {
            if (spine == null)
            {
                return false;
            }

            if (pigAsset != null && spine.skeletonDataAsset == pigAsset)
            {
                return true;
            }

            FieldSystem field = FieldSystem.instance;
            if (field != null)
            {
                if (field.AzarSpineData != null && spine.skeletonDataAsset == field.AzarSpineData)
                {
                    return false;
                }

                if (field.LucySpineData != null && spine.skeletonDataAsset == field.LucySpineData)
                {
                    return true;
                }

                if (field.Playercontrol != null && field.Playercontrol.Spinedata == spine)
                {
                    return true;
                }
            }

            Spine.SkeletonData data = spine.skeletonDataAsset != null ? spine.skeletonDataAsset.GetSkeletonData(false) : null;
            return data != null
                && data.FindAnimation("standing") != null
                && (data.FindAnimation("wake up") != null || data.FindAnimation("sleeping") != null || data.FindAnimation("get up") != null);
        }

        /// <summary>
        /// 统一接管露西的躺床与起床动画（sleeping / wake up / wake up2 / get up）。
        /// </summary>
        private static bool TryHandleSpecialAnimation(SkeletonAnimation spine, string rawName, bool queueWaitAfterWake)
        {
            if (!IsPigSkin() || !IsSpecialWakeAnim(rawName) || !UsesLucyFieldSkeleton(spine))
            {
                return false;
            }

            ForceSwap(spine);
            if (spine == null || spine.state == null)
            {
                return false;
            }

            if (rawName == "sleeping")
            {
                inBedSleep = true;
                PlayWakeSegment(spine, true, 0f, SleepLoopEnd, 1f, false);
                return true;
            }

            if (rawName == "wake up")
            {
                inBedSleep = false;
                PlayWakeSegment(spine, false, WakeUpStartTime, -1f, 1f, queueWaitAfterWake);
                return true;
            }

            if (rawName == "wake up2")
            {
                inBedSleep = false;
                PlayWakeSegment(spine, false, DreamWakeStartTime, -1f, DreamWakeTimeScale, queueWaitAfterWake);
                return true;
            }

            // "get up"
            inBedSleep = false;
            PlayWakeSegment(spine, false, GetUpStartTime, -1f, 1f, true);
            return true;
        }

        private static void PlayWakeSegment(SkeletonAnimation spine, bool loop, float startTime, float endTime, float timeScale, bool queueWait)
        {
            applyingWake = true;
            try
            {
                // ZhuLucy_WakeUp 内置了 ZhuBody.scale.x = -1，骨骼外层需保持 +1 才是正确朝向（面向床前坐起）。
                Vector3 scale = spine.transform.localScale;
                if (scale.x < 0f)
                {
                    spine.transform.localScale = new Vector3(Mathf.Abs(scale.x), scale.y, scale.z);
                }

                string wakeAnim = ResolveWakeUpName(spine.state.Data != null ? spine.state.Data.SkeletonData : null);
                Spine.TrackEntry entry = spine.state.SetAnimation(0, wakeAnim, loop);
                if (entry != null)
                {
                    entry.AnimationStart = 0f;
                    entry.AnimationEnd = endTime > 0f ? endTime : entry.Animation.Duration;
                    entry.TrackTime = startTime;
                    entry.TimeScale = timeScale;
                }

                if (queueWait)
                {
                    spine.state.AddAnimation(0, Wait, true, 0f);
                }

                // 同步组件内部的 _animationName 与 loop，避免后续切回 standing 时被 SkeletonAnimation 去重跳过。
                spine.loop = loop;
                if (SpineAnimNameField != null)
                {
                    SpineAnimNameField.SetValue(spine, wakeAnim);
                }
            }
            finally
            {
                applyingWake = false;
            }
        }

        /// <summary>
        /// 原版露西的待机、走路和起床动画，换成猪露西骨骼里的同名动作。
        /// </summary>
        private static string MapAnimationName(string name)
        {
            if (name == "walking")
            {
                return Walk;
            }

            if (name == "standing")
            {
                return Wait;
            }

            if (IsSpecialWakeAnim(name))
            {
                Spine.SkeletonData data = pigAsset != null ? pigAsset.GetSkeletonData(true) : null;
                return ResolveWakeUpName(data);
            }

            return name;
        }

        private static SkeletonDataAsset LoadAsset(PlayerController player)
        {
            if (pigAsset != null)
            {
                return pigAsset;
            }

            string dir = FindDir();
            if (dir == null)
            {
                Debug.LogError("找不到猪露西 Spine 目录。");
                return null;
            }

            string jsonPath = Path.Combine(dir, "ZhuLucyChai.json");
            string atlasPath = Path.Combine(dir, "ZhuLucyChai.atlas.txt");
            string pngPath = Path.Combine(dir, "ZhuLucyChai.png");
            TextAsset json = new TextAsset(File.ReadAllText(jsonPath));
            json.name = "ZhuLucyChai";
            TextAsset atlasText = new TextAsset(File.ReadAllText(atlasPath));
            atlasText.name = "ZhuLucyChai.atlas";
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(pngPath));
            texture.name = "ZhuLucyChai";
            Shader shader = Shader.Find("Spine/Skeleton");
            if (shader == null && player.NomalLucy != null)
            {
                shader = player.NomalLucy.shader;
            }

            SpineAtlasAsset atlas = SpineAtlasAsset.CreateRuntimeInstance(atlasText, new Texture2D[] { texture }, shader, true);
            float scale = FieldSystem.instance != null && FieldSystem.instance.LucySpineData != null
                ? FieldSystem.instance.LucySpineData.scale
                : 0.01f;
            float finalScale = scale * SpineScale;
            pigAsset = SkeletonDataAsset.CreateRuntimeInstance(json, atlas, true, finalScale);
            Spine.SkeletonData data = pigAsset != null ? pigAsset.GetSkeletonData(true) : null;
            Spine.BoneData root = data != null ? data.FindBone("root") : null;
            if (root != null)
            {
                root.X += SpineOffsetX * finalScale;
                root.Y += SpineOffsetY * finalScale;
            }

            return pigAsset;
        }

        private static string FindDir()
        {
            string modDir = ModDirectory;
            if (string.IsNullOrEmpty(modDir))
            {
                var info = ModManager.getModInfo("WisdomTrial");
                if (info != null)
                {
                    modDir = info.DirectoryName;
                }
            }

            if (!string.IsNullOrEmpty(modDir))
            {
                string inMod = Path.Combine(modDir, "Assets", "ZhuLucySpine");
                if (File.Exists(Path.Combine(inMod, "ZhuLucyChai.json")))
                {
                    return inMod;
                }
            }

            if (File.Exists(Path.Combine(FallbackDir, "ZhuLucyChai.json")))
            {
                return FallbackDir;
            }

            return null;
        }

        [HarmonyPatch(typeof(PlayerController), "RoguelikePartSpine")]
        public static class ZhuLucyFieldPatch
        {
            public static void Prefix(out string __state)
            {
                ZhuLucy.RegisterSkinKey();
                __state = SaveManager.NowData != null ? SaveManager.NowData.LucySkin : null;
                if (__state == ZhuLucy.SkinKey)
                {
                    SaveManager.NowData.LucySkin = "skin_1";
                }
            }

            public static void Postfix(string __state, PlayerController __instance)
            {
                if (__state != ZhuLucy.SkinKey)
                {
                    ZhuLucy.RestoreShadow(__instance);
                    return;
                }

                SaveManager.NowData.LucySkin = ZhuLucy.SkinKey;
                ZhuLucy.Apply(__instance);
            }
        }

        [HarmonyPatch(typeof(PlayerController), "LateUpdate")]
        public static class ZhuLucyIdleSleepPatch
        {
            public static void Postfix(PlayerController __instance)
            {
                ZhuLucy.TickIdleSleep(__instance);
            }
        }

        [HarmonyPatch(typeof(PlayerController), "AzarPartSpine")]
        public static class ZhuLucyAzarShadowPatch
        {
            public static void Prefix(PlayerController __instance)
            {
                if (__instance != null && ZhuLucy.inIdleSleep)
                {
                    ZhuLucy.ExitIdleSleep(__instance.Spinedata, false);
                }

                ZhuLucy.RestoreShadow(__instance);
            }
        }

        [HarmonyPatch(typeof(PlayerController), "ChangeSpine")]
        public static class ZhuLucyChangeSpineShadowPatch
        {
            public static void Postfix(PlayerController __instance, SkeletonDataAsset data)
            {
                if (data == ZhuLucy.pigAsset)
                {
                    ZhuLucy.ApplyShadow(__instance);
                }
                else
                {
                    ZhuLucy.RestoreShadow(__instance);
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSkinData), "ChangeSkin", typeof(string))]
        public static class ZhuLucyChangeSkinPatch
        {
            public static bool Prefix(string skinKey)
            {
                ZhuLucy.RegisterSkinKey();
                if (skinKey == ZhuLucy.SkinKey)
                {
                    ZhuLucy.Become();
                    return false;
                }

                ZhuLucy.RestoreBeforeVanilla(skinKey);
                return true;
            }
        }

        [HarmonyPatch(typeof(PlayerController), "set_Right")]
        public static class ZhuLucyWakeFacingPatch
        {
            public static void Prefix(PlayerController __instance, ref bool value)
            {
                if (__instance != null && ZhuLucy.IsPlayingWakeUp(__instance.Spinedata))
                {
                    value = true;
                }
            }
        }

        [HarmonyPatch(typeof(SkeletonAnimation), "set_AnimationName")]
        public static class ZhuLucyAnimPatch
        {
            public static bool Prefix(SkeletonAnimation __instance, ref string value)
            {
                if (ZhuLucy.applyingWake || !ZhuLucy.IsPigSkin() || string.IsNullOrEmpty(value))
                {
                    return true;
                }

                if (ZhuLucy.TryHandleSpecialAnimation(__instance, value, false))
                {
                    return false;
                }

                // 原地打瞌睡期间拦截 PlayerController.Update 每帧写入的 standing；收到走路等其他动作时立刻醒来并清掉 Zzz 与趴姿。
                if (ZhuLucy.inIdleSleep && ZhuLucy.UsesLucyFieldSkeleton(__instance))
                {
                    if (value == "standing" || value == ZhuLucy.Wait)
                    {
                        return false;
                    }

                    ZhuLucy.ExitIdleSleep(__instance, false);
                }

                // 床上躺睡期间拦截外部（如 LoopScript / 初始化逻辑）把动画误重置回 standing。
                if (ZhuLucy.inBedSleep && !ZhuLucy.inCutsceneAniChange
                    && (value == "standing" || value == ZhuLucy.Wait)
                    && ZhuLucy.UsesLucyFieldSkeleton(__instance))
                {
                    return false;
                }

                if (ZhuLucy.inCutsceneAniChange && (value == "standing" || value == ZhuLucy.Wait))
                {
                    ZhuLucy.inBedSleep = false;
                }

                if (__instance.skeletonDataAsset == ZhuLucy.pigAsset || ZhuLucy.ShouldMapState(__instance.state))
                {
                    value = ZhuLucy.MapAnimationName(value);
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "PlayerAniChange")]
        public static class ZhuLucyCutscenePlayerAniPatch
        {
            public static void Prefix()
            {
                ZhuLucy.inCutsceneAniChange = true;
            }

            public static void Finalizer()
            {
                ZhuLucy.inCutsceneAniChange = false;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "CutSceneEnd")]
        public static class ZhuLucyCutsceneEndPatch
        {
            public static void Postfix()
            {
                ZhuLucy.inBedSleep = false;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "CutSceneEndSort")]
        public static class ZhuLucyCutsceneEndSortPatch
        {
            public static void Postfix()
            {
                ZhuLucy.inBedSleep = false;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "CutSceneEndAniplay")]
        public static class ZhuLucyCutsceneEndAniplayPatch
        {
            public static void Postfix()
            {
                ZhuLucy.inBedSleep = false;
            }
        }

        [HarmonyPatch(typeof(Spine.AnimationState), nameof(Spine.AnimationState.SetAnimation), typeof(int), typeof(string), typeof(bool))]
        public static class ZhuLucySetAnimationPatch
        {
            public static bool Prefix(Spine.AnimationState __instance, ref string animationName)
            {
                if (ZhuLucy.applyingWake || !ZhuLucy.IsPigSkin() || string.IsNullOrEmpty(animationName))
                {
                    return true;
                }

                if (ZhuLucy.IsSpecialWakeAnim(animationName))
                {
                    SkeletonAnimation spine = ZhuLucy.FindSpine(__instance);
                    if (spine != null && ZhuLucy.TryHandleSpecialAnimation(spine, animationName, false))
                    {
                        return false;
                    }
                }

                if (ZhuLucy.ShouldMapState(__instance))
                {
                    animationName = ZhuLucy.MapAnimationName(animationName);
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(Spine.AnimationState), nameof(Spine.AnimationState.AddAnimation), typeof(int), typeof(string), typeof(bool), typeof(float))]
        public static class ZhuLucyAddAnimationPatch
        {
            public static void Prefix(Spine.AnimationState __instance, ref string animationName)
            {
                if (ZhuLucy.ShouldMapState(__instance))
                {
                    animationName = ZhuLucy.MapAnimationName(animationName);
                }
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "OnEnable")]
        public static class ZhuLucyCutsceneEnablePatch
        {
            public static void Postfix(CutSceneMain __instance)
            {
                ZhuLucy.SwapCutsceneSpines(__instance);
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "AniChangeafStand")]
        public static class ZhuLucyCutsceneWakePatch
        {
            public static bool Prefix(CutSceneMain __instance, AnimationEvent MyEvent)
            {
                if (!ZhuLucy.IsPigSkin() || MyEvent == null || !ZhuLucy.IsSpecialWakeAnim(MyEvent.stringParameter))
                {
                    return true;
                }

                int index = MyEvent.intParameter;
                if (__instance.CharSkeletons == null || index < 0 || index >= __instance.CharSkeletons.Length)
                {
                    return true;
                }

                SkeletonAnimation spine = __instance.CharSkeletons[index];
                if (ZhuLucy.TryHandleSpecialAnimation(spine, MyEvent.stringParameter, true))
                {
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "PlayerAniChageafStand")]
        public static class ZhuLucyPlayerWakePatch
        {
            public static bool Prefix(CutSceneMain __instance, AnimationEvent MyEvent)
            {
                if (!ZhuLucy.IsPigSkin() || MyEvent == null || !ZhuLucy.IsSpecialWakeAnim(MyEvent.stringParameter) || __instance.Player == null)
                {
                    return true;
                }

                if (ZhuLucy.TryHandleSpecialAnimation(__instance.Player, MyEvent.stringParameter, true))
                {
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(CharacterSkinUI), "Apply")]
        public static class ZhuLucyApplyPatch
        {
            public static bool Prefix(CharacterSkinUI __instance)
            {
                SkinPrefab selected = __instance._nowSelectSkin;
                if (selected == null || !selected.IsLucy || selected._lucySkinKey != ZhuLucy.SkinKey)
                {
                    return true;
                }

                if (!ZhuLucy.IsUnlocked())
                {
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(SkinSystem), "SkinUpdate")]
        public static class ZhuLucyPortraitPatch
        {
            public static void Prefix(SkinSystem __instance)
            {
                ZhuLucy.EnsurePortraitRegistered(__instance);
            }
        }

        [HarmonyPatch(typeof(CharacterSkinUI), "CheckSkinUnlock")]
        public static class ZhuLucyUnlockPatch
        {
            public static void Postfix(SkinPrefab s, ref bool __result)
            {
                if (s != null && s.IsLucy && s._lucySkinKey == ZhuLucy.SkinKey)
                {
                    __result = ZhuLucy.IsUnlocked();
                }
            }
        }
    }
}
