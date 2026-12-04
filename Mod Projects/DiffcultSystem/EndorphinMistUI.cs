using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GameDataEditor;
using HarmonyLib;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiffcultSystem
{
    /// <summary>
    /// 复用血雾阶段提升界面外壳作为脑啡肽选择 UI；
    /// 隐藏原版中段血雾解锁轨道（横线/底框/数字/竖线/剑柄/红斜线），
    /// 并以 2 行 x 5 列纯图标网格展示脑啡肽列表。
    /// </summary>
    public static class EndorphinMistUI
    {
        public const int GridColumns = 5;
        public const int GridRows = 2;
        public const int PageSize = GridColumns * GridRows;
        public const string TitleText = "脑啡肽";
        public const string DescText = "启用对应脑啡肽后，本次调查期间获得如下效果。";

        public static bool IsSessionActive { get; private set; }
        public static UI_BloodyMistUp CurrentUI { get; private set; }

        static int page;
        static int selectedIndex;
        static Button applyButton;
        static Button leaveButton;
        static TextMeshProUGUI headerTitleTmp;
        static TextMeshProUGUI headerTipTmp;
        static RectTransform iconGridRoot;
        static Sprite checkMarkSprite;
        static Sprite cachedSelectionGlowSprite;
        static Sprite cachedFallbackCheckSprite;
        static EndorphinMistInput inputDriver;
        static PlayerStop fieldStop;
        static readonly List<EndorphinGridItemView> gridViews = new List<EndorphinGridItemView>();

        static readonly Color InactiveIconColor = new Color(0.58f, 0.58f, 0.62f, 0.85f);
        static readonly Color SelectedInactiveIconColor = new Color(0.95f, 0.95f, 0.98f, 1f);
        static readonly Color ActiveIconColor = Color.white;
        static readonly Color SelectedGlowColor = new Color(1f, 0.92f, 0.72f, 0.42f);
        static readonly Color ActiveCheckTint = new Color(0.55f, 1f, 0.68f, 1f);

        public static void BeginSession()
        {
            IsSessionActive = true;
            page = 0;
            selectedIndex = 0;
            CurrentUI = null;
            applyButton = null;
            leaveButton = null;
            headerTitleTmp = null;
            headerTipTmp = null;
            iconGridRoot = null;
            checkMarkSprite = null;
            gridViews.Clear();
        }

        public static void EndSession()
        {
            IsSessionActive = false;
            SafeDestroyTooltip();

            if (inputDriver != null)
            {
                UnityEngine.Object.Destroy(inputDriver);
                inputDriver = null;
            }

            if (fieldStop != null)
            {
                UnityEngine.Object.Destroy(fieldStop);
                fieldStop = null;
            }

            // 恢复场地移动
            if (FieldSystem.instance?.Playercontrol != null)
            {
                FieldSystem.instance.Playercontrol.enabled = true;
            }

            CurrentUI = null;
            applyButton = null;
            leaveButton = null;
            headerTitleTmp = null;
            headerTipTmp = null;
            iconGridRoot = null;
            checkMarkSprite = null;
            gridViews.Clear();
        }

        public static void Open()
        {
            if (IsSessionActive && CurrentUI != null && !CurrentUI.Equals(null))
            {
                ForceShow(CurrentUI);
                return;
            }

            BeginSession();
            try
            {
                ClearWaitQueueOfMist();

                // 与营火一致走 InstantiateActiveAddressable；靠 SetActiveUI Prefix 关掉 ActiveWait，避免进 WaitUi
                GameObject go = UIManager.InstantiateActiveAddressable(
                    UIManager.inst.AR_BloodyMistUpUI,
                    AddressableLoadManager.ManageType.EachStage);
                UI_BloodyMistUp ui = go != null ? go.GetComponent<UI_BloodyMistUp>() : null;
                if (ui == null)
                {
                    Debug.LogError("[DiffcultSystem] BloodyMistUp instantiate failed");
                    EndSession();
                    return;
                }

                ui.ActiveWait = false;
                ui.DisableBack = false;
                ClearWaitQueueOfMist();
                ForceShow(ui);
                Setup(ui);
                ForceShow(ui);
                Debug.Log("[DiffcultSystem] EndorphinMistUI opened, active=" + ui.gameObject.activeSelf);
            }
            catch (Exception e)
            {
                Debug.LogError("[DiffcultSystem] EndorphinMistUI.Open exception: " + e);
                EndSession();
            }
        }

        public static void ForceShow(UI_BloodyMistUp ui)
        {
            if (ui == null)
            {
                return;
            }

            ui.ActiveWait = false;
            ui.gameObject.SetActive(true);
            UIManager.SetActiveUIForce(ui);
            ui.transform.SetAsLastSibling();

            CanvasGroup cg = ui.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            foreach (CanvasGroup childCg in ui.GetComponentsInChildren<CanvasGroup>(true))
            {
                if (childCg == null)
                {
                    continue;
                }

                childCg.alpha = Mathf.Max(childCg.alpha, 1f);
                childCg.interactable = true;
                childCg.blocksRaycasts = true;
            }
        }

        static void ClearWaitQueueOfMist()
        {
            if (UIManager.WaitUi == null || UIManager.WaitUi.Count == 0)
            {
                return;
            }

            Queue<UI> kept = new Queue<UI>();
            while (UIManager.WaitUi.Count > 0)
            {
                UI u = UIManager.WaitUi.Dequeue();
                if (u == null || u.Equals(null))
                {
                    continue;
                }

                if (u is UI_BloodyMistUp)
                {
                    u.SelfDestroy();
                    continue;
                }

                kept.Enqueue(u);
            }

            while (kept.Count > 0)
            {
                UIManager.WaitUi.Enqueue(kept.Dequeue());
            }
        }

        public static void Setup(UI_BloodyMistUp ui)
        {
            if (ui == null)
            {
                return;
            }

            IsSessionActive = true;
            CurrentUI = ui;
            ui.Main = null;
            ui.DisableBack = false;

            BlockFieldInput(ui);
            // 先定位标题与按钮，确保后续白名单保护完整
            ApplyHeaderTexts(ui);
            EnsureButtons(ui);

            Canvas.ForceUpdateCanvases();

            // 提取原版对勾贴图作为已启用角标（若无则使用程序化对勾兜底）
            ExtractCheckSprite(ui);

            // 测算中段轨道区域，再整块隐藏原版轨道区并重建 2x5 纯图标网格
            RectTransform gridParent = FindPanelContainer(ui);
            TrackRegion region = MeasureTrackRegion(ui, gridParent);
            HideOriginalTrackArea(ui, gridParent, region);
            EnsureIconGrid(gridParent, region);

            RefreshPage(ui);
            RefreshSelection(ui);

            if (inputDriver == null)
            {
                inputDriver = ui.gameObject.AddComponent<EndorphinMistInput>();
            }
        }

        static void BlockFieldInput(UI_BloodyMistUp ui)
        {
            if (fieldStop == null)
            {
                fieldStop = ui.gameObject.AddComponent<PlayerStop>();
                fieldStop.Blur = false;
                fieldStop.CanStatOpen = false;
            }

            if (FieldSystem.instance?.Playercontrol != null)
            {
                FieldSystem.instance.Playercontrol.Stop();
                FieldSystem.instance.Playercontrol.enabled = false;
            }
        }

        struct TrackRegion
        {
            public bool Valid;
            public float CenterY;
            public float MinY;
            public float MaxY;
            public float SafeTopY;
            public float SafeBottomY;
        }

        static void ExtractCheckSprite(UI_BloodyMistUp ui)
        {
            if (checkMarkSprite != null)
            {
                return;
            }

            if (ui.ItemCheck != null)
            {
                foreach (GameObject check in ui.ItemCheck)
                {
                    if (check == null)
                    {
                        continue;
                    }

                    Image img = check.GetComponentInChildren<Image>(true);
                    if (img != null && img.sprite != null)
                    {
                        checkMarkSprite = img.sprite;
                        break;
                    }
                }
            }

            if (checkMarkSprite == null)
            {
                checkMarkSprite = GetOrCreateFallbackCheckSprite();
            }
        }

        /// <summary>
        /// 找到承载界面核心元素的公共面板容器（通常是主窗体底板或 UI 根）。
        /// </summary>
        static RectTransform FindPanelContainer(UI_BloodyMistUp ui)
        {
            List<Transform> anchors = new List<Transform>();
            if (ui.IconImage != null) anchors.Add(ui.IconImage.transform);
            if (ui.AdvantageText != null) anchors.Add(ui.AdvantageText.transform);
            if (ui.PenaltyText != null) anchors.Add(ui.PenaltyText.transform);
            if (ui.LevelText != null) anchors.Add(ui.LevelText.transform);

            Transform lca = FindLowestCommonAncestor(anchors, ui.transform);
            return (lca as RectTransform) ?? (ui.transform as RectTransform);
        }

        static Transform FindLowestCommonAncestor(List<Transform> nodes, Transform fallbackRoot)
        {
            if (nodes == null || nodes.Count == 0)
            {
                return fallbackRoot;
            }

            List<Transform> common = GetAncestorChain(nodes[0], fallbackRoot);
            for (int i = 1; i < nodes.Count; i++)
            {
                HashSet<Transform> other = new HashSet<Transform>(GetAncestorChain(nodes[i], fallbackRoot));
                common.RemoveAll(t => !other.Contains(t));
            }

            return common.Count > 0 ? common[0] : fallbackRoot;
        }

        static List<Transform> GetAncestorChain(Transform leaf, Transform stopRoot)
        {
            List<Transform> chain = new List<Transform>();
            Transform cur = leaf;
            while (cur != null)
            {
                chain.Add(cur);
                if (cur == stopRoot)
                {
                    break;
                }

                cur = cur.parent;
            }

            return chain;
        }

        /// <summary>
        /// 在 panelRoot 本地坐标系中测算原版血雾解锁轨道的纵向区间。
        /// </summary>
        static TrackRegion MeasureTrackRegion(UI_BloodyMistUp ui, RectTransform panelRoot)
        {
            TrackRegion region = new TrackRegion
            {
                Valid = false,
                CenterY = 45f,
                MinY = -45f,
                MaxY = 135f,
                SafeTopY = 140f,
                SafeBottomY = -60f
            };

            if (panelRoot == null)
            {
                return region;
            }

            float rawMinY = float.MaxValue;
            float rawMaxY = float.MinValue;
            bool hasTrack = false;

            AccumulateRectY(panelRoot, ui.UnlockInven != null ? ui.UnlockInven.transform as RectTransform : null, ref rawMinY, ref rawMaxY, ref hasTrack);
            AccumulateRectY(panelRoot, ui.UnlockInven2 != null ? ui.UnlockInven2.transform as RectTransform : null, ref rawMinY, ref rawMaxY, ref hasTrack);
            AccumulateRectY(panelRoot, ui.UnlockGuage != null ? ui.UnlockGuage.rectTransform : null, ref rawMinY, ref rawMaxY, ref hasTrack);

            if (ui.ItemCheck != null)
            {
                foreach (GameObject check in ui.ItemCheck)
                {
                    if (check != null)
                    {
                        AccumulateRectY(panelRoot, check.transform as RectTransform, ref rawMinY, ref rawMaxY, ref hasTrack);
                    }
                }
            }

            bool hasIcon = TryGetLocalBounds(panelRoot, ui.IconImage != null ? ui.IconImage.rectTransform : null, out Bounds iconBounds);
            bool hasAdv = TryGetLocalBounds(panelRoot, ui.AdvantageText != null ? ui.AdvantageText.rectTransform : null, out Bounds advBounds);
            bool hasPen = TryGetLocalBounds(panelRoot, ui.PenaltyText != null ? ui.PenaltyText.rectTransform : null, out Bounds penBounds);

            float textTopY = float.MinValue;
            if (hasAdv) textTopY = Mathf.Max(textTopY, advBounds.max.y);
            if (hasPen) textTopY = Mathf.Max(textTopY, penBounds.max.y);

            // 上边界留在大图标下方；下边界留在增益/减益上方小箭头之上
            float safeTop = hasIcon ? (iconBounds.center.y - Mathf.Max(55f, iconBounds.size.y * 0.42f)) : 180f;
            float safeBottom = textTopY > float.MinValue ? (textTopY + 55f) : -90f;

            if (hasTrack)
            {
                region.Valid = true;
                region.MinY = rawMinY;
                region.MaxY = rawMaxY;
                region.CenterY = (rawMinY + rawMaxY) * 0.5f;
            }
            else if (hasIcon && textTopY > float.MinValue)
            {
                region.Valid = true;
                region.CenterY = (safeTop + safeBottom) * 0.5f;
                region.MinY = region.CenterY - 75f;
                region.MaxY = region.CenterY + 75f;
            }

            // 保护边界确保上不撞大图标、下不撞增减益箭头
            region.SafeTopY = hasTrack ? Mathf.Min(Mathf.Max(rawMaxY + 60f, region.CenterY + 90f), safeTop) : safeTop;
            region.SafeBottomY = hasTrack ? Mathf.Max(Mathf.Min(rawMinY - 70f, region.CenterY - 95f), safeBottom) : safeBottom;

            // 若上下安全界发生轻微交叉，以轨道中心对称收敛
            if (region.SafeBottomY >= region.SafeTopY)
            {
                region.SafeTopY = region.CenterY + 80f;
                region.SafeBottomY = region.CenterY - 80f;
            }

            // 略微校正网格中心，使其居于安全区间内
            float midSafe = (region.SafeTopY + region.SafeBottomY) * 0.5f;
            if (region.CenterY > region.SafeTopY - 60f || region.CenterY < region.SafeBottomY + 60f)
            {
                region.CenterY = midSafe;
            }

            return region;
        }

        static void AccumulateRectY(RectTransform relativeTo, RectTransform target, ref float minY, ref float maxY, ref bool hasAny)
        {
            if (TryGetLocalBounds(relativeTo, target, out Bounds b))
            {
                minY = Mathf.Min(minY, b.min.y);
                maxY = Mathf.Max(maxY, b.max.y);
                hasAny = true;
            }
        }

        static bool TryGetLocalBounds(RectTransform relativeTo, RectTransform target, out Bounds bounds)
        {
            bounds = default(Bounds);
            if (relativeTo == null || target == null)
            {
                return false;
            }

            Vector3[] corners = new Vector3[4];
            target.GetWorldCorners(corners);

            Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                Vector3 local = relativeTo.InverseTransformPoint(corners[i]);
                min = Vector3.Min(min, local);
                max = Vector3.Max(max, local);
            }

            bounds = new Bounds();
            bounds.SetMinMax(min, max);
            return true;
        }

        /// <summary>
        /// 白名单保活 + 整块隐藏原版血雾中段轨道（横线/底框/1~4数字/竖线/剑柄/红色斜线/原版槽位）。
        /// </summary>
        static void HideOriginalTrackArea(UI_BloodyMistUp ui, RectTransform panelRoot, TrackRegion region)
        {
            HashSet<Transform> protectedAncestors = new HashSet<Transform>();
            HashSet<Transform> protectedSubtrees = new HashSet<Transform>();

            void ProtectNode(Transform tr)
            {
                if (tr == null)
                {
                    return;
                }

                protectedSubtrees.Add(tr);
                foreach (Transform anc in GetAncestorChain(tr, ui.transform))
                {
                    protectedAncestors.Add(anc);
                }
            }

            protectedAncestors.Add(ui.transform);
            if (panelRoot != null)
            {
                protectedAncestors.Add(panelRoot);
            }

            ProtectNode(ui.IconImage != null ? ui.IconImage.transform : null);
            ProtectNode(headerTitleTmp != null ? headerTitleTmp.transform : null);
            ProtectNode(headerTipTmp != null ? headerTipTmp.transform : null);
            ProtectNode(ui.AdvantageText != null ? ui.AdvantageText.transform : null);
            ProtectNode(ui.PenaltyText != null ? ui.PenaltyText.transform : null);
            ProtectNode(ui.LevelText != null ? ui.LevelText.transform : null);
            ProtectNode(ui.BtnText != null ? ui.BtnText.transform : null);
            ProtectNode(applyButton != null && !applyButton.Equals(null) ? applyButton.transform : null);
            ProtectNode(leaveButton != null && !leaveButton.Equals(null) ? leaveButton.transform : null);
            ProtectNode(iconGridRoot);

            // 保护顶部大图标横幅背景 & 增益/减益正上方的两个小箭头图标
            ProtectHeaderBannerAndEffectArrows(ui, panelRoot, protectedAncestors, protectedSubtrees);

            List<string> hiddenNames = new List<string>();

            // 1. 沿原版轨道核心字段向上找到最高的「非受保护祖先容器」，整块关闭
            List<Transform> trackSeeds = new List<Transform>();
            if (ui.UnlockGuage != null) trackSeeds.Add(ui.UnlockGuage.transform);
            if (ui.UnlockInven != null) trackSeeds.Add(ui.UnlockInven.transform);
            if (ui.UnlockInven2 != null) trackSeeds.Add(ui.UnlockInven2.transform);
            if (ui.ItemCheck != null)
            {
                foreach (GameObject check in ui.ItemCheck)
                {
                    if (check != null)
                    {
                        trackSeeds.Add(check.transform);
                    }
                }
            }

            foreach (Transform seed in trackSeeds)
            {
                Transform highest = FindHighestUnprotectedAncestor(seed, ui.transform, protectedAncestors);
                if (highest != null && highest.gameObject.activeSelf)
                {
                    highest.gameObject.SetActive(false);
                    hiddenNames.Add("Container:" + highest.name);
                }

                // 保险起见，种子自身也确保关闭
                if (seed != null && seed.gameObject.activeSelf)
                {
                    seed.gameObject.SetActive(false);
                }
            }

            if (ui.UnlockGuage != null)
            {
                ui.UnlockGuage.fillAmount = 0f;
            }

            // 2. 清扫散落在中段红框区间内的同级装饰图与数字/解禁文案（不碰主底板及受保护子树）
            foreach (Graphic g in ui.GetComponentsInChildren<Graphic>(true))
            {
                if (g == null || !g.gameObject.activeInHierarchy)
                {
                    continue;
                }

                Transform tr = g.transform;
                if (IsProtected(tr, protectedAncestors, protectedSubtrees))
                {
                    continue;
                }

                // 文本过滤：隐藏原版阶段数字 (1~5) 或解禁提示
                TextMeshProUGUI tmp = g as TextMeshProUGUI;
                if (tmp != null)
                {
                    string stripped = StripRich(tmp.text);
                    if (IsTrackNumberOrUnlockText(stripped))
                    {
                        HideGo(tmp.gameObject);
                        hiddenNames.Add("TMP:" + tmp.name + "(" + stripped + ")");
                        continue;
                    }
                }

                if (!TryGetLocalBounds(panelRoot, g.rectTransform, out Bounds b))
                {
                    continue;
                }

                float h = b.size.y;
                float w = b.size.x;

                // 跳过整窗主背景板或全屏暗幕
                if (h > 300f)
                {
                    continue;
                }

                // 只要图形中心落在原版轨道纵向安全带内，一律视为红框区残留装饰并隐藏
                if (b.center.y >= region.SafeBottomY && b.center.y <= region.SafeTopY)
                {
                    HideGo(g.gameObject);
                    hiddenNames.Add($"Band:{g.name}({w:F0}x{h:F0},y={b.center.y:F0})");
                    continue;
                }

                // 补充：紧贴原版轨道带边缘的纯装饰细线（横线/竖线）
                if ((w > 80f && h > 0f && h <= 8f) || (h > 60f && w > 0f && w <= 8f))
                {
                    if (b.center.y >= region.SafeBottomY - 40f && b.center.y <= region.SafeTopY + 40f)
                    {
                        HideGo(g.gameObject);
                        hiddenNames.Add("Line:" + g.name);
                    }
                }
            }

            Debug.Log("[DiffcultSystem] EndorphinMistUI track hidden (" + hiddenNames.Count + "): " + string.Join(", ", hiddenNames));
        }

        static void ProtectHeaderBannerAndEffectArrows(
            UI_BloodyMistUp ui,
            RectTransform panelRoot,
            HashSet<Transform> protectedAncestors,
            HashSet<Transform> protectedSubtrees)
        {
            if (panelRoot == null)
            {
                return;
            }

            bool hasIcon = TryGetLocalBounds(panelRoot, ui.IconImage != null ? ui.IconImage.rectTransform : null, out Bounds iconB);
            bool hasAdv = TryGetLocalBounds(panelRoot, ui.AdvantageText != null ? ui.AdvantageText.rectTransform : null, out Bounds advB);
            bool hasPen = TryGetLocalBounds(panelRoot, ui.PenaltyText != null ? ui.PenaltyText.rectTransform : null, out Bounds penB);

            foreach (Image img in ui.GetComponentsInChildren<Image>(true))
            {
                if (img == null || !img.gameObject.activeInHierarchy)
                {
                    continue;
                }

                // 绝不把原版槽位/进度条子节点误加入保护
                if ((ui.UnlockGuage != null && img.transform.IsChildOf(ui.UnlockGuage.transform)) ||
                    (ui.UnlockInven != null && img.transform.IsChildOf(ui.UnlockInven.transform)) ||
                    (ui.UnlockInven2 != null && img.transform.IsChildOf(ui.UnlockInven2.transform)))
                {
                    continue;
                }

                if (!TryGetLocalBounds(panelRoot, img.rectTransform, out Bounds b))
                {
                    continue;
                }

                bool protect = false;

                // 顶部大图标所在的暗红网格横幅条（与 IconImage 垂直中线高度接近）
                if (hasIcon && Mathf.Abs(b.center.y - iconB.center.y) <= 50f && b.size.y <= 220f)
                {
                    protect = true;
                }

                // 增益文案正上方的白色双箭头小图标
                if (!protect && hasAdv && b.size.x <= 140f && b.size.y <= 120f)
                {
                    float dy = b.center.y - advB.max.y;
                    float dx = Mathf.Abs(b.center.x - advB.center.x);
                    if (dy >= -20f && dy <= 110f && dx <= 140f)
                    {
                        protect = true;
                    }
                }

                // 减益文案正上方的红色双箭头小图标
                if (!protect && hasPen && b.size.x <= 140f && b.size.y <= 120f)
                {
                    float dy = b.center.y - penB.max.y;
                    float dx = Mathf.Abs(b.center.x - penB.center.x);
                    if (dy >= -20f && dy <= 110f && dx <= 140f)
                    {
                        protect = true;
                    }
                }

                if (protect)
                {
                    protectedSubtrees.Add(img.transform);
                    foreach (Transform anc in GetAncestorChain(img.transform, ui.transform))
                    {
                        protectedAncestors.Add(anc);
                    }
                }
            }
        }

        static Transform FindHighestUnprotectedAncestor(Transform start, Transform root, HashSet<Transform> protectedAncestors)
        {
            if (start == null || start == root)
            {
                return null;
            }

            Transform cur = start;
            Transform highest = protectedAncestors.Contains(cur) ? null : cur;

            while (cur.parent != null && cur.parent != root)
            {
                if (protectedAncestors.Contains(cur.parent))
                {
                    break;
                }

                cur = cur.parent;
                highest = cur;
            }

            return highest;
        }

        static bool IsProtected(Transform tr, HashSet<Transform> protectedAncestors, HashSet<Transform> protectedSubtrees)
        {
            if (tr == null)
            {
                return true;
            }

            if (protectedAncestors.Contains(tr))
            {
                return true;
            }

            Transform cur = tr;
            while (cur != null)
            {
                if (protectedSubtrees.Contains(cur))
                {
                    return true;
                }

                cur = cur.parent;
            }

            return false;
        }

        static bool IsTrackNumberOrUnlockText(string stripped)
        {
            if (string.IsNullOrEmpty(stripped))
            {
                return false;
            }

            if (stripped == "1" || stripped == "2" || stripped == "3" || stripped == "4" || stripped == "5")
            {
                return true;
            }

            return stripped.Contains("阶段性") || stripped.Contains("解禁") || stripped.Contains("通关") ||
                   stripped.Contains("Unlock") || stripped.Contains("Clear") || stripped.Contains("白色墓地");
        }

        static void HideGo(GameObject go)
        {
            if (go != null && go.activeSelf)
            {
                go.SetActive(false);
            }
        }

        /// <summary>
        /// 在原版中段轨道位置创建纯净的 2 行 x 5 列脑啡肽图标网格容器。
        /// </summary>
        static void EnsureIconGrid(RectTransform panelRoot, TrackRegion region)
        {
            if (panelRoot == null)
            {
                return;
            }

            if (iconGridRoot == null || iconGridRoot.Equals(null))
            {
                Transform existing = panelRoot.Find("EndorphinIconGrid");
                if (existing != null)
                {
                    UnityEngine.Object.Destroy(existing.gameObject);
                }

                GameObject gridGo = new GameObject("EndorphinIconGrid", typeof(RectTransform), typeof(GridLayoutGroup));
                gridGo.transform.SetParent(panelRoot, false);
                iconGridRoot = gridGo.GetComponent<RectTransform>();
            }

            float availH = Mathf.Max(140f, region.SafeTopY - region.SafeBottomY);
            float spacingY = availH >= 175f ? 14f : 10f;
            float cellEdge = Mathf.Clamp((availH - spacingY - 8f) * 0.5f, 60f, 74f);
            float spacingX = 28f;

            float totalW = GridColumns * cellEdge + (GridColumns - 1) * spacingX + 16f;
            float totalH = GridRows * cellEdge + (GridRows - 1) * spacingY + 8f;

            iconGridRoot.anchorMin = new Vector2(0.5f, 0.5f);
            iconGridRoot.anchorMax = new Vector2(0.5f, 0.5f);
            iconGridRoot.pivot = new Vector2(0.5f, 0.5f);
            iconGridRoot.anchoredPosition = new Vector2(0f, region.CenterY);
            iconGridRoot.sizeDelta = new Vector2(totalW, totalH);
            iconGridRoot.localScale = Vector3.one;

            GridLayoutGroup grid = iconGridRoot.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(cellEdge, cellEdge);
            grid.spacing = new Vector2(spacingX, spacingY);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = GridColumns;

            iconGridRoot.gameObject.SetActive(true);
        }

        static void ApplyHeaderTexts(UI_BloodyMistUp ui)
        {
            foreach (Localize loc in ui.GetComponentsInChildren<Localize>(true))
            {
                if (loc == null)
                {
                    continue;
                }

                string term = loc.Term ?? "";
                // 标题 / 说明使用 I2 词条，禁用后改为手写
                if (term.Contains("BloodyMist") || term.Contains("BloodMist") || term.Contains("血雾"))
                {
                    loc.enabled = false;
                }
            }

            TextMeshProUGUI title = null;
            TextMeshProUGUI tip = null;
            foreach (TextMeshProUGUI tmp in ui.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp == null || !tmp.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (tmp == ui.AdvantageText || tmp == ui.PenaltyText || tmp == ui.LevelText || tmp == ui.BtnText)
                {
                    continue;
                }

                string t = StripRich(tmp.text);
                if (t == TitleText || (t.Contains("血雾") && t.Length <= 8))
                {
                    title = tmp;
                }
                else if (t == DescText || t.Contains("血雾阶段") || t.Contains("调查期间") || t.Contains("BloodMist") || t.Contains("Desc"))
                {
                    tip = tmp;
                }
            }

            // 回退：按纵向位置取最上方两个 TMP 作为标题/提示
            if (title == null || tip == null)
            {
                List<TextMeshProUGUI> candidates = new List<TextMeshProUGUI>();
                foreach (TextMeshProUGUI tmp in ui.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    if (tmp == null || !tmp.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    if (tmp == ui.AdvantageText || tmp == ui.PenaltyText || tmp == ui.LevelText || tmp == ui.BtnText)
                    {
                        continue;
                    }

                    if (leaveButton != null && !leaveButton.Equals(null) && tmp.transform.IsChildOf(leaveButton.transform))
                    {
                        continue;
                    }

                    candidates.Add(tmp);
                }

                candidates.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
                if (title == null && candidates.Count > 0)
                {
                    title = candidates[0];
                }

                if (tip == null && candidates.Count > 1)
                {
                    tip = candidates[1];
                }
            }

            headerTitleTmp = title;
            headerTipTmp = tip;

            if (title != null)
            {
                DisableLocalize(title.gameObject);
                title.text = TitleText;
            }

            if (tip != null)
            {
                DisableLocalize(tip.gameObject);
                tip.text = DescText;
            }
        }

        static string StripRich(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return "";
            }

            return Regex.Replace(s, "<.*?>", "").Trim();
        }

        static void DisableLocalize(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            foreach (Localize loc in go.GetComponentsInChildren<Localize>(true))
            {
                loc.enabled = false;
            }
        }

        static void EnsureButtons(UI_BloodyMistUp ui)
        {
            if (ui.BtnText != null)
            {
                DisableLocalize(ui.BtnText.gameObject);
                ui.BtnText.text = "应用";
                applyButton = ui.BtnText.GetComponentInParent<Button>();
            }

            if (applyButton == null)
            {
                applyButton = ui.GetComponentInChildren<Button>(true);
            }

            if (applyButton != null)
            {
                applyButton.onClick.RemoveAllListeners();
                applyButton.onClick.AddListener(ApplySelected);
                DisableLocalize(applyButton.gameObject);
                SetButtonLabel(applyButton, "应用");
            }

            // 离开按钮：与应用横向并排
            if ((leaveButton == null || leaveButton.Equals(null)) && applyButton != null)
            {
                Transform existingLeave = applyButton.transform.parent != null
                    ? applyButton.transform.parent.Find("EndorphinLeaveButton")
                    : null;
                if (existingLeave != null)
                {
                    leaveButton = existingLeave.GetComponent<Button>();
                }
                else
                {
                    GameObject leaveGo = UnityEngine.Object.Instantiate(applyButton.gameObject, applyButton.transform.parent);
                    leaveGo.name = "EndorphinLeaveButton";
                    leaveButton = leaveGo.GetComponent<Button>();
                }

                LayoutButtonsHorizontal(applyButton, leaveButton);
            }

            if (leaveButton != null && !leaveButton.Equals(null))
            {
                leaveButton.onClick.RemoveAllListeners();
                leaveButton.onClick.AddListener(Leave);
                DisableLocalize(leaveButton.gameObject);
                SetButtonLabel(leaveButton, "离开");
                LayoutButtonsHorizontal(applyButton, leaveButton);
            }
        }

        static void SetButtonLabel(Button btn, string text)
        {
            if (btn == null)
            {
                return;
            }

            foreach (TextMeshProUGUI tmp in btn.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                DisableLocalize(tmp.gameObject);
                tmp.text = text;
            }

            foreach (Text t in btn.GetComponentsInChildren<Text>(true))
            {
                t.text = text;
            }
        }

        static void LayoutButtonsHorizontal(Button apply, Button leave)
        {
            if (apply == null || leave == null)
            {
                return;
            }

            RectTransform applyRt = apply.GetComponent<RectTransform>();
            RectTransform leaveRt = leave.GetComponent<RectTransform>();
            if (applyRt == null || leaveRt == null)
            {
                return;
            }

            Vector2 size = applyRt.sizeDelta;
            if (size.x < 10f)
            {
                size = new Vector2(360f, applyRt.rect.height > 10f ? applyRt.rect.height : 64f);
            }

            float halfW = Mathf.Max(160f, size.x * 0.48f);
            float gap = 24f;
            Vector2 center = applyRt.anchoredPosition;

            // 若离开按钮已偏移过，以两者中点为中心
            if (Mathf.Abs(leaveRt.anchoredPosition.x - applyRt.anchoredPosition.x) > 1f ||
                Mathf.Abs(leaveRt.anchoredPosition.y - applyRt.anchoredPosition.y) > 1f)
            {
                center = (applyRt.anchoredPosition + leaveRt.anchoredPosition) * 0.5f;
            }

            applyRt.sizeDelta = new Vector2(halfW, size.y);
            leaveRt.sizeDelta = new Vector2(halfW, size.y);
            applyRt.anchoredPosition = new Vector2(center.x - halfW * 0.5f - gap * 0.5f, center.y);
            leaveRt.anchoredPosition = new Vector2(center.x + halfW * 0.5f + gap * 0.5f, center.y);
        }

        static List<string> Keys => EndorphinRelic.endorphinList;

        static void RefreshPage(UI_BloodyMistUp ui)
        {
            SafeDestroyTooltip();
            gridViews.Clear();

            if (iconGridRoot == null || iconGridRoot.Equals(null))
            {
                return;
            }

            for (int i = iconGridRoot.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(iconGridRoot.GetChild(i).gameObject);
            }

            int start = page * PageSize;
            int count = Mathf.Min(PageSize, Mathf.Max(0, Keys.Count - start));
            for (int i = 0; i < count; i++)
            {
                int globalIndex = start + i;
                string key = Keys[globalIndex];
                ItemBase item = ItemBase.GetItem(key, 1);
                EndorphinGridItemView view = CreateGridItemView(iconGridRoot, globalIndex, key, item);
                gridViews.Add(view);
            }

            RefreshGridVisuals();
        }

        static EndorphinGridItemView CreateGridItemView(RectTransform parent, int globalIndex, string key, ItemBase item)
        {
            // 根节点：纯透明点击/悬停热区（不缩放，避免原版 Tooltip 挂载在节点下时跟着缩放）
            GameObject cellGo = new GameObject("EndorphinIcon_" + globalIndex, typeof(RectTransform), typeof(Image));
            cellGo.transform.SetParent(parent, false);
            Image hitArea = cellGo.GetComponent<Image>();
            hitArea.color = new Color(1f, 1f, 1f, 0f);
            hitArea.raycastTarget = true;

            // 选中态无边框柔和光晕（仅选中时显示）
            GameObject glowGo = new GameObject("SelectionGlow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(cellGo.transform, false);
            RectTransform glowRt = glowGo.GetComponent<RectTransform>();
            glowRt.anchorMin = Vector2.zero;
            glowRt.anchorMax = Vector2.one;
            glowRt.offsetMin = new Vector2(-10f, -10f);
            glowRt.offsetMax = new Vector2(10f, 10f);
            Image glowImg = glowGo.GetComponent<Image>();
            glowImg.sprite = GetOrCreateSelectionGlowSprite();
            glowImg.color = SelectedGlowColor;
            glowImg.raycastTarget = false;
            glowGo.SetActive(false);

            // 脑啡肽纯图标（无任何底框）
            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(cellGo.transform, false);
            RectTransform iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = Vector2.zero;
            iconRt.anchorMax = Vector2.one;
            iconRt.offsetMin = new Vector2(2f, 2f);
            iconRt.offsetMax = new Vector2(-2f, -2f);
            Image iconImg = iconGo.GetComponent<Image>();
            iconImg.sprite = item != null ? item.GetSprite : null;
            iconImg.preserveAspect = true;
            iconImg.color = InactiveIconColor;
            iconImg.raycastTarget = false;

            // 已启用对勾角标（右下角）
            GameObject checkGo = new GameObject("CheckMark", typeof(RectTransform), typeof(Image));
            checkGo.transform.SetParent(cellGo.transform, false);
            RectTransform checkRt = checkGo.GetComponent<RectTransform>();
            checkRt.anchorMin = new Vector2(1f, 0f);
            checkRt.anchorMax = new Vector2(1f, 0f);
            checkRt.pivot = new Vector2(1f, 0f);
            checkRt.sizeDelta = new Vector2(24f, 24f);
            checkRt.anchoredPosition = new Vector2(3f, -3f);
            Image checkImg = checkGo.GetComponent<Image>();
            checkImg.sprite = checkMarkSprite != null ? checkMarkSprite : GetOrCreateFallbackCheckSprite();
            checkImg.preserveAspect = true;
            checkImg.color = checkMarkSprite != null && checkMarkSprite != cachedFallbackCheckSprite
                ? Color.white
                : ActiveCheckTint;
            checkImg.raycastTarget = false;
            checkGo.SetActive(false);

            EndorphinGridItemView view = cellGo.AddComponent<EndorphinGridItemView>();
            view.Init(globalIndex, key, item, iconImg, glowGo, checkGo);
            return view;
        }

        static void RefreshGridVisuals()
        {
            for (int i = 0; i < gridViews.Count; i++)
            {
                EndorphinGridItemView view = gridViews[i];
                if (view == null || view.Equals(null))
                {
                    continue;
                }

                bool selected = view.GlobalIndex == selectedIndex;
                bool active = IsActive(view.Key);
                view.SetVisualState(selected, active);
            }
        }

        public static void SelectIndex(int index)
        {
            if (index < 0 || index >= Keys.Count || CurrentUI == null)
            {
                return;
            }

            int newPage = index / PageSize;
            selectedIndex = index;
            if (newPage != page)
            {
                page = newPage;
                RefreshPage(CurrentUI);
            }

            RefreshSelection(CurrentUI);
        }

        public static void MoveSelection(int delta)
        {
            if (Keys.Count == 0)
            {
                return;
            }

            int next = (selectedIndex + delta) % Keys.Count;
            if (next < 0)
            {
                next += Keys.Count;
            }

            SelectIndex(next);
        }

        static void RefreshSelection(UI_BloodyMistUp ui)
        {
            if (Keys.Count == 0)
            {
                return;
            }

            if (selectedIndex < 0 || selectedIndex >= Keys.Count)
            {
                selectedIndex = 0;
            }

            string key = Keys[selectedIndex];
            ItemBase item = ItemBase.GetItem(key, 1);

            if (ui.LevelText != null)
            {
                ui.LevelText.text = item?.GetName ?? key;
            }

            // 中央大 ICON：用当前选中脑啡肽图；去掉可能的色调遮罩
            if (ui.IconImage != null && item != null)
            {
                ui.IconImage.sprite = item.GetSprite;
                ui.IconImage.color = Color.white;
                ui.IconImage.enabled = ui.IconImage.sprite != null;
                ui.IconImage.raycastTarget = false;
            }

            SplitDescription(key, out string advantage, out string penalty);
            if (ui.AdvantageText != null)
            {
                ui.AdvantageText.text = advantage;
            }

            if (ui.PenaltyText != null)
            {
                ui.PenaltyText.text = penalty;
            }

            bool already = IsActive(key);
            if (applyButton != null && !applyButton.Equals(null))
            {
                applyButton.interactable = !already;
                SetButtonLabel(applyButton, already ? "已启用" : "应用");
            }

            if (leaveButton != null && !leaveButton.Equals(null))
            {
                SetButtonLabel(leaveButton, "离开");
            }

            RefreshGridVisuals();
        }

        public static void ApplySelected()
        {
            if (!IsSessionActive || CurrentUI == null || selectedIndex < 0 || selectedIndex >= Keys.Count)
            {
                return;
            }

            string key = Keys[selectedIndex];
            if (IsActive(key))
            {
                RefreshSelection(CurrentUI);
                return;
            }

            EndorphinRelic.EnableEndorphin(key);
            RefreshSelection(CurrentUI);
        }

        public static void Leave()
        {
            UI_BloodyMistUp ui = CurrentUI;
            EndSession();
            if (ui != null)
            {
                ui.SelfDestroy();
            }
        }

        public static void SafeDestroyTooltip()
        {
            try
            {
                ToolTipWindow.ToolTipDestroy();
            }
            catch
            {
            }
        }

        static bool IsActive(string key)
        {
            return EndorphinSave.Instance.endorphinActiveList.Exists(a => a == key);
        }

        static Sprite GetOrCreateSelectionGlowSprite()
        {
            if (cachedSelectionGlowSprite != null)
            {
                return cachedSelectionGlowSprite;
            }

            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = (size - 1) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - dist);
                    // 中心柔和光晕，边缘自然淡出，无生硬方框
                    a = a * a;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            cachedSelectionGlowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return cachedSelectionGlowSprite;
        }

        static Sprite GetOrCreateFallbackCheckSprite()
        {
            if (cachedFallbackCheckSprite != null)
            {
                return cachedFallbackCheckSprite;
            }

            const int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = (size - 1) * 0.5f;

            Vector2 p0 = new Vector2(8.5f, 15.5f);
            Vector2 p1 = new Vector2(13.5f, 10.5f);
            Vector2 p2 = new Vector2(23.5f, 21.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    if (r > half)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float bgAlpha = Mathf.Clamp01((half - r) * 1.4f);
                    Color col = new Color(0.12f, 0.24f, 0.16f, 0.92f * bgAlpha);

                    // 细外环
                    if (r >= half - 2.1f)
                    {
                        col = Color.Lerp(col, new Color(0.65f, 1f, 0.75f, bgAlpha), 0.75f);
                    }

                    // 白色对勾折线
                    Vector2 p = new Vector2(x, y);
                    float d = Mathf.Min(DistToSegment(p, p0, p1), DistToSegment(p, p1, p2));
                    if (d < 2.2f)
                    {
                        float stroke = Mathf.Clamp01((2.2f - d) * 1.2f);
                        col = Color.Lerp(col, Color.white, stroke);
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            cachedFallbackCheckSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return cachedFallbackCheckSprite;
        }

        static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 1e-5f)
            {
                return Vector2.Distance(p, a);
            }

            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            return Vector2.Distance(p, a + ab * t);
        }

        internal static Color GetIconColor(bool selected, bool active)
        {
            if (active)
            {
                return ActiveIconColor;
            }

            return selected ? SelectedInactiveIconColor : InactiveIconColor;
        }

        public static void SplitDescription(string key, out string advantage, out string penalty)
        {
            advantage = "";
            penalty = "";
            string desc = null;
            try
            {
                desc = new GDEItem_PassiveData(key).Description;
            }
            catch
            {
                ItemBase item = ItemBase.GetItem(key, 1);
                desc = item?.GetDescription;
            }

            if (string.IsNullOrEmpty(desc))
            {
                return;
            }

            string[] parts = Regex.Split(desc, @"<color=#FFDEAD>.*?</color>", RegexOptions.Singleline);
            if (parts.Length >= 2)
            {
                advantage = CleanupEffectBlock(parts[0]);
                Match m = Regex.Match(desc, @"<color=#FFDEAD>.*?</color>(.*)$", RegexOptions.Singleline);
                penalty = m.Success ? CleanupEffectBlock(m.Groups[1].Value) : CleanupEffectBlock(parts[1]);
            }
            else
            {
                int idx = desc.IndexOf("拮抗", StringComparison.Ordinal);
                if (idx >= 0)
                {
                    advantage = CleanupEffectBlock(desc.Substring(0, idx));
                    penalty = CleanupEffectBlock(desc.Substring(idx));
                }
                else
                {
                    advantage = CleanupEffectBlock(desc);
                }
            }
        }

        static string CleanupEffectBlock(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }

            text = Regex.Replace(text, @"<color=#98F5FF>.*?</color>", "", RegexOptions.Singleline);
            text = Regex.Replace(text, @"[-+]\s*拮抗.*", "", RegexOptions.Singleline);
            text = text.Replace("\r\n", "\n").Trim();
            while (text.StartsWith("\n"))
            {
                text = text.Substring(1);
            }

            return text.Trim();
        }
    }

    /// <summary>
    /// 2x5 纯图标网格单元格：负责点击选择、悬停弹出原版遗物 Tooltip 以及选中/启用视觉状态。
    /// </summary>
    public class EndorphinGridItemView : MonoBehaviour,
        IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public int GlobalIndex { get; private set; }
        public string Key { get; private set; }

        ItemBase item;
        Image iconImage;
        GameObject selectionGlow;
        GameObject checkMark;
        bool isSelected;
        bool isActive;
        bool isHovered;

        public void Init(int globalIndex, string key, ItemBase itemBase, Image icon, GameObject glow, GameObject check)
        {
            GlobalIndex = globalIndex;
            Key = key;
            item = itemBase;
            iconImage = icon;
            selectionGlow = glow;
            checkMark = check;
        }

        public void SetVisualState(bool selected, bool active)
        {
            isSelected = selected;
            isActive = active;
            ApplyVisuals();
        }

        void ApplyVisuals()
        {
            if (selectionGlow != null)
            {
                selectionGlow.SetActive(isSelected);
            }

            if (checkMark != null)
            {
                checkMark.SetActive(isActive);
            }

            if (iconImage != null)
            {
                Color c = EndorphinMistUI.GetIconColor(isSelected, isActive);
                if (isHovered && !isActive && !isSelected)
                {
                    c = new Color(0.82f, 0.82f, 0.86f, 0.96f);
                }

                iconImage.color = c;
                float scale = isSelected ? 1.14f : (isHovered ? 1.08f : 1f);
                iconImage.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Select();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Select();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return;
            }

            isHovered = true;
            ApplyVisuals();

            if (item != null)
            {
                try
                {
                    ToolTipWindow.itemTooltip(transform, item);
                }
                catch
                {
                }
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (isHovered)
            {
                isHovered = false;
                ApplyVisuals();
                EndorphinMistUI.SafeDestroyTooltip();
            }
        }

        void OnDisable()
        {
            if (isHovered)
            {
                isHovered = false;
                EndorphinMistUI.SafeDestroyTooltip();
            }
        }

        void OnDestroy()
        {
            if (isHovered)
            {
                isHovered = false;
                EndorphinMistUI.SafeDestroyTooltip();
            }
        }

        void Select()
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return;
            }

            if (GlobalIndex >= 0 && GlobalIndex < EndorphinRelic.endorphinList.Count)
            {
                EndorphinMistUI.SelectIndex(GlobalIndex);
            }
        }
    }

    public class EndorphinMistInput : MonoBehaviour
    {
        void Update()
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return;
            }

            // 持续压制场地移动（防止 PlayerStop 被其它逻辑关掉后漏键）
            if (FieldSystem.instance?.Playercontrol != null && FieldSystem.instance.Playercontrol.enabled)
            {
                FieldSystem.instance.Playercontrol.Stop();
                FieldSystem.instance.Playercontrol.enabled = false;
            }

            bool left = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
            bool right = Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
            bool up = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
            bool down = Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);

            try
            {
                left = left
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT)
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT);
                right = right
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT)
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT);
                up = up
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP)
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_UP);
                down = down
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN)
                    || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_DOWN);
            }
            catch
            {
            }

            if (left)
            {
                EndorphinMistUI.MoveSelection(-1);
            }
            else if (right)
            {
                EndorphinMistUI.MoveSelection(1);
            }
            else if (up)
            {
                EndorphinMistUI.MoveSelection(-EndorphinMistUI.GridColumns);
            }
            else if (down)
            {
                EndorphinMistUI.MoveSelection(EndorphinMistUI.GridColumns);
            }
        }
    }

    /// <summary>
    /// 打开脑啡肽界面时，禁止血雾 UI 因 ActiveWait 进入 WaitUi。
    /// </summary>
    [HarmonyPatch(typeof(UIManager), nameof(UIManager.SetActiveUI))]
    public static class UIManager_SetActiveUI_Endorphin_Patch
    {
        [HarmonyPrefix]
        static void Prefix(GameObject go)
        {
            if (!EndorphinMistUI.IsSessionActive || go == null)
            {
                return;
            }

            UI_BloodyMistUp mist = go.GetComponent<UI_BloodyMistUp>();
            if (mist != null)
            {
                mist.ActiveWait = false;
            }
        }
    }

    [HarmonyPatch(typeof(UI_BloodyMistUp), nameof(UI_BloodyMistUp.Init))]
    public static class UI_BloodyMistUp_Init_Endorphin_Patch
    {
        [HarmonyPrefix]
        static bool Prefix(UI_BloodyMistUp __instance)
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return true;
            }

            EndorphinMistUI.ForceShow(__instance);
            EndorphinMistUI.Setup(__instance);
            return false;
        }
    }

    [HarmonyPatch(typeof(UI_BloodyMistUp), nameof(UI_BloodyMistUp.Apply))]
    public static class UI_BloodyMistUp_Apply_Endorphin_Patch
    {
        [HarmonyPrefix]
        static bool Prefix()
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return true;
            }

            EndorphinMistUI.ApplySelected();
            return false;
        }
    }

    [HarmonyPatch(typeof(UI_BloodyMistUp), nameof(UI_BloodyMistUp.ESC))]
    public static class UI_BloodyMistUp_ESC_Endorphin_Patch
    {
        [HarmonyPrefix]
        static bool Prefix()
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return true;
            }

            EndorphinMistUI.Leave();
            return false;
        }
    }

    [HarmonyPatch(typeof(UI_BloodyMistUp), "Update")]
    public static class UI_BloodyMistUp_Update_Endorphin_Patch
    {
        [HarmonyPrefix]
        static bool Prefix(UI_BloodyMistUp __instance)
        {
            if (!EndorphinMistUI.IsSessionActive)
            {
                return true;
            }

            if (__instance.Apply_HolKey != null && __instance.Apply_HolKey.GetHoldKeyDown())
            {
                EndorphinMistUI.ApplySelected();
            }

            return false;
        }
    }
}
