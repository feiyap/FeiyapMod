using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫角色界面「境界进化」入口按钮与 25 节点天赋树 uGUI 弹窗。
    /// 布局 1:1 对齐参考原型：顶栏（标题 + 境界点 + 营地免费重置 + 关闭）、左侧 3 支线 5 排菱形树、右侧节点详情与激活面板。
    /// </summary>
    public static class TalentTreeUI
    {
        private const float EntryBtnWidth = 84f;
        private const float EntryBtnHeight = 52f;
        private const float GapFromLevelUp = 14f;

        private static GameObject _entryBtnObj;
        private static TextMeshProUGUI _entryLabel;
        private static TextMeshProUGUI _entryBadgeText;
        private static GameObject _entryBadgeObj;
        private static CharStatV4 _boundUi;
        private static TMP_FontAsset _cachedFont;
        private static Material _cachedFontMat;

        private static GameObject _modalRoot;
        private static TextMeshProUGUI _pointsText;
        private static Button _resetBtn;
        private static Image _resetBtnImg;
        private static TextMeshProUGUI _resetBtnText;
        private static TextMeshProUGUI _footerStatusText;
        private static TextMeshProUGUI _statAText;
        private static TextMeshProUGUI _statBText;
        private static TextMeshProUGUI _statCText;

        private static TextMeshProUGUI _detailBadgeText;
        private static Image _detailBadgeImg;
        private static TextMeshProUGUI _detailBranchText;
        private static TextMeshProUGUI _detailTitleText;
        private static TextMeshProUGUI _detailTagText;
        private static GameObject _detailCardBox;
        private static TextMeshProUGUI _detailCardText;
        private static TextMeshProUGUI _detailDescText;
        private static TextMeshProUGUI _detailPrereqText;
        private static Button _activateBtn;
        private static Image _activateBtnImg;
        private static TextMeshProUGUI _activateBtnText;
        private static TextMeshProUGUI _detailHintText;

        private static readonly Dictionary<string, NodeWidget> _nodeWidgets = new Dictionary<string, NodeWidget>();
        private static readonly List<LinkWidget> _linkWidgets = new List<LinkWidget>();
        private static string _selectedNodeId = "Root";

        private static Sprite _whiteSprite;
        private static Sprite _circleSprite;

        private class NodeWidget
        {
            public TalentNodeDef Def;
            public Image ShapeImg;
            public Image OuterRingImg;
            public TextMeshProUGUI IconText;
            public Image CostBg;
            public TextMeshProUGUI CostText;
            public TextMeshProUGUI LabelText;
        }

        private class LinkWidget
        {
            public string ParentId;
            public string ChildId;
            public TalentBranch Branch;
            public Image LineImg;
        }

        public static void EnsureEntryButton(CharStatV4 ui)
        {
            if (ui == null || !ui.gameObject.activeInHierarchy)
            {
                CloseModal();
                return;
            }
            // 战斗中不允许进入天赋进化面板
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

            // Esc 快捷键关闭弹窗
            if (_modalRoot != null && _modalRoot.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseModal();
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
            _nodeWidgets.Clear();
            _linkWidgets.Clear();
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
            rt.sizeDelta = new Vector2(EntryBtnWidth, EntryBtnHeight);

            Image img = go.GetComponent<Image>();
            img.sprite = GetWhiteSprite();
            img.color = new Color(0.28f, 0.11f, 0.48f, 0.96f);

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.95f, 0.78f, 0.30f, 0.90f);
            outline.effectDistance = new Vector2(2f, -2f);

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OpenModal);

            _entryLabel = CreateTMP(go.transform, "Label", "境界进化", 17f, new Color(1f, 0.93f, 0.68f, 1f), TextAlignmentOptions.Center);
            StretchFull(_entryLabel.rectTransform);

            // 剩余境界点红色/金色角标
            _entryBadgeObj = new GameObject("Badge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            _entryBadgeObj.transform.SetParent(go.transform, false);
            RectTransform brt = _entryBadgeObj.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(1f, 1f);
            brt.anchorMax = new Vector2(1f, 1f);
            brt.pivot = new Vector2(0.5f, 0.5f);
            brt.sizeDelta = new Vector2(24f, 24f);
            brt.anchoredPosition = new Vector2(-2f, -2f);
            Image bImg = _entryBadgeObj.GetComponent<Image>();
            bImg.sprite = GetCircleSprite();
            bImg.color = new Color(0.86f, 0.22f, 0.34f, 1f);
            bImg.raycastTarget = false;

            _entryBadgeText = CreateTMP(_entryBadgeObj.transform, "Num", "2", 14f, Color.white, TextAlignmentOptions.Center);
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
                levelRt.anchoredPosition.x - levelHalfW - GapFromLevelUp - EntryBtnWidth * 0.5f,
                levelRt.anchoredPosition.y);
            _entryBtnObj.transform.SetAsLastSibling();
        }

        public static void OpenModal()
        {
            if (BattleSystem.instance != null || _boundUi == null)
            {
                return;
            }
            if (_modalRoot == null)
            {
                BuildModal(_boundUi.transform.root);
            }
            if (_modalRoot != null)
            {
                _modalRoot.SetActive(true);
                _modalRoot.transform.SetAsLastSibling();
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

        private static void BuildModal(Transform canvasRoot)
        {
            _nodeWidgets.Clear();
            _linkWidgets.Clear();

            _modalRoot = new GameObject("YakumoYukari_TalentTreeModal", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            _modalRoot.transform.SetParent(canvasRoot, false);
            StretchFull(_modalRoot.GetComponent<RectTransform>());
            Image dim = _modalRoot.GetComponent<Image>();
            dim.sprite = GetWhiteSprite();
            dim.color = new Color(0.03f, 0.02f, 0.07f, 0.82f);

            // 居中主窗口 (1280 x 760)
            GameObject win = new GameObject("Window", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            win.transform.SetParent(_modalRoot.transform, false);
            RectTransform wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.pivot = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1260f, 750f);
            Image wImg = win.GetComponent<Image>();
            wImg.sprite = GetWhiteSprite();
            wImg.color = new Color(0.07f, 0.05f, 0.14f, 0.98f);
            Outline wOutline = win.AddComponent<Outline>();
            wOutline.effectColor = new Color(0.85f, 0.65f, 0.24f, 0.85f);
            wOutline.effectDistance = new Vector2(2f, -2f);

            // 顶部红金隙间饰条
            GameObject ribbon = CreateRect(win.transform, "Ribbon", 0f, 1f, 1f, 1f, new Vector2(0f, -4f), Vector2.zero, new Color(0.82f, 0.24f, 0.34f, 0.92f));
            ribbon.GetComponent<Image>().raycastTarget = false;

            // 顶栏 Header (高 72)
            GameObject header = CreateRect(win.transform, "Header", 0f, 1f, 1f, 1f, new Vector2(0f, -76f), new Vector2(0f, -4f), new Color(0.10f, 0.07f, 0.20f, 0.98f));
            TextMeshProUGUI titleTxt = CreateTMP(header.transform, "Title", "境界进化 · 八云紫", 26f, new Color(1f, 0.90f, 0.60f, 1f), TextAlignmentOptions.MidlineLeft);
            SetAnchored(titleTxt.rectTransform, 0f, 0.5f, 0f, 0.5f, new Vector2(24f, 8f), new Vector2(360f, 34f));

            TextMeshProUGUI subTxt = CreateTMP(header.transform, "SubTitle", "操纵境界程度的能力 · 表界与里界 · 越界体系", 14f, new Color(0.76f, 0.68f, 0.92f, 0.9f), TextAlignmentOptions.MidlineLeft);
            SetAnchored(subTxt.rectTransform, 0f, 0.5f, 0f, 0.5f, new Vector2(24f, -18f), new Vector2(440f, 22f));

            // 境界点展示盒
            GameObject ptBox = CreateRect(header.transform, "PointsBox", 1f, 0.5f, 1f, 0.5f, new Vector2(-430f, -22f), new Vector2(-246f, 22f), new Color(0.15f, 0.10f, 0.28f, 1f));
            Outline ptOut = ptBox.AddComponent<Outline>();
            ptOut.effectColor = new Color(0.68f, 0.45f, 0.95f, 0.7f);
            ptOut.effectDistance = new Vector2(1.5f, -1.5f);
            _pointsText = CreateTMP(ptBox.transform, "PointsText", "剩余境界点：2", 16f, new Color(1f, 0.88f, 0.45f, 1f), TextAlignmentOptions.Center);
            StretchFull(_pointsText.rectTransform);

            // 营地免费重置按钮
            GameObject resetGo = CreateRect(header.transform, "ResetBtn", 1f, 0.5f, 1f, 0.5f, new Vector2(-232f, -22f), new Vector2(-68f, 22f), new Color(0.32f, 0.16f, 0.08f, 0.95f));
            _resetBtnImg = resetGo.GetComponent<Image>();
            _resetBtn = resetGo.AddComponent<Button>();
            _resetBtn.targetGraphic = _resetBtnImg;
            _resetBtn.onClick.AddListener(OnClickReset);
            _resetBtnText = CreateTMP(resetGo.transform, "ResetText", "营地免费重置", 15f, new Color(1f, 0.88f, 0.62f, 1f), TextAlignmentOptions.Center);
            StretchFull(_resetBtnText.rectTransform);

            // 关闭按钮
            GameObject closeGo = CreateRect(header.transform, "CloseBtn", 1f, 0.5f, 1f, 0.5f, new Vector2(-54f, -20f), new Vector2(-14f, 20f), new Color(0.24f, 0.16f, 0.30f, 0.95f));
            Button closeBtn = closeGo.AddComponent<Button>();
            closeBtn.targetGraphic = closeGo.GetComponent<Image>();
            closeBtn.onClick.AddListener(CloseModal);
            TextMeshProUGUI closeTxt = CreateTMP(closeGo.transform, "X", "×", 24f, Color.white, TextAlignmentOptions.Center);
            StretchFull(closeTxt.rectTransform);

            // 底栏 Footer (高 34)
            GameObject footer = CreateRect(win.transform, "Footer", 0f, 0f, 1f, 0f, Vector2.zero, new Vector2(0f, 34f), new Color(0.05f, 0.04f, 0.10f, 1f));
            TextMeshProUGUI ruleTxt = CreateTMP(footer.transform, "Rule", "境界点来源：开局+2 · 普通战+1 · Boss战+2 · 每关首次篝火+1 · 进新关+1", 13f, new Color(0.72f, 0.66f, 0.86f, 0.85f), TextAlignmentOptions.MidlineLeft);
            SetAnchored(ruleTxt.rectTransform, 0f, 0.5f, 0f, 0.5f, new Vector2(18f, 0f), new Vector2(680f, 24f));
            _footerStatusText = CreateTMP(footer.transform, "Status", "已激活：1 / 25", 13f, new Color(0.95f, 0.85f, 0.58f, 0.95f), TextAlignmentOptions.MidlineRight);
            SetAnchored(_footerStatusText.rectTransform, 1f, 0.5f, 1f, 0.5f, new Vector2(-340f, 0f), new Vector2(320f, 24f));

            // 左侧树画布区域 (宽 880)
            GameObject leftPane = CreateRect(win.transform, "TreePane", 0f, 0f, 0f, 1f, new Vector2(16f, 44f), new Vector2(896f, -86f), new Color(0.05f, 0.04f, 0.11f, 0.95f));
            Outline leftOut = leftPane.AddComponent<Outline>();
            leftOut.effectColor = new Color(0.45f, 0.30f, 0.72f, 0.45f);
            leftOut.effectDistance = new Vector2(1f, -1f);

            // 三列标题
            CreateBranchHeader(leftPane.transform, 0f, 0.333f, "A · 倒计时专精", "隙间时律 · 莲子 / 梅莉协同", new Color(0.10f, 0.24f, 0.38f, 0.80f), new Color(0.48f, 0.84f, 1f, 1f));
            CreateBranchHeader(leftPane.transform, 0.333f, 0.666f, "B · 强化自身专精", "境界裂变 · 队伍主输出手", new Color(0.32f, 0.10f, 0.36f, 0.80f), new Color(0.95f, 0.58f, 1f, 1f));
            CreateBranchHeader(leftPane.transform, 0.666f, 1f, "C · 辅助增益专精", "博丽大结界 · 灵梦搭档 / 坦克", new Color(0.32f, 0.22f, 0.08f, 0.80f), new Color(1f, 0.82f, 0.38f, 1f));

            // 节点与连线区（排除顶部 52px 列头）
            GameObject stage = CreateRect(leftPane.transform, "Stage", 0f, 0f, 1f, 1f, new Vector2(6f, 6f), new Vector2(-6f, -58f), new Color(0.04f, 0.03f, 0.09f, 0.6f));
            float stageW = 868f;
            float stageH = 556f;

            // 先建连线层
            GameObject linksLayer = new GameObject("Links", typeof(RectTransform));
            linksLayer.transform.SetParent(stage.transform, false);
            StretchFull(linksLayer.GetComponent<RectTransform>());

            foreach (TalentNodeDef node in YukariTalentTree.AllNodes)
            {
                if (node.Prereqs == null)
                {
                    continue;
                }
                foreach (string pid in node.Prereqs)
                {
                    TalentNodeDef parent;
                    if (!YukariTalentTree.NodeMap.TryGetValue(pid, out parent))
                    {
                        continue;
                    }
                    Vector2 p1 = NodeToPos(parent, stageW, stageH);
                    Vector2 p2 = NodeToPos(node, stageW, stageH);
                    Image line = CreateLine(linksLayer.transform, p1, p2, 3f);
                    _linkWidgets.Add(new LinkWidget
                    {
                        ParentId = pid,
                        ChildId = node.Id,
                        Branch = node.Branch,
                        LineImg = line
                    });
                }
            }

            // 再建节点层
            GameObject nodesLayer = new GameObject("Nodes", typeof(RectTransform));
            nodesLayer.transform.SetParent(stage.transform, false);
            StretchFull(nodesLayer.GetComponent<RectTransform>());

            foreach (TalentNodeDef node in YukariTalentTree.AllNodes)
            {
                BuildNodeWidget(nodesLayer.transform, node, stageW, stageH);
            }

            // 右侧详情面板 (x: 908 ~ 1244)
            GameObject rightPane = CreateRect(win.transform, "DetailPane", 0f, 0f, 1f, 1f, new Vector2(908f, 44f), new Vector2(-16f, -86f), new Color(0.09f, 0.07f, 0.18f, 0.96f));
            Outline rightOut = rightPane.AddComponent<Outline>();
            rightOut.effectColor = new Color(0.52f, 0.36f, 0.78f, 0.50f);
            rightOut.effectDistance = new Vector2(1.5f, -1.5f);

            BuildDetailPanel(rightPane.transform);
        }

        private static Vector2 NodeToPos(TalentNodeDef node, float w, float h)
        {
            float px = (node.X - 0.5f) * w;
            float py = (0.5f - node.Y) * h;
            return new Vector2(px, py);
        }

        private static void BuildNodeWidget(Transform parent, TalentNodeDef node, float stageW, float stageH)
        {
            GameObject go = new GameObject("Node_" + node.Id, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = NodeToPos(node, stageW, stageH);
            rt.sizeDelta = new Vector2(76f, 76f);

            float size = node.Type == TalentNodeType.Root ? 50f
                : node.Type == TalentNodeType.Ultimate ? 52f
                : node.Type == TalentNodeType.SkillUpgrade ? 40f
                : 38f;

            // 外圈选中光环
            GameObject ringGo = new GameObject("Ring", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            ringGo.transform.SetParent(go.transform, false);
            RectTransform rrt = ringGo.GetComponent<RectTransform>();
            rrt.sizeDelta = new Vector2(size + 10f, size + 10f);
            rrt.anchoredPosition = new Vector2(0f, 8f);
            if (node.Type == TalentNodeType.SkillUpgrade)
            {
                rrt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            Image ringImg = ringGo.GetComponent<Image>();
            ringImg.sprite = node.Type == TalentNodeType.SkillUpgrade ? GetWhiteSprite() : GetCircleSprite();
            ringImg.color = new Color(1f, 0.86f, 0.28f, 0f);
            ringImg.raycastTarget = false;

            // 节点主体按钮
            GameObject btnGo = new GameObject("Shape", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(go.transform, false);
            RectTransform brt = btnGo.GetComponent<RectTransform>();
            brt.sizeDelta = new Vector2(size, size);
            brt.anchoredPosition = new Vector2(0f, 8f);
            if (node.Type == TalentNodeType.SkillUpgrade)
            {
                brt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            Image shapeImg = btnGo.GetComponent<Image>();
            shapeImg.sprite = node.Type == TalentNodeType.SkillUpgrade ? GetWhiteSprite() : GetCircleSprite();
            Outline sOut = btnGo.AddComponent<Outline>();
            sOut.effectColor = new Color(0.95f, 0.85f, 0.45f, 0.7f);
            sOut.effectDistance = new Vector2(1.5f, -1.5f);

            Button btn = btnGo.GetComponent<Button>();
            btn.targetGraphic = shapeImg;
            string capturedId = node.Id;
            btn.onClick.AddListener(() =>
            {
                _selectedNodeId = capturedId;
                RefreshModal();
            });

            // 图标字（菱形节点反旋回正）
            TextMeshProUGUI iconTxt = CreateTMP(btnGo.transform, "Icon", node.IconChar, node.Type == TalentNodeType.Ultimate ? 20f : 17f, Color.white, TextAlignmentOptions.Center);
            StretchFull(iconTxt.rectTransform);
            if (node.Type == TalentNodeType.SkillUpgrade)
            {
                iconTxt.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            }

            // 单卡强化星标
            if (node.Type == TalentNodeType.SkillUpgrade)
            {
                TextMeshProUGUI star = CreateTMP(go.transform, "Star", "★", 14f, new Color(1f, 0.85f, 0.25f, 1f), TextAlignmentOptions.Center);
                SetAnchored(star.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(20f, 26f), new Vector2(18f, 18f));
            }

            // 费用/完成小角标
            Image costBg = null;
            TextMeshProUGUI costTxt = null;
            if (node.Cost > 0)
            {
                GameObject cGo = new GameObject("Cost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                cGo.transform.SetParent(go.transform, false);
                RectTransform crt = cGo.GetComponent<RectTransform>();
                crt.sizeDelta = new Vector2(20f, 20f);
                crt.anchoredPosition = new Vector2(18f, -6f);
                costBg = cGo.GetComponent<Image>();
                costBg.sprite = GetCircleSprite();
                costBg.raycastTarget = false;
                costTxt = CreateTMP(cGo.transform, "Val", node.Cost.ToString(), 12f, Color.white, TextAlignmentOptions.Center);
                StretchFull(costTxt.rectTransform);
            }

            // 底部短名称
            TextMeshProUGUI lbl = CreateTMP(go.transform, "Label", node.ShortName, 12.5f, new Color(0.92f, 0.90f, 0.98f, 1f), TextAlignmentOptions.Center);
            SetAnchored(lbl.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(0f, -24f), new Vector2(92f, 18f));

            _nodeWidgets[node.Id] = new NodeWidget
            {
                Def = node,
                ShapeImg = shapeImg,
                OuterRingImg = ringImg,
                IconText = iconTxt,
                CostBg = costBg,
                CostText = costTxt,
                LabelText = lbl
            };
        }

        private static void BuildDetailPanel(Transform parent)
        {
            // 顶部节点图标 + 支线 + 名称
            GameObject badgeGo = CreateRect(parent, "Badge", 0f, 1f, 0f, 1f, new Vector2(16f, -68f), new Vector2(68f, -16f), new Color(0.35f, 0.15f, 0.55f, 1f));
            _detailBadgeImg = badgeGo.GetComponent<Image>();
            _detailBadgeText = CreateTMP(badgeGo.transform, "Icon", "隙", 24f, new Color(1f, 0.94f, 0.72f, 1f), TextAlignmentOptions.Center);
            StretchFull(_detailBadgeText.rectTransform);

            _detailBranchText = CreateTMP(parent, "Branch", "核心根节点", 13f, new Color(0.76f, 0.62f, 0.98f, 1f), TextAlignmentOptions.MidlineLeft);
            SetAnchored(_detailBranchText.rectTransform, 0f, 1f, 1f, 1f, new Vector2(80f, -26f), new Vector2(-14f, 20f));
            _detailBranchText.rectTransform.offsetMin = new Vector2(80f, -38f);
            _detailBranchText.rectTransform.offsetMax = new Vector2(-14f, -16f);

            _detailTitleText = CreateTMP(parent, "Title", "境界的贤者", 19f, new Color(1f, 0.92f, 0.65f, 1f), TextAlignmentOptions.MidlineLeft);
            _detailTitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailTitleText.rectTransform.offsetMin = new Vector2(80f, -68f);
            _detailTitleText.rectTransform.offsetMax = new Vector2(-14f, -38f);

            // 类型与消耗标签行
            _detailTagText = CreateTMP(parent, "Tags", "", 13f, new Color(0.85f, 0.82f, 0.96f, 1f), TextAlignmentOptions.MidlineLeft);
            _detailTagText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailTagText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailTagText.rectTransform.offsetMin = new Vector2(16f, -98f);
            _detailTagText.rectTransform.offsetMax = new Vector2(-16f, -74f);

            // 单卡专属强化高亮盒
            _detailCardBox = CreateRect(parent, "CardBox", 0f, 1f, 1f, 1f, new Vector2(16f, -158f), new Vector2(-16f, -104f), new Color(0.28f, 0.19f, 0.06f, 0.85f));
            Outline cOut = _detailCardBox.AddComponent<Outline>();
            cOut.effectColor = new Color(0.95f, 0.72f, 0.24f, 0.7f);
            cOut.effectDistance = new Vector2(1f, -1f);
            _detailCardText = CreateTMP(_detailCardBox.transform, "CardText", "", 13.5f, new Color(1f, 0.90f, 0.56f, 1f), TextAlignmentOptions.MidlineLeft);
            _detailCardText.enableWordWrapping = true;
            _detailCardText.rectTransform.anchorMin = Vector2.zero;
            _detailCardText.rectTransform.anchorMax = Vector2.one;
            _detailCardText.rectTransform.offsetMin = new Vector2(10f, 4f);
            _detailCardText.rectTransform.offsetMax = new Vector2(-10f, -4f);

            // 效果说明盒
            GameObject descBox = CreateRect(parent, "DescBox", 0f, 0f, 1f, 1f, new Vector2(16f, 200f), new Vector2(-16f, -168f), new Color(0.05f, 0.04f, 0.11f, 0.95f));
            _detailDescText = CreateTMP(descBox.transform, "DescText", "", 14.5f, new Color(0.92f, 0.93f, 0.98f, 1f), TextAlignmentOptions.TopLeft);
            _detailDescText.enableWordWrapping = true;
            _detailDescText.rectTransform.anchorMin = Vector2.zero;
            _detailDescText.rectTransform.anchorMax = Vector2.one;
            _detailDescText.rectTransform.offsetMin = new Vector2(12f, 10f);
            _detailDescText.rectTransform.offsetMax = new Vector2(-12f, -10f);

            // 前置条件盒
            GameObject preBox = CreateRect(parent, "PrereqBox", 0f, 0f, 1f, 0f, new Vector2(16f, 144f), new Vector2(-16f, 192f), new Color(0.12f, 0.09f, 0.24f, 0.90f));
            _detailPrereqText = CreateTMP(preBox.transform, "PrereqText", "", 13f, new Color(0.84f, 0.82f, 0.94f, 1f), TextAlignmentOptions.MidlineLeft);
            _detailPrereqText.enableWordWrapping = true;
            _detailPrereqText.rectTransform.anchorMin = Vector2.zero;
            _detailPrereqText.rectTransform.anchorMax = Vector2.one;
            _detailPrereqText.rectTransform.offsetMin = new Vector2(10f, 4f);
            _detailPrereqText.rectTransform.offsetMax = new Vector2(-10f, -4f);

            // 激活按钮
            GameObject actGo = CreateRect(parent, "ActivateBtn", 0f, 0f, 1f, 0f, new Vector2(16f, 88f), new Vector2(-16f, 134f), new Color(0.45f, 0.18f, 0.72f, 1f));
            _activateBtnImg = actGo.GetComponent<Image>();
            _activateBtn = actGo.AddComponent<Button>();
            _activateBtn.targetGraphic = _activateBtnImg;
            _activateBtn.onClick.AddListener(OnClickActivate);
            _activateBtnText = CreateTMP(actGo.transform, "ActTxt", "节点已激活", 16f, Color.white, TextAlignmentOptions.Center);
            StretchFull(_activateBtnText.rectTransform);

            _detailHintText = CreateTMP(parent, "Hint", "", 12.5f, new Color(0.78f, 0.72f, 0.92f, 0.9f), TextAlignmentOptions.Center);
            _detailHintText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _detailHintText.rectTransform.anchorMax = new Vector2(1f, 0f);
            _detailHintText.rectTransform.offsetMin = new Vector2(14f, 64f);
            _detailHintText.rectTransform.offsetMax = new Vector2(-14f, 84f);

            // 三支线投入汇总栏
            _statAText = CreateStatBox(parent, 0.04f, 0.34f, "A 倒计时", new Color(0.08f, 0.20f, 0.32f, 0.85f), new Color(0.55f, 0.86f, 1f, 1f));
            _statBText = CreateStatBox(parent, 0.35f, 0.65f, "B 自身", new Color(0.28f, 0.09f, 0.30f, 0.85f), new Color(0.96f, 0.62f, 1f, 1f));
            _statCText = CreateStatBox(parent, 0.66f, 0.96f, "C 坦辅", new Color(0.28f, 0.19f, 0.06f, 0.85f), new Color(1f, 0.84f, 0.44f, 1f));
        }

        private static TextMeshProUGUI CreateStatBox(Transform parent, float minX, float maxX, string title, Color bg, Color fg)
        {
            GameObject box = CreateRect(parent, "Stat_" + title, minX, 0f, maxX, 0f, new Vector2(0f, 12f), new Vector2(0f, 58f), bg);
            TextMeshProUGUI t = CreateTMP(box.transform, "Val", title + "\n0 / 12", 13f, fg, TextAlignmentOptions.Center);
            StretchFull(t.rectTransform);
            return t;
        }

        private static void CreateBranchHeader(Transform parent, float minX, float maxX, string main, string sub, Color bg, Color fg)
        {
            GameObject box = CreateRect(parent, "Header_" + main, minX, 1f, maxX, 1f, new Vector2(4f, -52f), new Vector2(-4f, -4f), bg);
            TextMeshProUGUI txt = CreateTMP(box.transform, "Txt", "<b>" + main + "</b>\n<size=12>" + sub + "</size>", 14.5f, fg, TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform);
        }

        private static void OnClickActivate()
        {
            if (YukariTalentTree.UnlockNode(_selectedNodeId))
            {
                RefreshModal();
                if (_boundUi != null)
                {
                    try { _boundUi.SkillUPdate(); } catch { }
                }
            }
        }

        private static void OnClickReset()
        {
            if (YukariTalentTree.ResetAtCampfire())
            {
                RefreshModal();
            }
        }

        private static void RefreshModal()
        {
            if (_modalRoot == null)
            {
                return;
            }
            CV_YakumoYukari save = YukariTalentTree.GetSave(true);
            int rem = YukariTalentTree.GetRemainingPoints();
            int spent = YukariTalentTree.GetSpentPoints();
            int total = save != null ? save.TotalPoints : 2;
            int unlockedCount = save != null ? save.UnlockedNodes.Count : 1;

            _pointsText.text = string.Format("剩余境界点：{0}", rem);
            _footerStatusText.text = string.Format("已激活：{0} / {1}（已投入 {2}/{3}）", unlockedCount, YukariTalentTree.AllNodes.Count, spent, total);
            _statAText.text = string.Format("A 倒计时\n{0} / 12", YukariTalentTree.GetBranchSpent(TalentBranch.A));
            _statBText.text = string.Format("B 自身\n{0} / 12", YukariTalentTree.GetBranchSpent(TalentBranch.B));
            _statCText.text = string.Format("C 坦辅\n{0} / 12", YukariTalentTree.GetBranchSpent(TalentBranch.C));

            // 营地重置按钮状态
            bool atCamp = YukariTalentTree.IsAtCampfire();
            bool canReset = atCamp && unlockedCount > 1;
            _resetBtn.interactable = canReset;
            _resetBtnText.text = atCamp ? "营地免费重置" : "仅营地篝火可重置";
            _resetBtnImg.color = canReset
                ? new Color(0.55f, 0.25f, 0.08f, 0.96f)
                : new Color(0.18f, 0.16f, 0.24f, 0.80f);
            _resetBtnText.color = canReset
                ? new Color(1f, 0.90f, 0.60f, 1f)
                : new Color(0.56f, 0.54f, 0.64f, 0.9f);

            // 更新连线颜色
            foreach (LinkWidget lw in _linkWidgets)
            {
                bool pLit = YukariTalentTree.Has(lw.ParentId);
                bool cLit = YukariTalentTree.Has(lw.ChildId);
                Color bc = GetBranchColor(lw.Branch);
                if (pLit && cLit)
                {
                    lw.LineImg.color = new Color(bc.r, bc.g, bc.b, 0.95f);
                }
                else if (pLit)
                {
                    lw.LineImg.color = new Color(bc.r, bc.g, bc.b, 0.42f);
                }
                else
                {
                    lw.LineImg.color = new Color(0.32f, 0.36f, 0.46f, 0.35f);
                }
            }

            // 更新 25 个节点状态
            foreach (KeyValuePair<string, NodeWidget> kv in _nodeWidgets)
            {
                NodeWidget w = kv.Value;
                bool lit = YukariTalentTree.Has(w.Def.Id);
                bool prereqMet = YukariTalentTree.IsPrereqMet(w.Def);
                bool affordable = rem >= w.Def.Cost;
                bool selected = w.Def.Id == _selectedNodeId;
                Color bc = GetBranchColor(w.Def.Branch);

                if (lit)
                {
                    w.ShapeImg.color = new Color(bc.r * 0.78f, bc.g * 0.78f, bc.b * 0.78f, 1f);
                    w.IconText.color = new Color(1f, 0.96f, 0.78f, 1f);
                    w.LabelText.color = new Color(1f, 0.94f, 0.72f, 1f);
                }
                else if (prereqMet)
                {
                    w.ShapeImg.color = new Color(0.16f, 0.13f, 0.28f, 0.98f);
                    w.IconText.color = affordable ? Color.white : new Color(0.75f, 0.74f, 0.84f, 1f);
                    w.LabelText.color = new Color(0.88f, 0.85f, 0.98f, 1f);
                }
                else
                {
                    w.ShapeImg.color = new Color(0.10f, 0.10f, 0.16f, 0.92f);
                    w.IconText.color = new Color(0.45f, 0.47f, 0.56f, 1f);
                    w.LabelText.color = new Color(0.50f, 0.52f, 0.60f, 1f);
                }

                w.OuterRingImg.color = selected
                    ? new Color(1f, 0.86f, 0.28f, 0.95f)
                    : (!lit && prereqMet && affordable ? new Color(bc.r, bc.g, bc.b, 0.45f) : new Color(0f, 0f, 0f, 0f));

                if (w.CostBg != null && w.CostText != null)
                {
                    if (lit)
                    {
                        w.CostBg.color = new Color(0.18f, 0.72f, 0.44f, 1f);
                        w.CostText.text = "✓";
                        w.CostText.color = Color.black;
                    }
                    else if (prereqMet && affordable)
                    {
                        w.CostBg.color = new Color(0.52f, 0.22f, 0.82f, 1f);
                        w.CostText.text = w.Def.Cost.ToString();
                        w.CostText.color = new Color(1f, 0.92f, 0.60f, 1f);
                    }
                    else
                    {
                        w.CostBg.color = new Color(0.18f, 0.20f, 0.28f, 1f);
                        w.CostText.text = w.Def.Cost.ToString();
                        w.CostText.color = new Color(0.60f, 0.62f, 0.70f, 1f);
                    }
                }
            }

            // 更新右侧详情面板
            TalentNodeDef cur;
            if (!YukariTalentTree.NodeMap.TryGetValue(_selectedNodeId, out cur))
            {
                cur = YukariTalentTree.NodeMap["Root"];
                _selectedNodeId = cur.Id;
            }
            bool curLit = YukariTalentTree.Has(cur.Id);
            bool curPrereq = YukariTalentTree.IsPrereqMet(cur);
            bool curAfford = rem >= cur.Cost;
            Color curColor = GetBranchColor(cur.Branch);

            _detailBadgeImg.color = new Color(curColor.r * 0.62f, curColor.g * 0.62f, curColor.b * 0.62f, 1f);
            _detailBadgeText.text = cur.IconChar;
            _detailBranchText.text = GetBranchTitle(cur.Branch);
            _detailTitleText.text = cur.Title;

            string typeTag = cur.Type == TalentNodeType.Root ? "核心起始"
                : cur.Type == TalentNodeType.SkillUpgrade ? "<color=#FCD34D>★ 单卡专属强化</color>"
                : cur.Type == TalentNodeType.Ultimate ? "<color=#F0ABFC>◆ 支线终极质变</color>"
                : "● 基础小节点";
            string costTag = cur.Cost > 0 ? string.Format("  |  消耗：{0} 境界点", cur.Cost) : "";
            string stateTag = curLit ? "  |  <color=#6EE7B7>已激活</color>" : "  |  <color=#94A3B8>未激活</color>";
            _detailTagText.text = typeTag + costTag + stateTag;

            if (!string.IsNullOrEmpty(cur.Cards))
            {
                _detailCardBox.SetActive(true);
                _detailCardText.text = "<b>★ 专属强化对象</b>\n" + cur.Cards;
            }
            else
            {
                _detailCardBox.SetActive(false);
            }

            _detailDescText.text = string.Join("\n\n", cur.DescLines.Select(l => "• " + l).ToArray());

            if (cur.Prereqs == null || cur.Prereqs.Length == 0)
            {
                _detailPrereqText.text = "前置条件：无（角色自带初始开启）";
            }
            else
            {
                string sep = cur.AnyPrereq ? " 或 " : " 且 ";
                IEnumerable<string> parts = cur.Prereqs.Select(pid =>
                {
                    TalentNodeDef pd = YukariTalentTree.NodeMap[pid];
                    bool ok = YukariTalentTree.Has(pid);
                    return string.Format("<color={0}>{1}({2})</color>", ok ? "#6EE7B7" : "#FDA4AF", pd.ShortName, ok ? "已达成" : "未激活");
                });
                _detailPrereqText.text = "前置条件：" + string.Join(sep, parts.ToArray());
            }

            if (curLit)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = "节点已激活";
                _activateBtnImg.color = new Color(0.10f, 0.34f, 0.24f, 0.90f);
                _detailHintText.text = "当前周目已生效";
            }
            else if (!curPrereq)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = "前置节点未达成";
                _activateBtnImg.color = new Color(0.18f, 0.20f, 0.26f, 0.88f);
                _detailHintText.text = "请先激活上方前置节点";
            }
            else if (!curAfford)
            {
                _activateBtn.interactable = false;
                _activateBtnText.text = string.Format("境界点不足（需要 {0} 点）", cur.Cost);
                _activateBtnImg.color = new Color(0.36f, 0.12f, 0.18f, 0.88f);
                _detailHintText.text = "战斗胜利、篝火或推图可获取更多境界点";
            }
            else
            {
                _activateBtn.interactable = true;
                _activateBtnText.text = string.Format("激活节点（消耗 {0} 境界点）", cur.Cost);
                _activateBtnImg.color = new Color(0.56f, 0.20f, 0.80f, 1f);
                _detailHintText.text = "点击立刻点亮该境界节点";
            }
        }

        private static Color GetBranchColor(TalentBranch branch)
        {
            switch (branch)
            {
                case TalentBranch.A: return new Color(0.28f, 0.76f, 0.98f, 1f);
                case TalentBranch.B: return new Color(0.92f, 0.42f, 0.98f, 1f);
                case TalentBranch.C: return new Color(0.98f, 0.76f, 0.24f, 1f);
                default: return new Color(0.75f, 0.52f, 0.98f, 1f);
            }
        }

        private static string GetBranchTitle(TalentBranch branch)
        {
            switch (branch)
            {
                case TalentBranch.A: return "A 支线 · 倒计时专精";
                case TalentBranch.B: return "B 支线 · 强化自身专精";
                case TalentBranch.C: return "C 支线 · 辅助增益专精";
                default: return "核心根节点";
            }
        }

        private static GameObject CreateRect(Transform parent, string name, float minX, float minY, float maxX, float maxY, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Image img = go.GetComponent<Image>();
            img.sprite = GetWhiteSprite();
            img.color = color;
            return go;
        }

        private static Image CreateLine(Transform parent, Vector2 p1, Vector2 p2, float thickness)
        {
            GameObject go = new GameObject("Link", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            Vector2 dir = p2 - p1;
            float dist = dir.magnitude;
            rt.anchoredPosition = (p1 + p2) * 0.5f;
            rt.sizeDelta = new Vector2(dist, thickness);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            Image img = go.GetComponent<Image>();
            img.sprite = GetWhiteSprite();
            img.raycastTarget = false;
            return img;
        }

        private static TextMeshProUGUI CreateTMP(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions align)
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

        private static void SetAnchored(RectTransform rt, float minX, float minY, float maxX, float maxY, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.pivot = new Vector2(minX, minY);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private static Sprite GetWhiteSprite()
        {
            if (_whiteSprite == null)
            {
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                Color[] px = { Color.white, Color.white, Color.white, Color.white };
                tex.SetPixels(px);
                tex.Apply();
                _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
            }
            return _whiteSprite;
        }

        private static Sprite GetCircleSprite()
        {
            if (_circleSprite == null)
            {
                const int sz = 64;
                Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
                float r = sz * 0.5f;
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float dx = x + 0.5f - r;
                        float dy = y + 0.5f - r;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float alpha = Mathf.Clamp01(r - d);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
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
}
