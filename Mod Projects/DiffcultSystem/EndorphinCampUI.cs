using System;
using System.IO;
using ChronoArkMod;
using HarmonyLib;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiffcultSystem
{
    /// <summary>
    /// 在篝火界面（CampUI）下方按钮栏中注入“脑啡肽”按钮，作为脑啡肽系统的入口。
    /// </summary>
    public static class EndorphinCampUI
    {
        public const string ButtonObjectName = "EndorphinCampButton";
        public static string ButtonLabelText => ModLocalization.EndorphinTitle;

        static Sprite cachedNormalSprite;
        static Sprite cachedOverSprite;
        static bool spritesTriedLoad;

        public static void EnsureCampButton(CampUI campUI)
        {
            if (campUI == null || campUI is StageCamp_RedWaste)
            {
                return;
            }

            // 定位按钮模板与父容器（优先克隆结构最干净的 Button_UseCampItem）
            GameObject template = campUI.Button_UseCampItem != null
                ? campUI.Button_UseCampItem
                : campUI.Button_BloodyMist;
            if (template == null)
            {
                return;
            }

            Transform container = template.transform.parent != null
                ? template.transform.parent
                : (campUI.ButtonAlign != null ? campUI.ButtonAlign.transform : null);
            if (container == null)
            {
                return;
            }

            Transform existing = container.Find(ButtonObjectName);
            GameObject btnGo;
            if (existing != null)
            {
                btnGo = existing.gameObject;
            }
            else
            {
                btnGo = UnityEngine.Object.Instantiate(template, container);
                btnGo.name = ButtonObjectName;
                ConfigureClonedButton(campUI, btnGo);
            }

            btnGo.SetActive(true);
            PositionButtonInContainer(campUI, container, btnGo);
            RefreshButtonLabel(btnGo);
            RefreshTooltip(btnGo);
            AdjustLayoutIfNeeded(container);
        }

        static void RefreshButtonLabel(GameObject btnGo)
        {
            if (btnGo == null)
            {
                return;
            }

            string label = ButtonLabelText;
            foreach (TextMeshProUGUI tmp in btnGo.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp != null)
                {
                    tmp.text = label;
                    tmp.color = Color.white;
                }
            }
        }

        public static void RefreshCampButtonTooltip(CampUI campUI)
        {
            if (campUI == null)
            {
                return;
            }

            Transform container = null;
            if (campUI.Button_UseCampItem != null)
            {
                container = campUI.Button_UseCampItem.transform.parent;
            }
            else if (campUI.ButtonAlign != null)
            {
                container = campUI.ButtonAlign.transform;
            }

            if (container == null)
            {
                return;
            }

            Transform existing = container.Find(ButtonObjectName);
            if (existing != null)
            {
                RefreshTooltip(existing.gameObject);
            }
        }

        static void ConfigureClonedButton(CampUI campUI, GameObject btnGo)
        {
            // 若克隆自血雾按钮，清掉可能附带的血雾粒子/锁图标子节点
            for (int i = btnGo.transform.childCount - 1; i >= 0; i--)
            {
                Transform ch = btnGo.transform.GetChild(i);
                string n = (ch.name ?? "").ToLowerInvariant();
                if (n.Contains("particle") || n.Contains("lock"))
                {
                    UnityEngine.Object.Destroy(ch.gameObject);
                }
            }

            // 禁用所有本地化覆盖并修改文字为“脑啡肽”
            foreach (Localize loc in btnGo.GetComponentsInChildren<Localize>(true))
            {
                if (loc != null)
                {
                    loc.enabled = false;
                }
            }

            foreach (TextMeshProUGUI tmp in btnGo.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp != null)
                {
                    tmp.text = ButtonLabelText;
                    tmp.color = Color.white;
                }
            }

            // 替换 CampButton 图标（常态 / 悬停态）
            EnsureButtonSpritesLoaded();
            CampButton campBtn = btnGo.GetComponent<CampButton>();
            if (campBtn != null)
            {
                if (cachedNormalSprite != null)
                {
                    campBtn.NormalSprite = cachedNormalSprite;
                }

                if (cachedOverSprite != null)
                {
                    campBtn.OverSprite = cachedOverSprite;
                }
                else if (cachedNormalSprite != null)
                {
                    campBtn.OverSprite = cachedNormalSprite;
                }

                if (campBtn.MyImage != null && campBtn.NormalSprite != null)
                {
                    campBtn.MyImage.sprite = campBtn.NormalSprite;
                    campBtn.MyImage.preserveAspect = true;
                    campBtn.MyImage.color = Color.white;
                }

                if (campBtn.BackImage != null)
                {
                    campBtn.BackImage.enabled = false;
                }

                RegisterCampButtonForGamepad(campUI, campBtn);
            }

            // 彻底重建 EventTrigger，清除克隆按钮自带的持久化回调（防止触发原版道具/血雾事件）
            EventTrigger[] oldTriggers = btnGo.GetComponents<EventTrigger>();
            for (int i = 0; i < oldTriggers.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(oldTriggers[i]);
            }

            EventTrigger trigger = btnGo.AddComponent<EventTrigger>();

            EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener(_ =>
            {
                if (campBtn != null)
                {
                    campBtn.OnPointerEnter();
                }
            });
            trigger.triggers.Add(enterEntry);

            EventTrigger.Entry exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exitEntry.callback.AddListener(_ =>
            {
                if (campBtn != null)
                {
                    campBtn.OnPointerExit();
                }
            });
            trigger.triggers.Add(exitEntry);

            EventTrigger.Entry clickEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            clickEntry.callback.AddListener(_ =>
            {
                if (campBtn != null)
                {
                    campBtn.MouseClick();
                }

                OnCampEndorphinClick(campUI);
            });
            trigger.triggers.Add(clickEntry);
        }

        static void RegisterCampButtonForGamepad(CampUI campUI, CampButton campBtn)
        {
            if (campUI.Buttons == null || campBtn == null || campUI.Buttons.Contains(campBtn))
            {
                return;
            }

            int insertIdx = campUI.Buttons.Count;
            if (campUI.Button_End != null)
            {
                CampButton endBtn = campUI.Button_End.GetComponent<CampButton>();
                int endIdx = endBtn != null ? campUI.Buttons.IndexOf(endBtn) : -1;
                if (endIdx >= 0)
                {
                    insertIdx = endIdx;
                }
            }

            campUI.Buttons.Insert(insertIdx, campBtn);
        }

        static void PositionButtonInContainer(CampUI campUI, Transform container, GameObject btnGo)
        {
            if (campUI.Button_End != null && campUI.Button_End.transform.parent == container)
            {
                int endSibling = campUI.Button_End.transform.GetSiblingIndex();
                btnGo.transform.SetSiblingIndex(Mathf.Max(0, endSibling));
            }
            else
            {
                btnGo.transform.SetAsLastSibling();
            }
        }

        static void AdjustLayoutIfNeeded(Transform container)
        {
            HorizontalLayoutGroup hlg = container.GetComponent<HorizontalLayoutGroup>();
            RectTransform rt = container as RectTransform;
            if (hlg == null || rt == null)
            {
                return;
            }

            int activeCount = 0;
            for (int i = 0; i < container.childCount; i++)
            {
                if (container.GetChild(i).gameObject.activeSelf)
                {
                    activeCount++;
                }
            }

            // 原版按钮宽 213、容器宽 1450，超过 6 个激活按钮时适当扩展宽度并微收间距避免溢出
            if (activeCount >= 7)
            {
                hlg.spacing = -12f;
                if (rt.sizeDelta.x < 1680f)
                {
                    rt.sizeDelta = new Vector2(1680f, rt.sizeDelta.y);
                }
            }
        }

        static void RefreshTooltip(GameObject btnGo)
        {
            if (btnGo == null)
            {
                return;
            }

            SimpleTooltip tooltip = btnGo.GetComponent<SimpleTooltip>();
            if (tooltip != null)
            {
                tooltip.enabled = true;
                tooltip.ToolTipString_l2 = "";
                tooltip.TooltipString = EndorphinEffects.BuildActiveTooltipText();
            }
        }

        public static void OnCampEndorphinClick(CampUI campUI)
        {
            if (campUI == null)
            {
                return;
            }

            if (EndorphinMistUI.IsSessionActive)
            {
                return;
            }

            ToolTipWindow.ToolTipDestroy();
            campUI.CampUIOff();
            EndorphinMistUI.Open(campUI);
        }

        static void EnsureButtonSpritesLoaded()
        {
            if (spritesTriedLoad)
            {
                return;
            }

            spritesTriedLoad = true;
            string modRoot = ResolveModRootDirectory();
            if (string.IsNullOrEmpty(modRoot))
            {
                Debug.LogWarning("[DiffcultSystem] Unable to resolve mod root directory for camp button sprites.");
                return;
            }

            string normalPath = Path.Combine(modRoot, "Assets", "UI", "Camp_Endorphin_Normal.png");
            string overPath = Path.Combine(modRoot, "Assets", "UI", "Camp_Endorphin_Over.png");

            cachedNormalSprite = LoadSpriteFromPng(normalPath);
            cachedOverSprite = LoadSpriteFromPng(overPath) ?? cachedNormalSprite;

            if (cachedNormalSprite == null)
            {
                Debug.LogWarning("[DiffcultSystem] Failed to load camp button sprite at: " + normalPath);
            }
        }

        static string ResolveModRootDirectory()
        {
            try
            {
                var modInfo = ModManager.getModInfo("DiffcultSystem");
                if (modInfo != null && !string.IsNullOrEmpty(modInfo.DirectoryName) && Directory.Exists(modInfo.DirectoryName))
                {
                    return modInfo.DirectoryName;
                }
            }
            catch
            {
            }

            try
            {
                string asmDir = Path.GetDirectoryName(typeof(EndorphinCampUI).Assembly.Location);
                if (!string.IsNullOrEmpty(asmDir))
                {
                    DirectoryInfo parent = Directory.GetParent(asmDir);
                    if (parent != null && parent.Exists)
                    {
                        return parent.FullName;
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        static Sprite LoadSpriteFromPng(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return null;
            }

            try
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(bytes))
                {
                    UnityEngine.Object.Destroy(tex);
                    return null;
                }

                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                return Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }
            catch (Exception e)
            {
                Debug.LogError("[DiffcultSystem] LoadSpriteFromPng error (" + filePath + "): " + e);
                return null;
            }
        }
    }

    [HarmonyPatch(typeof(CampUI), nameof(CampUI.Init))]
    public static class CampUI_Init_Endorphin_Patch
    {
        [HarmonyPostfix]
        static void Postfix(CampUI __instance)
        {
            try
            {
                EndorphinCampUI.EnsureCampButton(__instance);
            }
            catch (Exception e)
            {
                Debug.LogError("[DiffcultSystem] CampUI.Init Endorphin button error: " + e);
            }
        }
    }

    [HarmonyPatch(typeof(CampUI), nameof(CampUI.CampUIOn), new Type[] { typeof(bool) })]
    public static class CampUI_CampUIOn_Endorphin_Patch
    {
        [HarmonyPostfix]
        static void Postfix(CampUI __instance)
        {
            try
            {
                EndorphinCampUI.RefreshCampButtonTooltip(__instance);
            }
            catch
            {
            }
        }
    }
}
