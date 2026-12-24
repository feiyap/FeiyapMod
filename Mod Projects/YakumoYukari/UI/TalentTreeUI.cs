using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod;
using ChronoArkMod.ModData;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫「梦境与现实之间」潜能树界面（《东方年代记》构图 × 《超时空方舟》原版素材拼接）。
    /// - 角色界面（CharStatV4）非战斗状态下在升级按钮旁显示「境界」入口按钮；
    /// - 打开后全屏等比适配 1280x900 潜能树画布：深空星云 + 对称神圣光锥 + 顶部光球 + 三列 24 张竖长符札卡
    ///   （未激活灰阶 / 激活全彩 / 金绿青灰原版框 / 壹~伍阶位印章 / 右下角数字角标）+ 右上金属星盘圆盘 HUD + 底部原版详情条。
    /// </summary>
    public static class TalentTreeUI
    {
        private const float DesignW = 1280f;
        private const float DesignH = 900f;
        private const float CardW = 66f;
        private const float CardH = 92f;
        private const float EntryBtnW = 92f;
        private const float EntryBtnH = 44f;
        private const float GapFromLevelUp = 14f;

        // 24 个支线节点的 1280x900 精准坐标与和风阶位印章（1:1 复刻精修版参考图）
        private struct NodeLayout
        {
            public float X;
            public float Y;
            public string TierKanji;
            public NodeLayout(float x, float y, string tier)
            {
                X = x;
                Y = y;
                TierKanji = tier;
            }
        }

        private static readonly Dictionary<string, NodeLayout> Layouts = new Dictionary<string, NodeLayout>
        {
            // A 支线：隙间时律（倒计时专精）
            { "A1", new NodeLayout(215f, 102f, "壹") },
            { "A2", new NodeLayout(138f, 224f, "贰") },
            { "A3", new NodeLayout(292f, 224f, "贰") },
            { "A4", new NodeLayout(138f, 402f, "叁") },
            { "A5", new NodeLayout(292f, 402f, "叁") },
            { "A6", new NodeLayout(138f, 528f, "肆") },
            { "A7", new NodeLayout(292f, 528f, "肆") },
            { "A8", new NodeLayout(215f, 654f, "伍") },

            // B 支线：境界裂变（强化自身专精，中路沐浴神光）
            { "B1", new NodeLayout(610f, 146f, "壹") },
            { "B2", new NodeLayout(530f, 268f, "贰") },
            { "B3", new NodeLayout(690f, 268f, "贰") },
            { "B4", new NodeLayout(530f, 446f, "叁") },
            { "B5", new NodeLayout(690f, 446f, "叁") },
            { "B6", new NodeLayout(530f, 570f, "肆") },
            { "B7", new NodeLayout(690f, 570f, "肆") },
            { "B8", new NodeLayout(610f, 694f, "伍") },

            // C 支线：博丽大结界（辅助增益与坦克专精）
            { "C1", new NodeLayout(1025f, 214f, "壹") },
            { "C2", new NodeLayout(945f,  326f, "贰") },
            { "C3", new NodeLayout(1105f, 326f, "贰") },
            { "C4", new NodeLayout(945f,  486f, "叁") },
            { "C5", new NodeLayout(1105f, 486f, "叁") },
            { "C6", new NodeLayout(945f,  598f, "肆") },
            { "C7", new NodeLayout(1105f, 598f, "肆") },
            { "C8", new NodeLayout(1025f, 706f, "伍") },
        };

        private static GameObject _entryBtnObj;
        private static GameObject _entryBadgeObj;
        private static TextMeshProUGUI _entryBadgeText;
        private static CharStatV4 _boundUi;
        private static Character _boundYukari;
        private static TMP_FontAsset _cachedFont;
        private static Material _cachedFontMat;

        private static GameObject _modalRoot;
        private static RectTransform _stageRoot;
        private static TextMeshProUGUI _lvNumText;
        private static TextMeshProUGUI _remPtsText;
        private static TextMeshProUGUI _spentPtsText;
        private static Button _resetBtn;
        private static Image _resetBtnImg;
        private static TextMeshProUGUI _resetBtnText;

        private static Image _detailThumbImg;
        private static Image _detailThumbFrame;
        private static TextMeshProUGUI _detailTitleText;
        private static TextMeshProUGUI _detailSubText;
        private static TextMeshProUGUI _detailDescText;
        private static Button _activateBtn;
        private static Image _activateBtnImg;
        private static TextMeshProUGUI _activateBtnText;
        private static TextMeshProUGUI _detailStatsText;

        private static readonly Dictionary<string, CardWidget> _cardWidgets = new Dictionary<string, CardWidget>();
        private static readonly List<ConduitWidget> _conduits = new List<ConduitWidget>();
        private static readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();
        private static Sprite _whiteSprite;
        private static Sprite _circleSprite;
        private static string _modRootDir;
        private static string _selectedNodeId = "B1";

        private class CardWidget
        {
            public TalentNodeDef Def;
            public Image GlowImg;
            public Image ArtImg;
            public Image FrameImg;
            public Image OutlineImg;
            public Image StarImg;
            public TextMeshProUGUI KanjiText;
            public Image BadgeBorderImg;
            public TextMeshProUGUI BadgeText;
        }

        private class ConduitWidget
        {
            public string ParentId;
            public string ChildId;
            public List<Image> GlowSegments = new List<Image>();
            public List<Image> CoreSegments = new List<Image>();
        }

        public static bool IsModalOpen
        {
            get { return _modalRoot != null && _modalRoot.activeSelf; }
        }

        public static void EnsureEntryButton(CharStatV4 ui)
        {
            if (ui == null || !ui.gameObject.activeInHierarchy)
            {
                CloseModal();
                return;
            }
            if (BattleSystem.instance != null)
            {
                if (_entryBtnObj != null)
                {
                    _entryBtnObj.SetActive(false);
                }
                CloseModal();
                return;
            }

            Character selected = GetSelectedCharacter(ui);
            if (selected == null || selected.KeyData != ModItemKeys.Character_YakumoYukari)
            {
                if (_entryBtnObj != null)
                {
                    _entryBtnObj.SetActive(false);
                }
                CloseModal();
                return;
            }

            _boundUi = ui;
            _boundYukari = selected;
            CacheFontFromUI(ui);

            if (_entryBtnObj != null)
            {
                bool orphan = _entryBtnObj.transform.parent == null;
                bool wrongParent = ui.LevelUpBtn != null && _entryBtnObj.transform.parent != ui.LevelUpBtn.transform.parent;
                if (orphan || wrongParent || ui.LevelUpBtn == null)
                {
                    UnityEngine.Object.Destroy(_entryBtnObj);
                    _entryBtnObj = null;
                }
            }
            if (ui.LevelUpBtn == null)
            {
                return;
            }
            if (_entryBtnObj == null)
            {
                _entryBtnObj = CreateEntryButton(ui);
            }
            if (_entryBtnObj != null)
            {
                _entryBtnObj.SetActive(true);
                PlaceBesideLevelUp(ui);
                int rem = YukariTalentTree.GetRemainingPoints();
                if (_entryBadgeObj != null && _entryBadgeText != null)
                {
                    _entryBadgeObj.SetActive(rem > 0);
                    _entryBadgeText.text = rem.ToString();
                }
            }
        }

        public static void DestroyUI()
        {
            CloseModal();
            if (_modalRoot != null)
            {
                UnityEngine.Object.Destroy(_modalRoot);
                _modalRoot = null;
            }
            if (_entryBtnObj != null)
            {
                UnityEngine.Object.Destroy(_entryBtnObj);
                _entryBtnObj = null;
            }
            _cardWidgets.Clear();
            _conduits.Clear();
        }

        private static Character GetSelectedCharacter(CharStatV4 ui)
        {
            try
            {
                if (PlayData.TSavedata != null && PlayData.TSavedata.Party != null
                    && ui.NowCharIndex >= 0 && ui.NowCharIndex < PlayData.TSavedata.Party.Count)
                {
                    return PlayData.TSavedata.Party[ui.NowCharIndex];
                }
            }
            catch
            {
            }
            try
            {
                CharFace face = ui.GetNowCharInfo();
                if (face != null && face.AllyCharacter != null)
                {
                    return face.AllyCharacter.Info;
                }
            }
            catch
            {
            }
            return null;
        }

        private static void CacheFontFromUI(CharStatV4 ui)
        {
            if (_cachedFont != null)
            {
                return;
            }
            TextMeshProUGUI src = ui.LevelUpBtnDesc != null ? ui.LevelUpBtnDesc : ui.PassiveNameText;
            if (src != null)
            {
                _cachedFont = src.font;
                _cachedFontMat = src.fontSharedMaterial;
            }
        }

        private static GameObject CreateEntryButton(CharStatV4 ui)
        {
            Transform parent = ui.LevelUpBtn.transform.parent;
            GameObject go = new GameObject("YakumoYukari_TalentEntryBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(EntryBtnW, EntryBtnH);

            Image img = go.GetComponent<Image>();
            Sprite darkBtn = LoadUISprite("button_dark.png");
            img.sprite = darkBtn != null ? darkBtn : GetWhiteSprite();
            img.color = darkBtn != null ? new Color(0.92f, 0.80f, 0.56f, 0.98f) : new Color(0.24f, 0.14f, 0.36f, 0.96f);
            img.raycastTarget = true;

            CanvasGroup cg = go.AddComponent<CanvasGroup>();
            cg.ignoreParentGroups = true;
            cg.interactable = true;
            cg.blocksRaycasts = true;

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.12f, 0.96f, 1f);
            cb.pressedColor = new Color(0.82f, 0.78f, 0.70f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(OpenModal);

            // 左侧小紫晶图标
            Sprite mana = LoadUISprite("mana_big.png");
            if (mana != null)
            {
                GameObject iconGo = new GameObject("ManaIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                RectTransform irt = iconGo.GetComponent<RectTransform>();
                irt.sizeDelta = new Vector2(20f, 20f);
                irt.anchoredPosition = new Vector2(-28f, 0f);
                Image iImg = iconGo.GetComponent<Image>();
                iImg.sprite = mana;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            TextMeshProUGUI lbl = CreateTMP(go.transform, "Label", "境界", 17f, new Color(1f, 0.94f, 0.74f, 1f), TextAlignmentOptions.Center, true);
            lbl.rectTransform.anchorMin = Vector2.zero;
            lbl.rectTransform.anchorMax = Vector2.one;
            lbl.rectTransform.offsetMin = new Vector2(14f, 0f);
            lbl.rectTransform.offsetMax = new Vector2(-4f, 0f);

            // 剩余境界点提示角标
            _entryBadgeObj = new GameObject("Badge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            _entryBadgeObj.transform.SetParent(go.transform, false);
            RectTransform brt = _entryBadgeObj.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(1f, 1f);
            brt.anchorMax = new Vector2(1f, 1f);
            brt.pivot = new Vector2(0.5f, 0.5f);
            brt.sizeDelta = new Vector2(22f, 22f);
            brt.anchoredPosition = new Vector2(-2f, -2f);
            Image bImg = _entryBadgeObj.GetComponent<Image>();
            bImg.sprite = GetCircleSprite();
            bImg.color = new Color(0.84f, 0.22f, 0.30f, 1f);
            bImg.raycastTarget = false;

            _entryBadgeText = CreateTMP(_entryBadgeObj.transform, "Num", "2", 13f, Color.white, TextAlignmentOptions.Center, true);
            StretchFull(_entryBadgeText.rectTransform);

            return go;
        }

        private static void PlaceBesideLevelUp(CharStatV4 ui)
        {
            if (_entryBtnObj == null || ui == null || ui.LevelUpBtn == null)
            {
                return;
            }
            RectTransform levelRt = ui.LevelUpBtn.GetComponent<RectTransform>();
            RectTransform myRt = _entryBtnObj.GetComponent<RectTransform>();
            if (levelRt == null || myRt == null)
            {
                return;
            }
            myRt.anchorMin = levelRt.anchorMin;
            myRt.anchorMax = levelRt.anchorMax;
            myRt.pivot = new Vector2(0.5f, 0.5f);
            float levelHalfW = levelRt.rect.width > 1f ? levelRt.rect.width * 0.5f : 50f;
            myRt.anchoredPosition = new Vector2(
                levelRt.anchoredPosition.x - levelHalfW - GapFromLevelUp - EntryBtnW * 0.5f,
                levelRt.anchoredPosition.y);
            if (_entryBtnObj.transform.parent != null
                && _entryBtnObj.transform.GetSiblingIndex() != _entryBtnObj.transform.parent.childCount - 1)
            {
                _entryBtnObj.transform.SetAsLastSibling();
            }
        }

        public static void OpenModal()
        {
            if (BattleSystem.instance != null || _boundUi == null)
            {
                return;
            }
            try
            {
                if (_modalRoot == null)
                {
                    BuildModal();
                }
                if (_modalRoot != null)
                {
                    if (!Layouts.ContainsKey(_selectedNodeId))
                    {
                        _selectedNodeId = "B1";
                    }
                    _modalRoot.SetActive(true);
                    RefreshModal();
                    Debug.Log("[YakumoYukari] 梦境与现实之间潜能树界面已打开");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[YakumoYukari] 打开梦境与现实之间界面失败: " + e);
            }
        }

        public static void RefreshIfOpen()
        {
            if (IsModalOpen)
            {
                RefreshModal();
            }
        }

        public static void CloseModal()
        {
            if (_modalRoot != null && _modalRoot.activeSelf)
            {
                _modalRoot.SetActive(false);
            }
        }

        private static void BuildModal()
        {
            _cardWidgets.Clear();
            _conduits.Clear();

            // 独立顶层 Overlay Canvas（不挂在 UIManager 根物体下，避免脱离 Canvas 导致完全不渲染）
            _modalRoot = new GameObject("YakumoYukari_ChronicleTreeModal");
            Canvas canvas = _modalRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 12000;
            canvas.overrideSorting = true;

            CanvasScaler scaler = _modalRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(DesignW, DesignH);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            _modalRoot.AddComponent<GraphicRaycaster>();
            UnityEngine.Object.DontDestroyOnLoad(_modalRoot);

            // 全屏暗黑底幕（遮挡底层 CharStatV4 点击，并填充宽屏两侧留白）
            GameObject dimGo = new GameObject("DimBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            dimGo.transform.SetParent(_modalRoot.transform, false);
            StretchFull(dimGo.GetComponent<RectTransform>());
            Image dim = dimGo.GetComponent<Image>();
            dim.sprite = GetWhiteSprite();
            dim.color = new Color(0.02f, 0.02f, 0.05f, 0.96f);
            dim.raycastTarget = true;

            // 1280x900 居中主画布（Expand 模式下随任意屏幕比例等比缩放，1:1 复刻设计稿）
            GameObject stageGo = new GameObject("ChronicleStage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            stageGo.transform.SetParent(dimGo.transform, false);
            _stageRoot = stageGo.GetComponent<RectTransform>();
            _stageRoot.anchorMin = new Vector2(0.5f, 0.5f);
            _stageRoot.anchorMax = new Vector2(0.5f, 0.5f);
            _stageRoot.pivot = new Vector2(0.5f, 0.5f);
            _stageRoot.sizeDelta = new Vector2(DesignW, DesignH);
            _stageRoot.anchoredPosition = Vector2.zero;

            Image bgImg = stageGo.GetComponent<Image>();
            Sprite bgSprite = LoadUISprite("bg_chronicle.png");
            bgImg.sprite = bgSprite != null ? bgSprite : GetWhiteSprite();
            bgImg.color = bgSprite != null ? Color.white : new Color(0.05f, 0.04f, 0.10f, 1f);

            // 1. 发光正交能量连线层（外发光底与亮芯分层，确保亮金连线永远压在暗灰分支之上）
            GameObject linksLayer = CreateLayer(_stageRoot, "ConduitsLayer");
            GameObject linksGlowLayer = CreateLayer(linksLayer.transform, "ConduitsGlowLayer");
            GameObject linksCoreLayer = CreateLayer(linksLayer.transform, "ConduitsCoreLayer");
            BuildAllConduits(linksGlowLayer.transform, linksCoreLayer.transform);

            // 2. 24 张竖长符札卡节点层
            GameObject cardsLayer = CreateLayer(_stageRoot, "CardsLayer");
            foreach (KeyValuePair<string, NodeLayout> kv in Layouts)
            {
                TalentNodeDef def;
                if (YukariTalentTree.NodeMap.TryGetValue(kv.Key, out def))
                {
                    BuildVerticalCard(cardsLayer.transform, def, kv.Value);
                }
            }

            // 3. 三条支线悬浮大标题（直接浮于 贰 与 叁 排之间的星空中）
            GameObject titlesLayer = CreateLayer(_stageRoot, "BranchTitlesLayer");
            CreateBranchTitle(titlesLayer.transform, 215f, 314f, "隙间时律", "倒计时专精");
            CreateBranchTitle(titlesLayer.transform, 610f, 358f, "境界裂变", "强化自身专精");
            CreateBranchTitle(titlesLayer.transform, 1025f, 408f, "博丽大结界", "辅助增益专精");

            // 4. 左上提示与返回按钮 + 右上《东方年代记》风星盘金属圆盘 HUD
            GameObject hudLayer = CreateLayer(_stageRoot, "TopHUDLayer");
            BuildTopHud(hudLayer.transform);

            // 5. 底部原版《超时空方舟》New_Window 详情条
            GameObject detailLayer = CreateLayer(_stageRoot, "BottomDetailLayer");
            BuildBottomDetailBar(detailLayer.transform);
        }

        private static void BuildAllConduits(Transform glowParent, Transform coreParent)
        {
            // 天顶光球 (610, 82) 到 B1 (610, 100) 的细神光引线
            AddConduitSegment(glowParent, coreParent, null, "B1", new Vector2(610f, 78f), new Vector2(610f, 102f));

            foreach (KeyValuePair<string, NodeLayout> kv in Layouts)
            {
                string id = kv.Key;
                TalentNodeDef def;
                if (!YukariTalentTree.NodeMap.TryGetValue(id, out def) || def.Prereqs == null)
                {
                    continue;
                }
                NodeLayout childPos = kv.Value;
                foreach (string pid in def.Prereqs)
                {
                    NodeLayout parentPos;
                    if (!Layouts.TryGetValue(pid, out parentPos))
                    {
                        continue;
                    }
                    ConduitWidget cw = new ConduitWidget { ParentId = pid, ChildId = id };
                    if (parentPos.TierKanji == "壹")
                    {
                        // 严格正交 T 形分叉（0°水平 + 90°竖直，锐利无锯齿）
                        float midY = (parentPos.Y + childPos.Y) * 0.5f;
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(parentPos.X, parentPos.Y + CardH * 0.5f), new Vector2(parentPos.X, midY));
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(parentPos.X, midY), new Vector2(childPos.X, midY));
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(childPos.X, midY), new Vector2(childPos.X, childPos.Y - CardH * 0.5f));
                    }
                    else if (childPos.TierKanji == "伍")
                    {
                        // 严格正交 2→1 汇合
                        float midY = (parentPos.Y + childPos.Y) * 0.5f;
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(parentPos.X, parentPos.Y + CardH * 0.5f), new Vector2(parentPos.X, midY));
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(parentPos.X, midY), new Vector2(childPos.X, midY));
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(childPos.X, midY), new Vector2(childPos.X, childPos.Y - CardH * 0.5f));
                    }
                    else
                    {
                        AppendOrthoLine(glowParent, coreParent, cw, new Vector2(parentPos.X, parentPos.Y + CardH * 0.5f), new Vector2(childPos.X, childPos.Y - CardH * 0.5f));
                    }
                    _conduits.Add(cw);
                }
            }
        }

        private static void AddConduitSegment(Transform glowParent, Transform coreParent, string pid, string cid, Vector2 p1, Vector2 p2)
        {
            ConduitWidget cw = new ConduitWidget { ParentId = pid, ChildId = cid };
            AppendOrthoLine(glowParent, coreParent, cw, p1, p2);
            _conduits.Add(cw);
        }

        private static void AppendOrthoLine(Transform glowParent, Transform coreParent, ConduitWidget cw, Vector2 p1, Vector2 p2)
        {
            Vector2 u1 = ToUnityPos(p1.x, p1.y);
            Vector2 u2 = ToUnityPos(p2.x, p2.y);
            cw.GlowSegments.Add(CreateSegmentImage(glowParent, u1, u2, 7f));
            cw.CoreSegments.Add(CreateSegmentImage(coreParent, u1, u2, 2.6f));
        }

        private static Image CreateSegmentImage(Transform parent, Vector2 u1, Vector2 u2, float thickness)
        {
            GameObject go = new GameObject("Seg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            Vector2 diff = u2 - u1;
            float len = diff.magnitude + thickness * 0.5f;
            rt.anchoredPosition = (u1 + u2) * 0.5f;
            rt.sizeDelta = new Vector2(len, thickness);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
            Image img = go.GetComponent<Image>();
            img.sprite = GetWhiteSprite();
            img.raycastTarget = false;
            return img;
        }

        private static void BuildVerticalCard(Transform parent, TalentNodeDef def, NodeLayout layout)
        {
            GameObject root = new GameObject("Card_" + def.Id, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = ToUnityPos(layout.X, layout.Y);
            rt.sizeDelta = new Vector2(CardW, CardH);

            // 选中 / 激活外发光底
            GameObject glowGo = new GameObject("Glow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            glowGo.transform.SetParent(root.transform, false);
            RectTransform grt = glowGo.GetComponent<RectTransform>();
            grt.sizeDelta = new Vector2(CardW + 14f, CardH + 14f);
            Image glowImg = glowGo.GetComponent<Image>();
            glowImg.sprite = GetWhiteSprite();
            glowImg.color = Color.clear;
            glowImg.raycastTarget = false;

            // 卡片暗底按钮容器
            GameObject btnGo = new GameObject("CardBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(root.transform, false);
            StretchFull(btnGo.GetComponent<RectTransform>());
            Image cardBg = btnGo.GetComponent<Image>();
            cardBg.sprite = GetWhiteSprite();
            cardBg.color = new Color(0.05f, 0.04f, 0.07f, 1f);

            Button btn = btnGo.GetComponent<Button>();
            btn.targetGraphic = cardBg;
            string capturedId = def.Id;
            btn.onClick.AddListener(() => OnClickCard(capturedId));

            // 内部原版手绘图标
            GameObject artGo = new GameObject("Art", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            artGo.transform.SetParent(btnGo.transform, false);
            RectTransform artRt = artGo.GetComponent<RectTransform>();
            artRt.anchorMin = Vector2.zero;
            artRt.anchorMax = Vector2.one;
            artRt.offsetMin = new Vector2(5f, 5f);
            artRt.offsetMax = new Vector2(-5f, -5f);
            Image artImg = artGo.GetComponent<Image>();
            artImg.raycastTarget = false;

            // 底部暗渐变条（衬托汉字阶位印章）
            GameObject shadeGo = new GameObject("BottomShade", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            shadeGo.transform.SetParent(btnGo.transform, false);
            RectTransform srt = shadeGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 0f);
            srt.offsetMin = new Vector2(5f, 5f);
            srt.offsetMax = new Vector2(-5f, 29f);
            Image shadeImg = shadeGo.GetComponent<Image>();
            shadeImg.sprite = GetWhiteSprite();
            shadeImg.color = new Color(0.03f, 0.02f, 0.05f, 0.62f);
            shadeImg.raycastTarget = false;

            // 原版方舟竖框（3_Lockline / 3_Selected）
            GameObject frGo = new GameObject("Frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frGo.transform.SetParent(btnGo.transform, false);
            StretchFull(frGo.GetComponent<RectTransform>());
            Image frameImg = frGo.GetComponent<Image>();
            frameImg.raycastTarget = false;

            // 原版 outline 玻璃边缘微光
            GameObject olGo = new GameObject("Outline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            olGo.transform.SetParent(btnGo.transform, false);
            StretchFull(olGo.GetComponent<RectTransform>());
            Image olImg = olGo.GetComponent<Image>();
            olImg.sprite = LoadUISprite("frame_outline.png");
            olImg.raycastTarget = false;

            // 底部中央和风阶位印章（壹/贰/叁/肆/伍）
            TextMeshProUGUI kanjiTxt = CreateTMP(btnGo.transform, "Kanji", layout.TierKanji, 18f, new Color(0.92f, 0.80f, 0.50f, 0.92f), TextAlignmentOptions.Center, true);
            kanjiTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            kanjiTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
            kanjiTxt.rectTransform.offsetMin = new Vector2(0f, 6f);
            kanjiTxt.rectTransform.offsetMax = new Vector2(0f, 30f);

            // 单卡专属强化左上角原版金星
            Image starImg = null;
            if (def.Type == TalentNodeType.SkillUpgrade)
            {
                GameObject stGo = new GameObject("Star", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                stGo.transform.SetParent(btnGo.transform, false);
                RectTransform stRt = stGo.GetComponent<RectTransform>();
                stRt.anchorMin = new Vector2(0f, 1f);
                stRt.anchorMax = new Vector2(0f, 1f);
                stRt.pivot = new Vector2(0f, 1f);
                stRt.anchoredPosition = new Vector2(4f, -4f);
                stRt.sizeDelta = new Vector2(17f, 17f);
                starImg = stGo.GetComponent<Image>();
                starImg.sprite = LoadUISprite("star.png");
                starImg.preserveAspect = true;
                starImg.raycastTarget = false;
            }

            // 右下角点数角标（原版 Black_Box_.png 黑底白字）
            GameObject bGo = new GameObject("CostBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bGo.transform.SetParent(root.transform, false);
            RectTransform bRt = bGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 0f);
            bRt.anchorMax = new Vector2(1f, 0f);
            bRt.pivot = new Vector2(0.5f, 0.5f);
            bRt.anchoredPosition = new Vector2(13f, 11f);
            bRt.sizeDelta = new Vector2(38f, 21f);
            Image bImg = bGo.GetComponent<Image>();
            Sprite blackBox = LoadUISprite("black_box.png");
            bImg.sprite = blackBox != null ? blackBox : GetWhiteSprite();
            bImg.color = blackBox != null ? Color.white : new Color(0.05f, 0.05f, 0.08f, 0.92f);
            bImg.raycastTarget = false;

            Outline bOut = bGo.AddComponent<Outline>();
            bOut.effectColor = new Color(0.75f, 0.78f, 0.85f, 0.85f);
            bOut.effectDistance = new Vector2(1f, -1f);

            TextMeshProUGUI bTxt = CreateTMP(bGo.transform, "Num", "0/" + def.Cost, 12.5f, Color.white, TextAlignmentOptions.Center, true);
            StretchFull(bTxt.rectTransform);

            _cardWidgets[def.Id] = new CardWidget
            {
                Def = def,
                GlowImg = glowImg,
                ArtImg = artImg,
                FrameImg = frameImg,
                OutlineImg = olImg,
                StarImg = starImg,
                KanjiText = kanjiTxt,
                BadgeBorderImg = bImg,
                BadgeText = bTxt
            };
        }

        private static void CreateBranchTitle(Transform parent, float x, float y, string mainTitle, string subTitle)
        {
            CreateShadowedLabel(parent, "Title_" + mainTitle, "<b>" + mainTitle + "</b>", 29f, new Color(0.98f, 0.99f, 1f, 1f), TextAlignmentOptions.Center, x, y - 6f, 260f, 38f, 2f);
            CreateShadowedLabel(parent, "Sub_" + mainTitle, subTitle, 13.5f, new Color(0.86f, 0.89f, 0.94f, 0.95f), TextAlignmentOptions.Center, x, y + 20f, 220f, 22f, 1.4f);
        }

        private static void BuildTopHud(Transform parent)
        {
            // 左上经典操作提示 + 返回按钮
            CreateShadowedLabel(parent, "Hint", "梦境与现实之间 · 点击符札查看 · 再次点击或点下方按钮激活 · ESC 返回", 14f, new Color(0.92f, 0.91f, 0.96f, 0.92f), TextAlignmentOptions.MidlineLeft, 266f, 22f, 510f, 26f, 1.4f);

            GameObject backGo = new GameObject("BackBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            backGo.transform.SetParent(parent, false);
            SetCenterPos(backGo.GetComponent<RectTransform>(), 62f, 54f, 92f, 30f);
            Image backImg = backGo.GetComponent<Image>();
            Sprite darkBtn = LoadUISprite("button_dark.png");
            backImg.sprite = darkBtn != null ? darkBtn : GetWhiteSprite();
            backImg.color = new Color(0.75f, 0.78f, 0.88f, 0.90f);
            Button backBtn = backGo.GetComponent<Button>();
            backBtn.targetGraphic = backImg;
            backBtn.onClick.AddListener(CloseModal);
            TextMeshProUGUI backTxt = CreateTMP(backGo.transform, "Txt", "返回", 14f, Color.white, TextAlignmentOptions.Center, true);
            StretchFull(backTxt.rectTransform);

            // 称号 & 角色名
            CreateShadowedLabel(parent, "CharSub", "<b>妖怪大贤者</b>", 20f, new Color(0.95f, 0.93f, 0.98f, 1f), TextAlignmentOptions.MidlineLeft, 818f, 26f, 170f, 28f, 1.8f);
            CreateShadowedLabel(parent, "CharName", "<b>八云 紫</b>", 35f, new Color(1f, 0.99f, 0.96f, 1f), TextAlignmentOptions.MidlineLeft, 845f, 64f, 180f, 44f, 2.2f);

            // 1. Lv 金属圆盘
            Sprite smallMed = LoadUISprite("medallion_small.png");
            Sprite largeMed = LoadUISprite("medallion_large.png");

            GameObject lvGo = CreateSpriteObject(parent, "Med_Lv", smallMed, 968f, 68f, 102f, 102f);
            TextMeshProUGUI lvLbl = CreateTMP(lvGo.transform, "Lbl", "<b>Lv</b>", 13.5f, new Color(0.20f, 0.15f, 0.10f, 1f), TextAlignmentOptions.Center, false);
            SetLocalPos(lvLbl.rectTransform, 0f, 15f, 60f, 20f);
            _lvNumText = CreateTMP(lvGo.transform, "Num", "<b>1</b>", 26f, new Color(0.11f, 0.08f, 0.06f, 1f), TextAlignmentOptions.Center, false);
            SetLocalPos(_lvNumText.rectTransform, 0f, -8f, 68f, 34f);

            // 2. 剩余境界点大金属圆盘
            GameObject remGo = CreateSpriteObject(parent, "Med_Rem", largeMed, 1174f, 62f, 148f, 148f);
            Sprite manaSp = LoadUISprite("mana_big.png");
            if (manaSp != null)
            {
                GameObject mGo = new GameObject("ManaIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                mGo.transform.SetParent(remGo.transform, false);
                SetLocalPos(mGo.GetComponent<RectTransform>(), -24f, 7f, 22f, 22f);
                Image mImg = mGo.GetComponent<Image>();
                mImg.sprite = manaSp;
                mImg.preserveAspect = true;
                mImg.raycastTarget = false;
            }
            _remPtsText = CreateTMP(remGo.transform, "Num", "<b>2</b>", 34f, new Color(0.11f, 0.08f, 0.06f, 1f), TextAlignmentOptions.Center, false);
            SetLocalPos(_remPtsText.rectTransform, 10f, 8f, 76f, 40f);
            TextMeshProUGUI remLbl = CreateTMP(remGo.transform, "Lbl", "<b>境界点</b>", 14f, new Color(0.22f, 0.16f, 0.10f, 1f), TextAlignmentOptions.Center, false);
            SetLocalPos(remLbl.rectTransform, 0f, -24f, 80f, 22f);

            // 3. 已用境界点中金属圆盘
            GameObject spentGo = CreateSpriteObject(parent, "Med_Spent", smallMed, 1174f, 154f, 102f, 102f);
            _spentPtsText = CreateTMP(spentGo.transform, "Num", "<b>0</b>", 26f, new Color(0.11f, 0.08f, 0.06f, 1f), TextAlignmentOptions.Center, false);
            SetLocalPos(_spentPtsText.rectTransform, 0f, 0f, 70f, 34f);
            CreateShadowedLabel(parent, "SpentLbl", "<b>已用境界点</b>", 14f, new Color(0.95f, 0.92f, 0.88f, 1f), TextAlignmentOptions.Center, 1174f, 204f, 110f, 22f, 1.4f);

            // 4. 营地免费重置按钮（位于 Lv 正下方，远离 C1）
            GameObject rstGo = new GameObject("ResetBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            rstGo.transform.SetParent(parent, false);
            SetCenterPos(rstGo.GetComponent<RectTransform>(), 968f, 136f, 134f, 34f);
            _resetBtnImg = rstGo.GetComponent<Image>();
            _resetBtnImg.sprite = darkBtn != null ? darkBtn : GetWhiteSprite();
            _resetBtn = rstGo.GetComponent<Button>();
            _resetBtn.targetGraphic = _resetBtnImg;
            _resetBtn.onClick.AddListener(OnClickReset);

            Sprite bonSp = LoadUISprite("bonfire.png");
            if (bonSp != null)
            {
                GameObject bfGo = new GameObject("Fire", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bfGo.transform.SetParent(rstGo.transform, false);
                SetLocalPos(bfGo.GetComponent<RectTransform>(), -44f, 0f, 21f, 21f);
                Image bfImg = bfGo.GetComponent<Image>();
                bfImg.sprite = bonSp;
                bfImg.preserveAspect = true;
                bfImg.raycastTarget = false;
            }
            _resetBtnText = CreateTMP(rstGo.transform, "Txt", "营地重置", 13.5f, new Color(1f, 0.93f, 0.74f, 1f), TextAlignmentOptions.Center, true);
            _resetBtnText.rectTransform.anchorMin = Vector2.zero;
            _resetBtnText.rectTransform.anchorMax = Vector2.one;
            _resetBtnText.rectTransform.offsetMin = new Vector2(18f, 0f);
            _resetBtnText.rectTransform.offsetMax = new Vector2(-4f, 0f);
        }

        private static void BuildBottomDetailBar(Transform parent)
        {
            float barY = DesignH - 62f;
            GameObject bar = CreateSpriteObject(parent, "DetailWindow", LoadUISprite("detail_window.png"), DesignW * 0.5f, barY, 1216f, 108f);

            // 左侧选中符卡缩略图
            GameObject thumbWrap = new GameObject("ThumbWrap", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            thumbWrap.transform.SetParent(bar.transform, false);
            SetLocalPos(thumbWrap.GetComponent<RectTransform>(), -554f, 0f, 72f, 84f);
            thumbWrap.GetComponent<Image>().color = new Color(0.06f, 0.05f, 0.09f, 1f);

            GameObject tArt = new GameObject("Art", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            tArt.transform.SetParent(thumbWrap.transform, false);
            RectTransform tArtRt = tArt.GetComponent<RectTransform>();
            tArtRt.anchorMin = Vector2.zero;
            tArtRt.anchorMax = Vector2.one;
            tArtRt.offsetMin = new Vector2(4f, 4f);
            tArtRt.offsetMax = new Vector2(-4f, -4f);
            _detailThumbImg = tArt.GetComponent<Image>();
            _detailThumbImg.raycastTarget = false;

            GameObject tFr = new GameObject("Frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            tFr.transform.SetParent(thumbWrap.transform, false);
            StretchFull(tFr.GetComponent<RectTransform>());
            _detailThumbFrame = tFr.GetComponent<Image>();
            _detailThumbFrame.sprite = LoadUISprite("frame_lock.png");
            _detailThumbFrame.color = new Color(0.56f, 0.98f, 1f, 1f);
            _detailThumbFrame.raycastTarget = false;

            // 拉宽原版标题条 Long_box_2（横跨缩略图右侧至激活按钮左侧）
            GameObject titleBarGo = new GameObject("TitleBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            titleBarGo.transform.SetParent(bar.transform, false);
            SetLocalPos(titleBarGo.GetComponent<RectTransform>(), -56f, 26f, 896f, 32f);
            Image titleBarImg = titleBarGo.GetComponent<Image>();
            Sprite titleBarSp = LoadUISprite("title_bar.png");
            titleBarImg.sprite = titleBarSp != null ? titleBarSp : GetWhiteSprite();
            titleBarImg.color = titleBarSp != null ? Color.white : new Color(0.10f, 0.10f, 0.16f, 0.88f);
            titleBarImg.raycastTarget = false;

            _detailTitleText = CreateTMP(bar.transform, "DetTitle", "", 18f, new Color(1f, 0.92f, 0.65f, 1f), TextAlignmentOptions.MidlineLeft, true);
            SetLocalPos(_detailTitleText.rectTransform, -50f, 26f, 876f, 30f);

            _detailSubText = CreateTMP(bar.transform, "DetSub", "", 13.5f, new Color(0.68f, 0.89f, 1f, 1f), TextAlignmentOptions.MidlineLeft, true);
            SetLocalPos(_detailSubText.rectTransform, -50f, -2f, 876f, 24f);

            _detailDescText = CreateTMP(bar.transform, "DetDesc", "", 13.5f, new Color(0.94f, 0.95f, 0.98f, 1f), TextAlignmentOptions.MidlineLeft, true);
            _detailDescText.enableWordWrapping = true;
            _detailDescText.enableAutoSizing = true;
            _detailDescText.fontSizeMin = 11f;
            _detailDescText.fontSizeMax = 13.5f;
            SetLocalPos(_detailDescText.rectTransform, -50f, -29f, 876f, 38f);

            // 右侧原版激活按钮
            GameObject actGo = new GameObject("ActivateBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            actGo.transform.SetParent(bar.transform, false);
            SetLocalPos(actGo.GetComponent<RectTransform>(), 498f, 8f, 172f, 44f);
            _activateBtnImg = actGo.GetComponent<Image>();
            Sprite darkBtn = LoadUISprite("button_dark.png");
            _activateBtnImg.sprite = darkBtn != null ? darkBtn : GetWhiteSprite();
            _activateBtn = actGo.GetComponent<Button>();
            _activateBtn.targetGraphic = _activateBtnImg;
            _activateBtn.onClick.AddListener(OnClickActivate);

            _activateBtnText = CreateTMP(actGo.transform, "ActTxt", "激活潜能", 16f, Color.white, TextAlignmentOptions.Center, true);
            StretchFull(_activateBtnText.rectTransform);

            _detailStatsText = CreateTMP(bar.transform, "Stats", "投入  A:0 · B:0 · C:0", 13f, new Color(0.86f, 0.85f, 0.92f, 0.95f), TextAlignmentOptions.Center, true);
            SetLocalPos(_detailStatsText.rectTransform, 498f, -28f, 190f, 22f);
        }

        private static void OnClickCard(string nodeId)
        {
            if (_selectedNodeId == nodeId && YukariTalentTree.CanUnlock(nodeId))
            {
                if (YukariTalentTree.UnlockNode(nodeId))
                {
                    RefreshModal();
                    RefreshCharStatIfPossible();
                    return;
                }
            }
            _selectedNodeId = nodeId;
            RefreshModal();
        }

        private static void OnClickActivate()
        {
            if (YukariTalentTree.UnlockNode(_selectedNodeId))
            {
                RefreshModal();
                RefreshCharStatIfPossible();
            }
        }

        private static void OnClickReset()
        {
            if (YukariTalentTree.ResetAtCampfire())
            {
                RefreshModal();
                RefreshCharStatIfPossible();
            }
        }

        private static void RefreshCharStatIfPossible()
        {
            if (_boundUi != null)
            {
                try { _boundUi.SkillUPdate(); } catch { }
            }
        }

        private static void RefreshModal()
        {
            if (_modalRoot == null)
            {
                return;
            }

            int rem = YukariTalentTree.GetRemainingPoints();
            int spent = YukariTalentTree.GetSpentPoints();
            int lv = _boundYukari != null ? Math.Max(1, _boundYukari.LV) : 1;
            CV_YakumoYukari save = YukariTalentTree.GetSave(true);
            int unlockedCount = save != null ? save.UnlockedNodes.Count : 1;

            _lvNumText.text = "<b>" + lv + "</b>";
            _remPtsText.text = "<b>" + rem + "</b>";
            _spentPtsText.text = "<b>" + spent + "</b>";
            _detailStatsText.text = string.Format(
                "投入  A:{0}  ·  B:{1}  ·  C:{2}",
                YukariTalentTree.GetBranchSpent(TalentBranch.A),
                YukariTalentTree.GetBranchSpent(TalentBranch.B),
                YukariTalentTree.GetBranchSpent(TalentBranch.C));

            // 营地重置按钮状态
            bool atCamp = YukariTalentTree.IsAtCampfire();
            bool canReset = atCamp && unlockedCount > 1;
            _resetBtn.interactable = canReset;
            _resetBtnText.text = atCamp ? "营地重置" : "仅篝火重置";
            _resetBtnImg.color = canReset
                ? new Color(0.95f, 0.74f, 0.46f, 0.98f)
                : new Color(0.42f, 0.42f, 0.48f, 0.72f);
            _resetBtnText.color = canReset
                ? new Color(1f, 0.94f, 0.76f, 1f)
                : new Color(0.68f, 0.68f, 0.74f, 0.9f);

            // 更新连线颜色（已激活暖白金发光且置顶，未激活冷银灰）
            foreach (ConduitWidget cw in _conduits)
            {
                bool pLit = string.IsNullOrEmpty(cw.ParentId) || YukariTalentTree.Has(cw.ParentId);
                bool cLit = YukariTalentTree.Has(cw.ChildId);
                bool lit = pLit && cLit;
                Color glowCol = lit ? new Color(0.97f, 0.90f, 0.66f, 0.48f) : new Color(0.65f, 0.72f, 0.82f, 0.22f);
                Color coreCol = lit ? new Color(1f, 0.98f, 0.90f, 0.95f) : new Color(0.70f, 0.74f, 0.80f, 0.65f);
                foreach (Image g in cw.GlowSegments)
                {
                    g.color = glowCol;
                    if (lit) { g.transform.SetAsLastSibling(); }
                }
                foreach (Image c in cw.CoreSegments)
                {
                    c.color = coreCol;
                    if (lit) { c.transform.SetAsLastSibling(); }
                }
            }

            // 更新 24 张符札卡视觉状态（已激活彩图金边 / 可解锁黑白绿边 / 未解锁暗灰 / 当前选中亮青强光）
            Sprite lockSp = LoadUISprite("frame_lock.png");
            Sprite selSp = LoadUISprite("frame_sel.png");

            foreach (KeyValuePair<string, CardWidget> kv in _cardWidgets)
            {
                CardWidget w = kv.Value;
                bool lit = YukariTalentTree.Has(w.Def.Id);
                bool prereqMet = YukariTalentTree.IsPrereqMet(w.Def);
                bool avail = !lit && prereqMet;
                bool selected = w.Def.Id == _selectedNodeId;

                Sprite iconSp = LoadNodeIcon(w.Def.Id, lit);
                w.ArtImg.sprite = iconSp != null ? iconSp : GetWhiteSprite();
                w.ArtImg.color = lit
                    ? Color.white
                    : (avail ? new Color(0.92f, 0.92f, 0.94f, 1f) : new Color(0.50f, 0.50f, 0.54f, 1f));

                if (selected)
                {
                    w.GlowImg.color = new Color(0.38f, 0.96f, 1f, 0.65f);
                    w.FrameImg.sprite = lockSp != null ? lockSp : GetWhiteSprite();
                    w.FrameImg.color = new Color(0.56f, 0.98f, 1f, 1f);
                }
                else if (lit)
                {
                    w.GlowImg.color = new Color(0.96f, 0.78f, 0.32f, 0.38f);
                    w.FrameImg.sprite = lockSp != null ? lockSp : GetWhiteSprite();
                    w.FrameImg.color = new Color(0.95f, 0.80f, 0.34f, 1f);
                }
                else if (avail)
                {
                    w.GlowImg.color = Color.clear;
                    w.FrameImg.sprite = lockSp != null ? lockSp : GetWhiteSprite();
                    w.FrameImg.color = new Color(0.46f, 0.86f, 0.50f, 0.98f);
                }
                else
                {
                    w.GlowImg.color = Color.clear;
                    w.FrameImg.sprite = selSp != null ? selSp : GetWhiteSprite();
                    w.FrameImg.color = new Color(0.48f, 0.50f, 0.56f, 0.85f);
                }

                if (w.OutlineImg != null)
                {
                    w.OutlineImg.color = lit ? new Color(1f, 0.99f, 0.94f, 0.42f) : new Color(1f, 0.99f, 0.94f, 0.18f);
                }
                if (w.StarImg != null)
                {
                    w.StarImg.color = lit ? new Color(1f, 0.88f, 0.42f, 0.98f) : new Color(0.78f, 0.72f, 0.58f, 0.72f);
                }
                w.KanjiText.color = lit ? new Color(0.94f, 0.82f, 0.52f, 0.92f) : new Color(0.72f, 0.74f, 0.80f, 0.76f);

                int curVal = lit ? w.Def.Cost : 0;
                w.BadgeText.text = curVal + "/" + w.Def.Cost;
                w.BadgeText.color = (lit || avail) ? Color.white : new Color(0.72f, 0.74f, 0.78f, 0.9f);
                Outline bOut = w.BadgeBorderImg.GetComponent<Outline>();
                if (bOut != null)
                {
                    bOut.effectColor = selected
                        ? new Color(0.58f, 0.98f, 1f, 1f)
                        : (lit ? new Color(0.94f, 0.82f, 0.48f, 0.92f) : (avail ? new Color(0.52f, 0.84f, 0.56f, 0.88f) : new Color(0.56f, 0.58f, 0.64f, 0.75f)));
                }
            }

            // 更新底部原版详情条
            TalentNodeDef cur;
            if (!YukariTalentTree.NodeMap.TryGetValue(_selectedNodeId, out cur))
            {
                cur = YukariTalentTree.NodeMap["B1"];
                _selectedNodeId = cur.Id;
            }
            bool curLit = YukariTalentTree.Has(cur.Id);
            bool curPrereq = YukariTalentTree.IsPrereqMet(cur);
            bool curAfford = rem >= cur.Cost;

            Sprite thumbSp = LoadNodeIcon(cur.Id, true);
            _detailThumbImg.sprite = thumbSp != null ? thumbSp : GetWhiteSprite();
            _detailThumbImg.color = curLit ? Color.white : new Color(0.86f, 0.86f, 0.90f, 1f);

            string typeLabel = cur.Type == TalentNodeType.SkillUpgrade
                ? "★ 单卡专属强化"
                : (cur.Type == TalentNodeType.Ultimate ? "◆ 支线终极质变" : "基础节点");
            _detailTitleText.text = string.Format("<b>{0}</b>   [{1} · 消耗 {2} 境界点]", cur.Title, typeLabel, cur.Cost);

            string prereqStr = "无";
            if (cur.Prereqs != null && cur.Prereqs.Length > 0)
            {
                string joiner = cur.AnyPrereq ? " 或 " : " 且 ";
                prereqStr = string.Join(joiner, cur.Prereqs.Select(pid =>
                {
                    TalentNodeDef pd = YukariTalentTree.NodeMap[pid];
                    bool ok = YukariTalentTree.Has(pid);
                    return string.Format("{0}({1})", pd.ShortName, ok ? "已达成" : "未激活");
                }).ToArray());
            }
            string cardPart = !string.IsNullOrEmpty(cur.Cards) ? ("强化符卡：" + cur.Cards + "   |   ") : "";
            _detailSubText.text = cardPart + "前置：" + prereqStr;
            _detailDescText.text = string.Join(" ", cur.DescLines);

            if (curLit)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = string.Format("已激活 ({0}/{0})", cur.Cost);
                _activateBtnImg.color = new Color(0.50f, 0.86f, 0.64f, 0.96f);
                _activateBtnText.color = new Color(0.92f, 1f, 0.95f, 1f);
            }
            else if (!curPrereq)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = "前置未达成";
                _activateBtnImg.color = new Color(0.38f, 0.40f, 0.46f, 0.86f);
                _activateBtnText.color = new Color(0.75f, 0.77f, 0.82f, 0.9f);
            }
            else if (!curAfford)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = string.Format("境界点不足 ({0})", cur.Cost);
                _activateBtnImg.color = new Color(0.62f, 0.30f, 0.36f, 0.88f);
                _activateBtnText.color = new Color(1f, 0.84f, 0.86f, 1f);
            }
            else
            {
                _activateBtn.interactable = true;
                _activateBtnText.text = string.Format("激活潜能 (-{0}点)", cur.Cost);
                _activateBtnImg.color = new Color(0.95f, 0.78f, 0.42f, 1f);
                _activateBtnText.color = new Color(1f, 0.98f, 0.88f, 1f);
            }
        }

        // ==================== 资源加载与 UI 构建辅助 ====================

        private static string GetModRootDir()
        {
            if (!string.IsNullOrEmpty(_modRootDir) && Directory.Exists(_modRootDir))
            {
                return _modRootDir;
            }
            try
            {
                ModInfo info = ModManager.getModInfo("YakumoYukari");
                if (info != null && !string.IsNullOrEmpty(info.DirectoryName) && Directory.Exists(info.DirectoryName))
                {
                    _modRootDir = info.DirectoryName;
                    return _modRootDir;
                }
            }
            catch
            {
            }
            try
            {
                string asmLoc = typeof(TalentTreeUI).Assembly.Location;
                if (!string.IsNullOrEmpty(asmLoc))
                {
                    DirectoryInfo asmDir = Directory.GetParent(asmLoc);
                    if (asmDir != null && asmDir.Parent != null && asmDir.Parent.Exists)
                    {
                        _modRootDir = asmDir.Parent.FullName;
                        return _modRootDir;
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private static Sprite LoadUISprite(string fileName)
        {
            string rel = Path.Combine("Assets", "TalentTree", "UI", fileName);
            return LoadModSprite(rel);
        }

        private static Sprite LoadNodeIcon(string nodeId, bool color)
        {
            string fileName = nodeId + (color ? "_color.png" : "_gray.png");
            string rel = Path.Combine("Assets", "TalentTree", "Icons", fileName);
            return LoadModSprite(rel);
        }

        private static Sprite LoadModSprite(string relativePath)
        {
            Sprite cached;
            if (_spriteCache.TryGetValue(relativePath, out cached) && cached != null)
            {
                return cached;
            }
            string root = GetModRootDir();
            if (string.IsNullOrEmpty(root))
            {
                return null;
            }
            string full = Path.Combine(root, relativePath);
            if (!File.Exists(full))
            {
                return null;
            }
            try
            {
                byte[] bytes = File.ReadAllBytes(full);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(bytes))
                {
                    UnityEngine.Object.Destroy(tex);
                    return null;
                }
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                _spriteCache[relativePath] = sp;
                return sp;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[YakumoYukari] 加载潜能树贴图失败: " + full + " -> " + e.Message);
                return null;
            }
        }

        private static Vector2 ToUnityPos(float designX, float designY)
        {
            return new Vector2(designX - DesignW * 0.5f, DesignH * 0.5f - designY);
        }

        private static GameObject CreateLayer(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            return go;
        }

        private static GameObject CreateSpriteObject(Transform parent, string name, Sprite sp, float designX, float designY, float w, float h)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            SetCenterPos(go.GetComponent<RectTransform>(), designX, designY, w, h);
            Image img = go.GetComponent<Image>();
            img.sprite = sp != null ? sp : GetWhiteSprite();
            img.color = sp != null ? Color.white : new Color(0.10f, 0.09f, 0.16f, 0.92f);
            img.raycastTarget = false;
            return go;
        }

        private static TextMeshProUGUI CreateShadowedLabel(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions align, float designX, float designY, float w, float h, float shadowOffset)
        {
            TextMeshProUGUI sh = CreateTMP(parent, name + "_Shadow", text, size, new Color(0f, 0f, 0f, 0.86f), align, false);
            SetCenterPos(sh.rectTransform, designX + shadowOffset, designY + shadowOffset, w, h);

            TextMeshProUGUI fg = CreateTMP(parent, name, text, size, color, align, false);
            SetCenterPos(fg.rectTransform, designX, designY, w, h);
            return fg;
        }

        private static TextMeshProUGUI CreateTMP(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions align, bool addShadow)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            if (_cachedFont != null)
            {
                tmp.font = _cachedFont;
                if (_cachedFontMat != null)
                {
                    tmp.fontSharedMaterial = _cachedFontMat;
                }
            }
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetCenterPos(RectTransform rt, float designX, float designY, float w, float h)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = ToUnityPos(designX, designY);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetLocalPos(RectTransform rt, float lx, float ly, float w, float h)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(lx, ly);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static Sprite GetWhiteSprite()
        {
            if (_whiteSprite == null)
            {
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
                tex.Apply();
                _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
            }
            return _whiteSprite;
        }

        private static Sprite GetCircleSprite()
        {
            if (_circleSprite == null)
            {
                const int sz = 48;
                Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
                float r = sz * 0.5f;
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
                    }
                }
                tex.Apply();
                _circleSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
            }
            return _circleSprite;
        }
    }

    [HarmonyPatch(typeof(CharStatV4), "Update")]
    public static class Yukari_CharStatV4_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(CharStatV4 __instance)
        {
            TalentTreeUI.EnsureEntryButton(__instance);
        }
    }

    [HarmonyPatch(typeof(UIManager), "BackButton")]
    public static class Yukari_UIManager_BackButton_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            if (TalentTreeUI.IsModalOpen)
            {
                TalentTreeUI.CloseModal();
                return false;
            }
            return true;
        }
    }
}
