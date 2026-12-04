using System;
using System.Collections.Generic;
using System.IO;
using ChronoArkMod;
using HarmonyLib;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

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

        public const string WakeUp = "ZhuLucy_WakeUp";

        private const string FallbackDir = @"H:\CAMod\智慧试炼\ZhuLucySpineV1.1";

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

        private static Texture2D portraitTexture;

        private static Canvas portraitCanvas;

        private static RawImage portraitImage;

        private static int shownFrame = -1;

        private const string PortraitObjectName = "ZhuLucyPortrait";

        private static readonly Dictionary<int, Color> savedColor = new Dictionary<int, Color>();

        private static readonly Dictionary<int, Image> hiddenImages = new Dictionary<int, Image>();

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
            return SaveManager.IsUnlock(UnlockId);
        }

        /// <summary>
        /// 胜利后解锁皮肤，不改变当前外形。
        /// </summary>
        public static void Unlock()
        {
            RegisterSkinKey();
            if (SaveManager.NowData == null)
            {
                return;
            }

            List<string> items = SaveManager.NowData.unlockList.UnlockItems;
            if (items == null)
            {
                items = new List<string>();
                SaveManager.NowData.unlockList.UnlockItems = items;
            }

            if (!items.Contains(UnlockId))
            {
                items.Add(UnlockId);
                SaveManager.savemanager.Save();
            }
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
        /// 把界面上的露西立绘换成猪露西。换走这套皮肤时交还原版比例。
        /// </summary>
        public static void ApplyPortrait(SkinSystem skin)
        {
            if (skin == null || !skin.Lucy || skin.MainSpriteImage == null)
            {
                return;
            }

            Image image = skin.MainSpriteImage;
            if (SaveManager.NowData != null && SaveManager.NowData.LucySkin == SkinKey)
            {
                Sprite sprite = LoadPortrait();
                if (sprite == null)
                {
                    return;
                }

                // 不改原图的精灵。原图一换成就画不出来，布局也会把这块收成空白。
                // 原图只负责占住位置，猪的立绘画在它里面。
                ShowPortrait(image, sprite);
                return;
            }

            HidePortrait(image);
        }

        private static void ShowPortrait(Image image, Sprite sprite)
        {
            if (portraitTexture == null || image.canvas == null || !image.gameObject.activeInHierarchy)
            {
                return;
            }

            if (!TryGetScreenRect(image, out Vector2 bottomLeft, out Vector2 size))
            {
                return;
            }

            size *= PortraitScale;
            FitInside(bottomLeft, size, FacePixelWidth, FacePixelHeight, out bottomLeft, out size);
            if (bottomLeft.x >= Screen.width || bottomLeft.y >= Screen.height || bottomLeft.x + size.x <= 0f || bottomLeft.y + size.y <= 0f)
            {
                return;
            }
            EnsurePortraitCanvas();
            RectTransform rect = portraitImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = bottomLeft;
            rect.sizeDelta = size;
            portraitImage.texture = portraitTexture;
            portraitImage.uvRect = FaceUv;
            portraitImage.color = Color.white;
            portraitImage.enabled = true;
            portraitCanvas.gameObject.SetActive(true);
            shownFrame = Time.frameCount;

            int id = image.GetInstanceID();
            if (!savedColor.ContainsKey(id))
            {
                savedColor[id] = image.color;
                hiddenImages[id] = image;
            }

            Color hidden = savedColor[id];
            hidden.a = 0f;
            image.color = hidden;
        }

        private const float PortraitScale = 0.8f;

        private const float FacePixelWidth = 273f;

        private const float FacePixelHeight = 250f;

        /// <summary>
        /// 只取贴图右上角的脸。范围是 573×403 里的 (300,10)-(573,260)，v 从下往上。
        /// </summary>
        private static readonly Rect FaceUv = new Rect(300f / 573f, (403f - 260f) / 403f, FacePixelWidth / 573f, FacePixelHeight / 403f);

        /// <summary>
        /// 位置沿用屏幕投影的左下角。尺寸用界面矩形；投影被摄像机放大时不用那个尺寸。
        /// </summary>
        private static bool TryGetScreenRect(Image image, out Vector2 bottomLeft, out Vector2 size)
        {
            bottomLeft = Vector2.zero;
            size = Vector2.zero;
            Canvas canvas = image.canvas;
            Vector3[] corners = new Vector3[4];
            image.rectTransform.GetWorldCorners(corners);
            Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector2 projectedBottomLeft = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            Vector2 projectedTopRight = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            Vector2 projected = new Vector2(Mathf.Abs(projectedTopRight.x - projectedBottomLeft.x), Mathf.Abs(projectedTopRight.y - projectedBottomLeft.y));

            float scale = canvas.scaleFactor < 0.01f ? 1f : canvas.scaleFactor;
            Vector2 layout = image.rectTransform.rect.size * scale;
            layout.x = Mathf.Abs(layout.x);
            layout.y = Mathf.Abs(layout.y);

            if (IsSanePortrait(layout))
            {
                size = layout;
            }
            else if (IsSanePortrait(projected))
            {
                size = projected;
            }
            else
            {
                float height = Screen.height * 0.26f;
                float aspect = portraitTexture.width / Mathf.Max(1f, portraitTexture.height);
                size = new Vector2(height * aspect, height);
            }

            bottomLeft = new Vector2(Mathf.Min(projectedBottomLeft.x, projectedTopRight.x), Mathf.Min(projectedBottomLeft.y, projectedTopRight.y));
            if (bottomLeft.x < 0f)
            {
                bottomLeft.x = 0f;
            }

            if (bottomLeft.y < 0f)
            {
                bottomLeft.y = 0f;
            }

            if (bottomLeft.x > Screen.width * 0.45f || bottomLeft.y > Screen.height * 0.45f)
            {
                bottomLeft = new Vector2(8f, 8f);
            }

            return size.x >= 8f && size.y >= 8f;
        }

        private static bool IsSanePortrait(Vector2 size)
        {
            return size.x >= 32f && size.y >= 32f && size.x <= Screen.width * 0.45f && size.y <= Screen.height * 0.45f;
        }

        /// <summary>
        /// 整张猪图放进原来的立绘框里，不拉伸、不裁切。
        /// </summary>
        private static void FitInside(Vector2 bottomLeft, Vector2 slot, float textureWidth, float textureHeight, out Vector2 fittedPosition, out Vector2 fittedSize)
        {
            float slotAspect = slot.x / slot.y;
            float textureAspect = textureWidth / Mathf.Max(1f, textureHeight);
            fittedSize = slot;
            if (textureAspect > slotAspect)
            {
                fittedSize.y = slot.x / textureAspect;
            }
            else
            {
                fittedSize.x = slot.y * textureAspect;
            }

            fittedPosition = bottomLeft + (slot - fittedSize) * 0.5f;
        }

        private static void EnsurePortraitCanvas()
        {
            if (portraitCanvas != null)
            {
                return;
            }

            GameObject canvasObject = new GameObject("ZhuLucyPortraitCanvas");
            canvasObject.layer = 5;
            UnityEngine.Object.DontDestroyOnLoad(canvasObject);
            portraitCanvas = canvasObject.AddComponent<Canvas>();
            portraitCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            portraitCanvas.sortingOrder = 5000;
            canvasObject.AddComponent<GraphicRaycaster>();
            canvasObject.AddComponent<PortraitCanvasTick>();

            GameObject imageObject = new GameObject(PortraitObjectName, typeof(RectTransform));
            imageObject.layer = 5;
            imageObject.transform.SetParent(canvasObject.transform, false);
            portraitImage = imageObject.AddComponent<RawImage>();
            portraitImage.raycastTarget = false;
        }

        private static void HidePortrait(Image image)
        {
            RestoreImage(image);
            if (portraitCanvas != null && hiddenImages.Count == 0)
            {
                portraitCanvas.gameObject.SetActive(false);
            }
        }

        private static void RestoreImage(Image image)
        {
            if (image == null)
            {
                return;
            }

            int id = image.GetInstanceID();
            if (savedColor.TryGetValue(id, out Color color))
            {
                image.color = color;
            }

            savedColor.Remove(id);
            hiddenImages.Remove(id);
        }

        private static void HideStalePortrait()
        {
            if (portraitCanvas == null || Time.frameCount == shownFrame)
            {
                return;
            }

            List<Image> images = new List<Image>(hiddenImages.Values);
            for (int i = 0; i < images.Count; i++)
            {
                RestoreImage(images[i]);
            }

            portraitCanvas.gameObject.SetActive(false);
        }

        private sealed class PortraitCanvasTick : MonoBehaviour
        {
            private void LateUpdate()
            {
                ZhuLucy.HideStalePortrait();
            }
        }

        private static void RefreshPortraits()
        {
            SkinSystem[] systems = UnityEngine.Object.FindObjectsOfType<SkinSystem>();
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].SkinUpdate();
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

            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!texture.LoadImage(File.ReadAllBytes(path)))
            {
                Debug.LogError("猪露西立绘读取失败：" + path);
                return null;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            portraitTexture = texture;
            portrait = Misc.CreatSprite(texture);
            portrait.name = "ZhuLucy";
            return portrait;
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

                spine.loop = true;
                spine.AnimationName = Wait;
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

        private static bool IsPlayerSpine(SkeletonAnimation spine)
        {
            if (spine == null || SaveManager.NowData == null || SaveManager.NowData.LucySkin != SkinKey)
            {
                return false;
            }

            FieldSystem field = FieldSystem.instance;
            return field != null && field.Playercontrol != null && field.Playercontrol.Spinedata == spine;
        }

        private static bool applyingWake;

        private static readonly Dictionary<int, float> wakeLockUntil = new Dictionary<int, float>();

        private static Spine.AnimationState wakeState;

        private static float wakeStateUntil;

        private static bool IsPigSkin()
        {
            return SaveManager.NowData != null && SaveManager.NowData.LucySkin == SkinKey;
        }

        private static void LockWake(SkeletonAnimation spine)
        {
            if (spine == null)
            {
                return;
            }

            // 起床动画约 3.7 秒，这段时间不要被随后的待机打断。
            float until = Time.unscaledTime + 3.8f;
            wakeLockUntil[spine.GetInstanceID()] = until;
            wakeState = spine.state;
            wakeStateUntil = until;
        }

        private static bool IsWakeLocked(SkeletonAnimation spine, string name)
        {
            if (spine == null || (name != "standing" && name != "walking" && name != Wait))
            {
                return false;
            }

            return wakeLockUntil.TryGetValue(spine.GetInstanceID(), out float until) && Time.unscaledTime < until;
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
            return IsPigSkin()
                && state != null
                && state.Data != null
                && state.Data.SkeletonData != null
                && state.Data.SkeletonData.FindAnimation(WakeUp) != null;
        }

        /// <summary>
        /// 过场里的起床骨骼不是地图上的玩家骨骼，启用时先换成猪骨架。
        /// </summary>
        public static void SwapCutsceneSpines(CutSceneMain cutscene)
        {
            if (!IsPigSkin() || cutscene == null)
            {
                return;
            }

            SwapSpine(cutscene.Player);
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
        /// 不管当前能不能认出露西骨架，起床时都换成猪骨架。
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
                Debug.Log("猪露西已替换起床骨骼。");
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

            if (spine.skeletonDataAsset == pigAsset)
            {
                return true;
            }

            Spine.SkeletonData data = spine.skeletonDataAsset != null ? spine.skeletonDataAsset.GetSkeletonData(false) : null;
            return data != null && data.FindAnimation("get up") != null && data.FindAnimation("standing") != null;
        }

        private static void PlayMappedOnce(SkeletonAnimation spine, string name)
        {
            ForceSwap(spine);
            if (spine == null || spine.state == null)
            {
                return;
            }

            LockWake(spine);
            applyingWake = true;
            try
            {
                spine.state.SetAnimation(0, MapAnimationName(name), false);
                spine.state.AddAnimation(0, Wait, true, 0f);
            }
            finally
            {
                applyingWake = false;
            }

            Debug.Log("猪露西播放起床动画。");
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

            if (name == "get up")
            {
                return WakeUp;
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

        [HarmonyPatch(typeof(PlayerController), "AzarPartSpine")]
        public static class ZhuLucyAzarShadowPatch
        {
            public static void Prefix(PlayerController __instance)
            {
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

        [HarmonyPatch(typeof(SkeletonAnimation), "set_AnimationName")]
        public static class ZhuLucyAnimPatch
        {
            public static bool Prefix(SkeletonAnimation __instance, ref string value)
            {
                if (ZhuLucy.applyingWake || !ZhuLucy.IsPigSkin() || string.IsNullOrEmpty(value))
                {
                    return true;
                }

                if (ZhuLucy.IsWakeLocked(__instance, value))
                {
                    return false;
                }

                if (value == "get up")
                {
                    ZhuLucy.ForceSwap(__instance);
                    ZhuLucy.LockWake(__instance);
                    value = ZhuLucy.WakeUp;
                    return true;
                }

                if (__instance.skeletonDataAsset == ZhuLucy.pigAsset || ZhuLucy.ShouldMapState(__instance.state))
                {
                    value = ZhuLucy.MapAnimationName(value);
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(Spine.AnimationState), nameof(Spine.AnimationState.SetAnimation), typeof(int), typeof(string), typeof(bool))]
        public static class ZhuLucySetAnimationPatch
        {
            public static bool Prefix(Spine.AnimationState __instance, ref string animationName)
            {
                if (ZhuLucy.applyingWake)
                {
                    if (animationName == "get up")
                    {
                        animationName = ZhuLucy.WakeUp;
                    }

                    return true;
                }

                if (!ZhuLucy.IsPigSkin() || string.IsNullOrEmpty(animationName))
                {
                    return true;
                }

                if (animationName == "get up")
                {
                    SkeletonAnimation spine = ZhuLucy.FindSpine(__instance);
                    if (spine == null)
                    {
                        Debug.LogWarning("猪露西找不到正在起床的骨骼。");
                        return true;
                    }

                    ZhuLucy.PlayMappedOnce(spine, animationName);
                    return false;
                }

                if (ZhuLucy.wakeState == __instance && Time.unscaledTime < ZhuLucy.wakeStateUntil && (animationName == "standing" || animationName == "walking"))
                {
                    return false;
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
                if (!ZhuLucy.IsPigSkin() || MyEvent == null || MyEvent.stringParameter != "get up")
                {
                    return true;
                }

                int index = MyEvent.intParameter;
                if (__instance.CharSkeletons == null || index < 0 || index >= __instance.CharSkeletons.Length)
                {
                    return true;
                }

                SkeletonAnimation spine = __instance.CharSkeletons[index];
                if (spine == null)
                {
                    return true;
                }

                ZhuLucy.PlayMappedOnce(spine, MyEvent.stringParameter);
                return false;
            }
        }

        [HarmonyPatch(typeof(CutSceneMain), "PlayerAniChageafStand")]
        public static class ZhuLucyPlayerWakePatch
        {
            public static bool Prefix(CutSceneMain __instance, AnimationEvent MyEvent)
            {
                if (!ZhuLucy.IsPigSkin() || MyEvent == null || MyEvent.stringParameter != "get up" || __instance.Player == null)
                {
                    return true;
                }

                ZhuLucy.PlayMappedOnce(__instance.Player, MyEvent.stringParameter);
                return false;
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
            public static void Postfix(SkinSystem __instance)
            {
                ZhuLucy.ApplyPortrait(__instance);
            }
        }

        [HarmonyPatch(typeof(LucyM), "LateUpdate")]
        public static class ZhuLucyPortraitTick
        {
            public static void Postfix(LucyM __instance)
            {
                if (__instance != null && __instance.Skin != null)
                {
                    ZhuLucy.ApplyPortrait(__instance.Skin);
                }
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
