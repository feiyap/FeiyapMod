using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BossPhoenix
{
    /// <summary>
    /// 猜图：把技能卡图切成 6x6，先翻 1 块，猜错再翻 1 块。
    /// </summary>
    public class PictureRiddleUI : MonoBehaviour
    {
        public enum Result
        {
            None,
            Won,
            Lost
        }

        private const int Grid = 6;
        private const int TileCount = 36;
        private const int PreviewLimit = 8;
        private const float Gap = 2f;
        private const float MaxBoardW = 920f;
        private const float MaxBoardH = 600f;
        private const float DropdownRowHeight = 36f;
        private const float DropdownRowGap = 2f;
        private const float DropdownPad = 6f;
        private const float DropdownBottom = 84f;

        private static readonly Color ColorTextDark = new Color(0.12f, 0.12f, 0.14f, 1f);
        private static readonly Color ColorJustRevealed = new Color(0.98f, 0.82f, 0.18f, 1f);
        private static readonly Color ColorStripeA = new Color(0.10f, 0.13f, 0.20f, 1f);
        private static readonly Color ColorStripeB = new Color(0.14f, 0.17f, 0.26f, 1f);

        private static PictureRiddleUI instance;
        private static Sprite whiteSprite;
        private static Sprite stripeSprite;
        private static Font cachedFont;

        public static bool IsOpen
        {
            get { return instance != null; }
        }

        public static Result LastResult = Result.None;

        private B_BossPhoenix_P state;
        private BattleChar phoenix;
        private bool casual;
        private string casualImaginedKey = "";
        private string casualImaginedImagePath = "";
        private int casualWrong;
        private bool submitted;
        private bool finished;
        private bool ignoreConfirmKey;
        private bool waitingConfirm;

        private Sprite skillSprite;
        private readonly bool[] revealed = new bool[TileCount];
        private int revealedCount;
        private int lastRevealed = -1;
        private readonly List<string> guessedNames = new List<string>();

        private readonly Image[] cellArts = new Image[TileCount];
        private readonly Image[] cellBorders = new Image[TileCount];
        private readonly Image[] cellStripes = new Image[TileCount];

        private InputField input;
        private Text statusText;
        private Text wrongText;
        private Text pieceText;
        private Text guessLog;
        private Button giveUpButton;
        private Button replayButton;
        private RectTransform dropdownRoot;
        private readonly List<GDESkillData> previewHits = new List<GDESkillData>();
        private readonly List<Image> dropdownRows = new List<Image>();
        private readonly List<Text> dropdownLabels = new List<Text>();
        private int dropdownIndex;

        public static void Open(B_BossPhoenix_P state, BattleChar phoenix)
        {
            Spawn(state, phoenix, false);
        }

        public static void OpenCasual()
        {
            Spawn(null, null, true);
        }

        private static void Spawn(B_BossPhoenix_P state, BattleChar phoenix, bool casual)
        {
            if (instance != null)
            {
                Object.Destroy(instance.gameObject);
                instance = null;
            }
            PhoenixSkillUtil.DestroyExistingRiddleUi("BossPhoenix_PictureRiddleUI");

            LastResult = Result.None;
            GameObject root = new GameObject("BossPhoenix_PictureRiddleUI");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 12000;
            canvas.overrideSorting = true;

            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();

            PlayerStop playerStop = root.AddComponent<PlayerStop>();
            playerStop.Blur = false;
            playerStop.CanStatOpen = false;

            instance = root.AddComponent<PictureRiddleUI>();
            instance.state = state;
            instance.phoenix = phoenix;
            instance.casual = casual;
            if (casual)
            {
                instance.ApplyPictureArt(PhoenixSkillUtil.PickRandomPictureArt());
                instance.casualWrong = 0;
            }
            instance.BuildUI();
            Object.DontDestroyOnLoad(root);
        }

        private void BuildUI()
        {
            this.EnsureImaginedNow();
            this.skillSprite = this.LoadCurrentSprite();
            if (this.skillSprite == null)
            {
                this.ApplyPictureArt(PhoenixSkillUtil.PickRandomPictureArt());
                this.skillSprite = this.LoadCurrentSprite();
            }

            Image overlay = CreateImage(this.transform, "Overlay", new Color(0.07f, 0.09f, 0.14f, 0.94f));
            overlay.raycastTarget = true;
            StretchFull(overlay.rectTransform);

            GameObject header = new GameObject("Header", typeof(RectTransform));
            header.transform.SetParent(this.transform, false);
            RectTransform headerRt = header.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0f, 1f);
            headerRt.anchorMax = new Vector2(0f, 1f);
            headerRt.pivot = new Vector2(0f, 1f);
            headerRt.anchoredPosition = new Vector2(48f, -16f);
            headerRt.sizeDelta = new Vector2(1400f, 44f);
            HorizontalLayoutGroup headerLayout = header.AddComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 14f;
            headerLayout.childAlignment = TextAnchor.MiddleLeft;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = true;
            headerLayout.padding = new RectOffset(0, 160, 0, 0);

            Text title = CreateText(header.transform, "Title", PhoenixLoc.Loc("Picture/UiTitle"), 34, TextAnchor.MiddleLeft);
            title.color = Color.white;
            title.fontStyle = FontStyle.Bold;
            title.horizontalOverflow = HorizontalWrapMode.Overflow;
            ContentSizeFitter titleFit = title.gameObject.AddComponent<ContentSizeFitter>();
            titleFit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            titleFit.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            Text sub = CreateText(header.transform, "Subtitle", PhoenixLoc.Loc("Picture/Subtitle"), 18, TextAnchor.MiddleLeft);
            sub.color = new Color(0.62f, 0.66f, 0.74f, 1f);
            sub.horizontalOverflow = HorizontalWrapMode.Overflow;
            ContentSizeFitter subFit = sub.gameObject.AddComponent<ContentSizeFitter>();
            subFit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            subFit.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            this.wrongText = CreateText(this.transform, "Wrong", "", 20, TextAnchor.MiddleLeft);
            this.wrongText.color = new Color(0.78f, 0.82f, 0.90f, 1f);
            RectTransform wrongRt = this.wrongText.rectTransform;
            wrongRt.anchorMin = new Vector2(0f, 1f);
            wrongRt.anchorMax = new Vector2(0f, 1f);
            wrongRt.pivot = new Vector2(0f, 1f);
            wrongRt.anchoredPosition = new Vector2(48f, -62f);
            wrongRt.sizeDelta = new Vector2(600f, 28f);

            Image pieceBg = CreateImage(this.transform, "PieceBadge", new Color(0.18f, 0.38f, 0.68f, 1f));
            RectTransform pieceBgRt = pieceBg.rectTransform;
            pieceBgRt.anchorMin = new Vector2(1f, 1f);
            pieceBgRt.anchorMax = new Vector2(1f, 1f);
            pieceBgRt.pivot = new Vector2(1f, 1f);
            pieceBgRt.anchoredPosition = new Vector2(-40f, -18f);
            pieceBgRt.sizeDelta = new Vector2(140f, 36f);
            this.pieceText = CreateText(pieceBg.transform, "Label", "", 18, TextAnchor.MiddleCenter);
            StretchFull(this.pieceText.rectTransform);

            this.guessLog = CreateText(this.transform, "GuessLog", "", 18, TextAnchor.UpperLeft);
            this.guessLog.color = new Color(0.85f, 0.88f, 0.94f, 1f);
            this.guessLog.horizontalOverflow = HorizontalWrapMode.Wrap;
            this.guessLog.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform logRt = this.guessLog.rectTransform;
            logRt.anchorMin = new Vector2(0.5f, 1f);
            logRt.anchorMax = new Vector2(0.5f, 1f);
            logRt.pivot = new Vector2(0.5f, 1f);
            logRt.anchoredPosition = new Vector2(0f, -96f);
            logRt.sizeDelta = new Vector2(1100f, 52f);

            this.BuildGrid();
            this.BuildLegend();

            this.statusText = CreateText(this.transform, "Status", PhoenixLoc.Loc("Picture/InputHint"), 20, TextAnchor.MiddleCenter);
            this.statusText.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            RectTransform statusRt = this.statusText.rectTransform;
            statusRt.anchorMin = new Vector2(0.5f, 0f);
            statusRt.anchorMax = new Vector2(0.5f, 0f);
            statusRt.pivot = new Vector2(0.5f, 0f);
            statusRt.anchoredPosition = new Vector2(0f, DropdownBottom);
            statusRt.sizeDelta = new Vector2(1400f, 28f);

            this.BuildDropdown();
            this.input = CreateInput(this.transform, "Input", new Vector2(-60f, 28f), new Vector2(720f, 48f));
            this.input.onValueChanged.AddListener(this.OnInputChanged);
            this.input.onEndEdit.AddListener(this.OnEndEdit);

            Button ok = CreateButton(this.transform, "OkButton", PhoenixLoc.Loc("Riddle/Confirm"), this.OnConfirmClicked);
            RectTransform okRt = ok.GetComponent<RectTransform>();
            okRt.anchorMin = new Vector2(0.5f, 0f);
            okRt.anchorMax = new Vector2(0.5f, 0f);
            okRt.pivot = new Vector2(0.5f, 0f);
            okRt.anchoredPosition = new Vector2(370f, 28f);
            okRt.sizeDelta = new Vector2(140f, 48f);

            this.giveUpButton = CreateButton(this.transform, "GiveUpButton", PhoenixLoc.Loc("Riddle/GiveUp"), this.OnGiveUpClicked);
            Image giveUpImg = this.giveUpButton.GetComponent<Image>();
            if (giveUpImg != null)
            {
                giveUpImg.color = new Color(0.72f, 0.28f, 0.26f, 1f);
            }
            RectTransform giveUpRt = this.giveUpButton.GetComponent<RectTransform>();
            giveUpRt.anchorMin = new Vector2(0.5f, 0f);
            giveUpRt.anchorMax = new Vector2(0.5f, 0f);
            giveUpRt.pivot = new Vector2(0.5f, 0f);
            giveUpRt.anchoredPosition = new Vector2(530f, 28f);
            giveUpRt.sizeDelta = new Vector2(140f, 48f);

            this.replayButton = CreateButton(this.transform, "ReplayButton", PhoenixLoc.Loc("Riddle/Replay"), this.OnReplayClicked);
            RectTransform replayRt = this.replayButton.GetComponent<RectTransform>();
            replayRt.anchorMin = new Vector2(0.5f, 0f);
            replayRt.anchorMax = new Vector2(0.5f, 0f);
            replayRt.pivot = new Vector2(0.5f, 0f);
            replayRt.anchoredPosition = new Vector2(530f, 28f);
            replayRt.sizeDelta = new Vector2(140f, 48f);
            this.replayButton.gameObject.SetActive(false);

            this.RevealRandom();
            this.RefreshHud();
            this.input.ActivateInputField();
            this.input.Select();
        }

        private void GetBoardSize(out float cellW, out float cellH, out float boardW, out float boardH)
        {
            float srcW = 512f;
            float srcH = 512f;
            if (this.skillSprite != null)
            {
                Rect r = this.skillSprite.rect;
                if (r.width > 1f)
                {
                    srcW = r.width;
                }
                if (r.height > 1f)
                {
                    srcH = r.height;
                }
            }
            float scale = Mathf.Min(MaxBoardW / srcW, MaxBoardH / srcH);
            float displayW = srcW * scale;
            float displayH = srcH * scale;
            cellW = displayW / Grid;
            cellH = displayH / Grid;
            boardW = displayW + (Grid - 1) * Gap;
            boardH = displayH + (Grid - 1) * Gap;
        }

        private void BuildGrid()
        {
            float cellW;
            float cellH;
            float boardW;
            float boardH;
            this.GetBoardSize(out cellW, out cellH, out boardW, out boardH);

            GameObject gridGo = new GameObject("Grid", typeof(RectTransform));
            gridGo.transform.SetParent(this.transform, false);
            RectTransform gridRt = gridGo.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.5f, 0.5f);
            gridRt.anchorMax = new Vector2(0.5f, 0.5f);
            gridRt.pivot = new Vector2(0.5f, 0.5f);
            gridRt.anchoredPosition = new Vector2(0f, 18f);
            gridRt.sizeDelta = new Vector2(boardW, boardH);

            float artW = cellW * Grid;
            float artH = cellH * Grid;

            for (int i = 0; i < TileCount; i++)
            {
                int col = i % Grid;
                int row = i / Grid;
                GameObject cell = new GameObject("Cell_" + i, typeof(RectTransform));
                cell.transform.SetParent(gridGo.transform, false);
                RectTransform cellRt = cell.GetComponent<RectTransform>();
                cellRt.anchorMin = new Vector2(0f, 1f);
                cellRt.anchorMax = new Vector2(0f, 1f);
                cellRt.pivot = new Vector2(0f, 1f);
                cellRt.sizeDelta = new Vector2(cellW, cellH);
                cellRt.anchoredPosition = new Vector2(col * (cellW + Gap), -row * (cellH + Gap));

                Image border = CreateImage(cell.transform, "Border", ColorJustRevealed);
                border.gameObject.SetActive(false);
                RectTransform borderRt = border.rectTransform;
                StretchFull(borderRt);
                borderRt.offsetMin = new Vector2(-3f, -3f);
                borderRt.offsetMax = new Vector2(3f, 3f);
                this.cellBorders[i] = border;

                GameObject clipGo = new GameObject("Clip", typeof(RectTransform), typeof(RectMask2D));
                clipGo.transform.SetParent(cell.transform, false);
                StretchFull(clipGo.GetComponent<RectTransform>());

                Image stripe = CreateImage(clipGo.transform, "Stripe", Color.white);
                stripe.sprite = StripeSprite();
                stripe.type = Image.Type.Tiled;
                stripe.raycastTarget = false;
                StretchFull(stripe.rectTransform);
                this.cellStripes[i] = stripe;

                Image art = CreateImage(clipGo.transform, "Art", Color.white);
                art.sprite = this.skillSprite;
                art.preserveAspect = false;
                art.raycastTarget = false;
                art.gameObject.SetActive(false);
                RectTransform artRt = art.rectTransform;
                artRt.anchorMin = new Vector2(0f, 1f);
                artRt.anchorMax = new Vector2(0f, 1f);
                artRt.pivot = new Vector2(0f, 1f);
                artRt.sizeDelta = new Vector2(artW, artH);
                artRt.anchoredPosition = new Vector2(-col * cellW, row * cellH);
                this.cellArts[i] = art;
            }
        }

        private void BuildLegend()
        {
            Image swatch = CreateImage(this.transform, "LegendSwatch", ColorJustRevealed);
            RectTransform swRt = swatch.rectTransform;
            swRt.anchorMin = new Vector2(0f, 0f);
            swRt.anchorMax = new Vector2(0f, 0f);
            swRt.pivot = new Vector2(0f, 0f);
            swRt.anchoredPosition = new Vector2(40f, 28f);
            swRt.sizeDelta = new Vector2(18f, 18f);

            Text legend = CreateText(this.transform, "Legend", PhoenixLoc.Loc("Picture/JustRevealed"), 16, TextAnchor.MiddleLeft);
            legend.color = new Color(0.78f, 0.82f, 0.90f, 1f);
            RectTransform lgRt = legend.rectTransform;
            lgRt.anchorMin = new Vector2(0f, 0f);
            lgRt.anchorMax = new Vector2(0f, 0f);
            lgRt.pivot = new Vector2(0f, 0.5f);
            lgRt.anchoredPosition = new Vector2(66f, 37f);
            lgRt.sizeDelta = new Vector2(240f, 22f);
        }

        private void Update()
        {
            if (this.waitingConfirm)
            {
                if (this.ignoreConfirmKey)
                {
                    if (!Input.GetKey(KeyCode.Return) && !Input.GetKey(KeyCode.KeypadEnter))
                    {
                        this.ignoreConfirmKey = false;
                    }
                    return;
                }
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    this.CloseAfterWait();
                }
                return;
            }
            if (this.finished)
            {
                return;
            }

            if (this.previewHits.Count > 0)
            {
                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    this.dropdownIndex = (this.dropdownIndex - 1 + this.previewHits.Count) % this.previewHits.Count;
                    this.RefreshDropdownHighlight();
                    this.KeepCaret();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    this.dropdownIndex = (this.dropdownIndex + 1) % this.previewHits.Count;
                    this.RefreshDropdownHighlight();
                    this.KeepCaret();
                    return;
                }
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                this.submitted = true;
                if (this.previewHits.Count > 0 && this.dropdownIndex >= 0 && this.dropdownIndex < this.previewHits.Count)
                {
                    this.AcceptGuess(this.previewHits[this.dropdownIndex]);
                }
                else
                {
                    this.TrySubmit(this.input != null ? this.input.text : "");
                }
            }
        }

        private void OnEndEdit(string value)
        {
            if (this.finished)
            {
                return;
            }
            if (this.submitted)
            {
                this.submitted = false;
                return;
            }
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                this.TrySubmit(value);
            }
        }

        private void OnConfirmClicked()
        {
            if (this.waitingConfirm)
            {
                this.CloseAfterWait();
                return;
            }
            if (this.previewHits.Count > 0 && this.dropdownIndex >= 0 && this.dropdownIndex < this.previewHits.Count)
            {
                this.AcceptGuess(this.previewHits[this.dropdownIndex]);
                return;
            }
            this.TrySubmit(this.input != null ? this.input.text : "");
        }

        private void OnReplayClicked()
        {
            if (!this.casual || !this.waitingConfirm)
            {
                return;
            }
            OpenCasual();
        }

        private void OnGiveUpClicked()
        {
            if (this.finished)
            {
                return;
            }
            this.RevealAnswer();
        }

        private void OnInputChanged(string value)
        {
            this.RefreshPreview(value);
        }

        private void KeepCaret()
        {
            if (this.input == null)
            {
                return;
            }
            this.input.caretPosition = this.input.text.Length;
            this.input.selectionAnchorPosition = this.input.caretPosition;
            this.input.selectionFocusPosition = this.input.caretPosition;
        }

        private void BuildDropdown()
        {
            GameObject go = new GameObject("Dropdown", typeof(RectTransform));
            go.transform.SetParent(this.transform, false);
            this.dropdownRoot = go.GetComponent<RectTransform>();
            this.dropdownRoot.anchorMin = new Vector2(0.5f, 0f);
            this.dropdownRoot.anchorMax = new Vector2(0.5f, 0f);
            this.dropdownRoot.pivot = new Vector2(0.5f, 0f);
            this.dropdownRoot.anchoredPosition = new Vector2(-60f, DropdownBottom);
            this.dropdownRoot.sizeDelta = new Vector2(720f, DropdownHeight(PreviewLimit));

            Image bg = go.AddComponent<Image>();
            bg.sprite = WhiteSprite();
            bg.color = new Color(0.08f, 0.10f, 0.14f, 0.96f);
            bg.raycastTarget = true;

            for (int i = 0; i < PreviewLimit; i++)
            {
                int captured = i;
                Image row = CreateImage(go.transform, "Opt_" + i, new Color(0.16f, 0.18f, 0.22f, 1f));
                RectTransform rowRt = row.rectTransform;
                rowRt.anchorMin = new Vector2(0.5f, 1f);
                rowRt.anchorMax = new Vector2(0.5f, 1f);
                rowRt.pivot = new Vector2(0.5f, 1f);
                rowRt.sizeDelta = new Vector2(720f - DropdownPad * 2f, DropdownRowHeight);
                Button btn = row.gameObject.AddComponent<Button>();
                btn.onClick.AddListener(delegate
                {
                    if (captured < this.previewHits.Count)
                    {
                        this.AcceptGuess(this.previewHits[captured]);
                    }
                });
                Text label = CreateText(row.transform, "Label", "", 18, TextAnchor.MiddleLeft);
                label.raycastTarget = false;
                label.color = Color.white;
                StretchFull(label.rectTransform);
                label.rectTransform.offsetMin = new Vector2(12f, 2f);
                label.rectTransform.offsetMax = new Vector2(-8f, -2f);
                this.dropdownRows.Add(row);
                this.dropdownLabels.Add(label);
                row.gameObject.SetActive(false);
            }
            go.SetActive(false);
        }

        private void RefreshPreview(string value)
        {
            this.previewHits.Clear();
            if (string.IsNullOrEmpty(value) || value.Trim().Length == 0)
            {
                this.dropdownRoot.gameObject.SetActive(false);
                this.PlaceStatus(false, 0);
                return;
            }

            List<GDESkillData> hits = PhoenixSkillUtil.SearchPictureSkills(value);
            int shown = Mathf.Min(PreviewLimit, hits.Count);
            for (int i = 0; i < shown; i++)
            {
                this.previewHits.Add(hits[i]);
            }

            if (this.previewHits.Count == 0)
            {
                this.dropdownRoot.gameObject.SetActive(false);
                this.PlaceStatus(false, 0);
                this.statusText.color = new Color(1f, 0.55f, 0.45f, 1f);
                this.statusText.text = PhoenixLoc.Loc("Riddle/NoMatch");
                return;
            }

            this.statusText.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            this.statusText.text = hits.Count > shown
                ? string.Format(PhoenixLoc.Loc("Riddle/MoreMatches"), hits.Count)
                : PhoenixLoc.Loc("Picture/InputHint");

            this.dropdownIndex = 0;
            this.dropdownRoot.sizeDelta = new Vector2(720f, DropdownHeight(this.previewHits.Count));
            this.PlaceStatus(true, this.previewHits.Count);
            this.dropdownRoot.gameObject.SetActive(true);
            for (int i = 0; i < PreviewLimit; i++)
            {
                bool on = i < this.previewHits.Count;
                this.dropdownRows[i].gameObject.SetActive(on);
                if (on)
                {
                    RectTransform rowRt = this.dropdownRows[i].rectTransform;
                    rowRt.anchoredPosition = new Vector2(0f, -DropdownPad - i * (DropdownRowHeight + DropdownRowGap));
                    rowRt.sizeDelta = new Vector2(720f - DropdownPad * 2f, DropdownRowHeight);
                    this.dropdownLabels[i].text = PhoenixSkillUtil.FormatSkillOption(this.previewHits[i]);
                    this.dropdownLabels[i].color = Color.white;
                }
            }
            this.RefreshDropdownHighlight();
        }

        private static float DropdownHeight(int count)
        {
            if (count <= 0)
            {
                return DropdownPad * 2f;
            }
            return DropdownPad * 2f + count * DropdownRowHeight + (count - 1) * DropdownRowGap;
        }

        private void PlaceStatus(bool dropdownOpen, int count)
        {
            if (this.statusText == null)
            {
                return;
            }
            float y = DropdownBottom;
            if (dropdownOpen)
            {
                y = DropdownBottom + DropdownHeight(count) + 8f;
            }
            this.statusText.rectTransform.anchoredPosition = new Vector2(0f, y);
        }

        private void RefreshDropdownHighlight()
        {
            for (int i = 0; i < this.dropdownRows.Count; i++)
            {
                if (!this.dropdownRows[i].gameObject.activeSelf)
                {
                    continue;
                }
                bool selected = i == this.dropdownIndex;
                this.dropdownRows[i].color = selected
                    ? new Color(0.22f, 0.46f, 0.78f, 1f)
                    : new Color(0.16f, 0.18f, 0.22f, 1f);
                this.dropdownLabels[i].color = Color.white;
            }
        }

        private void EnsureImaginedNow()
        {
            if (this.casual)
            {
                if (string.IsNullOrEmpty(this.casualImaginedKey)
                    || string.IsNullOrEmpty(this.casualImaginedImagePath)
                    || PhoenixSkillUtil.TryLoadUsableSprite(this.casualImaginedImagePath) == null)
                {
                    this.ApplyPictureArt(PhoenixSkillUtil.PickRandomPictureArt());
                }
                return;
            }
            if (this.state != null)
            {
                this.state.EnsureImaginedPicture();
            }
        }

        private void ApplyPictureArt(PhoenixSkillUtil.PictureArt art)
        {
            if (art == null)
            {
                return;
            }
            this.CurrentImaginedKey = art.SkillKey;
            this.CurrentImaginedImagePath = art.ImagePath;
        }

        private string CurrentImaginedKey
        {
            get
            {
                if (this.casual)
                {
                    return this.casualImaginedKey;
                }
                return this.state != null ? this.state.ImaginedKey : "";
            }
            set
            {
                if (this.casual)
                {
                    this.casualImaginedKey = value;
                    return;
                }
                if (this.state != null)
                {
                    this.state.ImaginedKey = value;
                }
            }
        }

        private string CurrentImaginedImagePath
        {
            get
            {
                if (this.casual)
                {
                    return this.casualImaginedImagePath;
                }
                return this.state != null ? this.state.ImaginedImagePath : "";
            }
            set
            {
                if (this.casual)
                {
                    this.casualImaginedImagePath = value;
                    return;
                }
                if (this.state != null)
                {
                    this.state.ImaginedImagePath = value;
                }
            }
        }

        private int CurrentWrong
        {
            get
            {
                if (this.casual)
                {
                    return this.casualWrong;
                }
                return this.state != null ? this.state.WrongGuesses : 0;
            }
            set
            {
                if (this.casual)
                {
                    this.casualWrong = value;
                    return;
                }
                if (this.state != null)
                {
                    this.state.WrongGuesses = value;
                }
            }
        }

        private Sprite LoadCurrentSprite()
        {
            Sprite byPath = PhoenixSkillUtil.TryLoadUsableSprite(this.CurrentImaginedImagePath);
            if (byPath != null)
            {
                return byPath;
            }
            return PhoenixSkillUtil.LoadSkillImage(PhoenixSkillUtil.FindSkill(this.CurrentImaginedKey));
        }

        private void TrySubmit(string raw)
        {
            if (this.finished || (!this.casual && this.state == null))
            {
                return;
            }

            List<GDESkillData> hits = PhoenixSkillUtil.SearchPictureSkills(raw);
            if (hits.Count != 1)
            {
                this.statusText.color = new Color(1f, 0.55f, 0.45f, 1f);
                this.statusText.text = hits.Count == 0
                    ? PhoenixLoc.Loc("Riddle/NotExist")
                    : string.Format(PhoenixLoc.Loc("Riddle/NotUnique"), hits.Count);
                if (this.input != null)
                {
                    this.input.ActivateInputField();
                    this.input.Select();
                }
                return;
            }

            this.AcceptGuess(hits[0]);
        }

        private void AcceptGuess(GDESkillData guess)
        {
            this.EnsureImaginedNow();
            GDESkillData target = PhoenixSkillUtil.FindSkill(this.CurrentImaginedKey);
            if (target == null)
            {
                this.statusText.text = PhoenixLoc.Loc("Riddle/NotExist");
                return;
            }

            if (PhoenixSkillUtil.GetSkillKey(guess) == this.CurrentImaginedKey)
            {
                this.RevealAll();
                this.RecordGuess(guess, true);
                this.WaitForConfirm();
                return;
            }

            this.CurrentWrong = this.CurrentWrong + 1;
            if (!this.casual)
            {
                this.DealWrongPain(this.CurrentWrong);
            }
            this.RecordGuess(guess, false);
            this.RevealRandom();
            this.RefreshHud();
            this.statusText.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            this.statusText.text = string.Format(PhoenixLoc.Loc("Picture/WrongCount"), this.CurrentWrong, PhoenixSkillUtil.MaxPictureGuess);

            if (this.input != null)
            {
                this.input.text = "";
                this.input.ActivateInputField();
                this.input.Select();
            }
            this.dropdownRoot.gameObject.SetActive(false);
            this.previewHits.Clear();

            if (this.CurrentWrong >= PhoenixSkillUtil.MaxPictureGuess)
            {
                if (this.casual)
                {
                    this.RevealAnswer();
                    return;
                }
                this.Finish(Result.Lost);
            }
        }

        private void RecordGuess(GDESkillData guess, bool correct)
        {
            string name = PhoenixSkillUtil.GetSkillName(guess);
            if (string.IsNullOrEmpty(name))
            {
                name = PhoenixSkillUtil.GetSkillKey(guess);
            }
            if (correct)
            {
                name = name + " ✓";
            }
            this.guessedNames.Add(name);
            this.RefreshGuessLog();
        }

        private void RefreshGuessLog()
        {
            if (this.guessLog == null)
            {
                return;
            }
            if (this.guessedNames.Count == 0)
            {
                this.guessLog.text = "";
                return;
            }
            this.guessLog.text = PhoenixLoc.Loc("Picture/Guessed") + "  " + string.Join("  ·  ", this.guessedNames.ToArray());
        }

        private void RevealRandom()
        {
            List<int> hidden = new List<int>();
            for (int i = 0; i < TileCount; i++)
            {
                if (!this.revealed[i])
                {
                    hidden.Add(i);
                }
            }
            if (hidden.Count == 0)
            {
                return;
            }
            int pick = hidden[Random.Range(0, hidden.Count)];
            this.SetRevealed(pick, true);
        }

        private void RevealAll()
        {
            for (int i = 0; i < TileCount; i++)
            {
                this.SetRevealed(i, i == this.lastRevealed);
            }
            this.RefreshHud();
        }

        private void SetRevealed(int index, bool highlight)
        {
            if (index < 0 || index >= TileCount)
            {
                return;
            }
            if (!this.revealed[index])
            {
                this.revealed[index] = true;
                this.revealedCount++;
            }
            if (this.cellArts[index] != null)
            {
                this.cellArts[index].gameObject.SetActive(true);
            }
            if (this.cellStripes[index] != null)
            {
                this.cellStripes[index].gameObject.SetActive(false);
            }
            if (highlight)
            {
                if (this.lastRevealed >= 0 && this.lastRevealed < TileCount && this.cellBorders[this.lastRevealed] != null)
                {
                    this.cellBorders[this.lastRevealed].gameObject.SetActive(false);
                }
                this.lastRevealed = index;
            }
            if (this.cellBorders[index] != null)
            {
                this.cellBorders[index].gameObject.SetActive(highlight);
            }
        }

        private void RefreshHud()
        {
            if (this.wrongText != null)
            {
                this.wrongText.text = string.Format(PhoenixLoc.Loc("Picture/WrongCount"), this.CurrentWrong, PhoenixSkillUtil.MaxPictureGuess);
            }
            if (this.pieceText != null)
            {
                this.pieceText.text = string.Format(PhoenixLoc.Loc("Picture/PieceCount"), this.revealedCount, TileCount);
            }
        }

        private void DealWrongPain(int amount)
        {
            if (this.casual || BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            List<BattleChar> alives = new List<BattleChar>(BattleSystem.instance.AllyTeam.AliveChars);
            for (int i = 0; i < alives.Count; i++)
            {
                alives[i].Damage(this.phoenix, amount, false, true, false, 0, false, false, false);
            }
        }

        private void RevealAnswer()
        {
            this.EnsureImaginedNow();
            this.RevealAll();
            GDESkillData target = PhoenixSkillUtil.FindSkill(this.CurrentImaginedKey);
            if (target != null)
            {
                this.statusText.color = new Color(1f, 0.78f, 0.35f, 1f);
                this.statusText.text = string.Format(PhoenixLoc.Loc("Riddle/GiveUpReveal"), PhoenixSkillUtil.FormatSkillOption(target));
            }
            else
            {
                this.statusText.color = new Color(1f, 0.78f, 0.35f, 1f);
                this.statusText.text = PhoenixLoc.Loc("Riddle/GiveUpRevealEmpty");
            }
            this.finished = true;
            this.waitingConfirm = true;
            this.ignoreConfirmKey = true;
            LastResult = Result.Lost;
            this.LockInput();
            if (this.casual && this.replayButton != null)
            {
                this.replayButton.gameObject.SetActive(true);
            }
        }

        private void CloseAfterWait()
        {
            if (!this.waitingConfirm)
            {
                return;
            }
            this.waitingConfirm = false;
            if (!this.casual && LastResult == Result.Lost && this.state != null && this.state.RegisterRiddleLoss())
            {
                this.EndBattleNow();
            }
            this.CloseSelf();
        }

        private void WaitForConfirm()
        {
            this.finished = true;
            this.waitingConfirm = true;
            this.ignoreConfirmKey = true;
            LastResult = Result.Won;
            this.LockInput();
            if (this.statusText != null)
            {
                this.statusText.color = new Color(0.55f, 0.92f, 0.58f, 1f);
                this.statusText.text = PhoenixLoc.Loc("Riddle/WonHint");
            }
            if (this.casual && this.replayButton != null)
            {
                this.replayButton.gameObject.SetActive(true);
            }
        }

        private void Finish(Result result)
        {
            this.finished = true;
            LastResult = result;
            this.LockInput();
            if (result == Result.Lost && !this.casual && this.state != null && this.state.RegisterRiddleLoss())
            {
                this.EndBattleNow();
            }
            this.Invoke("CloseSelf", 0.45f);
        }

        private void LockInput()
        {
            if (this.input != null)
            {
                this.input.interactable = false;
            }
            if (this.giveUpButton != null)
            {
                this.giveUpButton.gameObject.SetActive(false);
            }
            if (this.dropdownRoot != null)
            {
                this.dropdownRoot.gameObject.SetActive(false);
            }
            this.previewHits.Clear();
        }

        private void EndBattleNow()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            List<BattleChar> alives = new List<BattleChar>(BattleSystem.instance.AllyTeam.AliveChars);
            for (int i = 0; i < alives.Count; i++)
            {
                alives[i].HP = 0;
                alives[i].Dead();
            }
        }

        private void CloseSelf()
        {
            if (instance == this)
            {
                instance = null;
            }
            Object.Destroy(this.gameObject);
        }

        private static InputField CreateInput(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            Image bg = CreateImage(parent, name, new Color(0.95f, 0.95f, 0.96f, 1f));
            RectTransform rt = bg.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Text text = CreateText(bg.transform, "Text", "", 22, TextAnchor.MiddleLeft);
            text.color = ColorTextDark;
            text.supportRichText = false;
            RectTransform textRt = text.rectTransform;
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(12f, 4f);
            textRt.offsetMax = new Vector2(-12f, -4f);

            Text placeholder = CreateText(bg.transform, "Placeholder", PhoenixLoc.Loc("Riddle/Placeholder"), 20, TextAnchor.MiddleLeft);
            placeholder.color = new Color(0.5f, 0.5f, 0.52f, 0.85f);
            placeholder.fontStyle = FontStyle.Italic;
            RectTransform phRt = placeholder.rectTransform;
            phRt.anchorMin = Vector2.zero;
            phRt.anchorMax = Vector2.one;
            phRt.offsetMin = new Vector2(12f, 4f);
            phRt.offsetMax = new Vector2(-12f, -4f);

            InputField field = bg.gameObject.AddComponent<InputField>();
            field.textComponent = text;
            field.placeholder = placeholder;
            field.lineType = InputField.LineType.SingleLine;
            field.characterLimit = 80;
            return field;
        }

        private static Image CreateImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = WhiteSprite();
            img.color = color;
            return img;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = align;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.font = ResolveFont(fontSize);
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, UnityEngine.Events.UnityAction onClick)
        {
            Image bg = CreateImage(parent, name, new Color(0.25f, 0.52f, 0.78f, 1f));
            Button btn = bg.gameObject.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.highlightedColor = new Color(0.35f, 0.62f, 0.88f, 1f);
            colors.pressedColor = new Color(0.18f, 0.40f, 0.62f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(onClick);

            Text text = CreateText(bg.transform, "Label", label, 22, TextAnchor.MiddleCenter);
            StretchFull(text.rectTransform);
            return btn;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Sprite WhiteSprite()
        {
            if (whiteSprite != null)
            {
                return whiteSprite;
            }
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            return whiteSprite;
        }

        private static Sprite StripeSprite()
        {
            if (stripeSprite != null)
            {
                return stripeSprite;
            }
            int n = 16;
            Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Point;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    bool stripe = ((x + y) / 4) % 2 == 0;
                    tex.SetPixel(x, y, stripe ? ColorStripeA : ColorStripeB);
                }
            }
            tex.Apply();
            stripeSprite = Sprite.Create(tex, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), n);
            return stripeSprite;
        }

        private static Font ResolveFont(int fontSize)
        {
            if (cachedFont != null)
            {
                return cachedFont;
            }
            Text existing = Object.FindObjectOfType<Text>();
            if (existing != null && existing.font != null)
            {
                cachedFont = existing.font;
                return cachedFont;
            }
            cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            if (cachedFont == null)
            {
                cachedFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, fontSize);
            }
            return cachedFont;
        }
    }
}
