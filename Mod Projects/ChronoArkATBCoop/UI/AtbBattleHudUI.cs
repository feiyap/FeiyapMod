using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.Net;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkATBCoop.UI
{
    /// <summary>
    /// 战斗行动条运行时 UGUI 面板：顶部公用跑道 + 悬停落点预览 + 状态控制栏 + 友方数值条
    /// 复用原版 BattleActWindow.MP 的 TMP 字体，确保简繁中英日韩字形完整清晰
    /// </summary>
    public class AtbBattleHudUI : MonoBehaviour
    {
        public static AtbBattleHudUI Instance { get; private set; }

        private const float TrackWidth = 980f;
        private const float TrackHeight = 14f;

        private BattleSystem _battle;
        private AtbBattleController _ctrl;
        private TMP_FontAsset _gameFont;

        private RectTransform _trackContainer;
        private RectTransform _tokensRoot;
        private TextMeshProUGUI _statusTitle;
        private TextMeshProUGUI _statusSub;
        private TextMeshProUGUI _allySummaryText;
        private Button _delayButton;
        private Button _readyButton;
        private TextMeshProUGUI _readyButtonText;

        private readonly List<GameObject> _pooledTokens = new List<GameObject>();
        private int _usedTokens;

        public static AtbBattleHudUI Attach(BattleSystem battle, AtbBattleController ctrl)
        {
            if (Instance != null)
            {
                Destroy(Instance.gameObject);
            }
            GameObject root = new GameObject("ChronoArkATBCoop_HUD");
            AtbBattleHudUI ui = root.AddComponent<AtbBattleHudUI>();
            ui.Initialize(battle, ctrl);
            return ui;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Initialize(BattleSystem battle, AtbBattleController ctrl)
        {
            Instance = this;
            _battle = battle;
            _ctrl = ctrl;

            if (battle != null && battle.ActWindow != null && battle.ActWindow.MP != null)
            {
                _gameFont = battle.ActWindow.MP.font;
            }

            BuildCanvasHierarchy();
        }

        private void BuildCanvasHierarchy()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            // 顶部总容器
            RectTransform topBar = CreatePanel("TopAtbBar", transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f),
                new Vector2(1380f, 118f), new Color(0.05f, 0.07f, 0.12f, 0.88f));
            AddOutline(topBar.gameObject, new Color(0.78f, 0.65f, 0.42f, 0.55f));

            // 左侧：公用行动条跑道区
            _trackContainer = CreatePanel("TimelineTrackArea", topBar,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(525f, 0f),
                new Vector2(TrackWidth + 40f, 100f), new Color(0.08f, 0.11f, 0.18f, 0.72f));

            // 标题与刻度说明
            CreateTmp("TrackHeader", _trackContainer,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(180f, -12f),
                new Vector2(360f, 22f), "公用行动条跑道  [▲敌方红点  ◆倒计时  ▼友方]", 14f,
                new Color(0.86f, 0.90f, 0.96f, 0.92f), TextAlignmentOptions.Left);

            // 轨道底槽
            RectTransform rail = CreatePanel("TrackRail", _trackContainer,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -2f),
                new Vector2(TrackWidth, TrackHeight), new Color(0.04f, 0.06f, 0.10f, 0.96f));
            AddOutline(rail.gameObject, new Color(0.35f, 0.45f, 0.58f, 0.75f));

            // 刻度线：0 / 250 / 500 / 750 / 1000
            int[] ticks = { 0, 250, 500, 750, 1000 };
            for (int i = 0; i < ticks.Length; i++)
            {
                float ratio = ticks[i] / 1000f;
                float x = (ratio - 0.5f) * TrackWidth;
                bool isEnd = ticks[i] == 1000;
                CreatePanel($"Tick_{ticks[i]}", rail,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f),
                    new Vector2(isEnd ? 4f : 1.5f, isEnd ? 34f : 20f),
                    isEnd ? new Color(0.22f, 0.91f, 1f, 0.95f) : new Color(0.45f, 0.55f, 0.68f, 0.7f));
            }

            // 动态令牌根节点
            GameObject tokensObj = new GameObject("TokensRoot");
            tokensObj.transform.SetParent(_trackContainer, false);
            _tokensRoot = tokensObj.AddComponent<RectTransform>();
            _tokensRoot.anchorMin = new Vector2(0.5f, 0.5f);
            _tokensRoot.anchorMax = new Vector2(0.5f, 0.5f);
            _tokensRoot.sizeDelta = new Vector2(TrackWidth, 96f);
            _tokensRoot.anchoredPosition = new Vector2(0f, -2f);

            // 右侧：停表状态 + 延后待机(-120) + 结束回合就绪按钮
            RectTransform rightPanel = CreatePanel("ControlCluster", topBar,
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-175f, 0f),
                new Vector2(326f, 100f), new Color(0.08f, 0.10f, 0.16f, 0.85f));
            AddOutline(rightPanel.gameObject, new Color(0.22f, 0.91f, 1f, 0.45f));

            _statusTitle = CreateTmp("StatusTitle", rightPanel,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f),
                new Vector2(310f, 24f), "行动条准备中...", 16f,
                new Color(0.22f, 0.91f, 1f, 1f), TextAlignmentOptions.Center);

            _statusSub = CreateTmp("StatusSub", rightPanel,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f),
                new Vector2(310f, 20f), "第 1 大回合", 13f,
                new Color(0.78f, 0.84f, 0.92f, 0.95f), TextAlignmentOptions.Center);

            _delayButton = CreateButton("DelayBtn", rightPanel,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-78f, 22f),
                new Vector2(146f, 32f), "延后待机 (-120)", new Color(0.14f, 0.20f, 0.30f, 0.95f),
                out _);
            _delayButton.onClick.AddListener(() =>
            {
                if (_ctrl != null) _ctrl.RequestDelayCurrentAlly();
            });

            _readyButton = CreateButton("ReadyBtn", rightPanel,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(78f, 22f),
                new Vector2(146f, 32f), "结束回合 (0/4)", new Color(0.52f, 0.25f, 0.08f, 0.95f),
                out _readyButtonText);
            _readyButton.onClick.AddListener(() =>
            {
                if (_ctrl != null) _ctrl.RequestReadyCurrentAlly();
            });

            // 顶部下方紧凑一行：4 角色实时 ATB 与速度速览条 + 联机快捷 Ping 与大厅入口
            RectTransform summaryBar = CreatePanel("AllySummaryBar", transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -138f),
                new Vector2(1380f, 30f), new Color(0.04f, 0.06f, 0.11f, 0.80f));

            _allySummaryText = CreateTmp("AllySummaryText", summaryBar,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(520f, 0f),
                new Vector2(1010f, 24f), string.Empty, 14f,
                new Color(0.88f, 0.92f, 0.98f, 0.95f), TextAlignmentOptions.Left);

            CreateButton("PingManaBtn", summaryBar, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-286f, 0f),
                new Vector2(64f, 24f), "留蓝", new Color(0.12f, 0.22f, 0.36f, 0.92f), out _).onClick.AddListener(() =>
                {
                    if (HostAuthorityRouter.Instance != null) HostAuthorityRouter.Instance.SendQuickPing("请帮我留蓝!");
                });
            CreateButton("PingFocusBtn", summaryBar, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-216f, 0f),
                new Vector2(64f, 24f), "集火", new Color(0.38f, 0.14f, 0.14f, 0.92f), out _).onClick.AddListener(() =>
                {
                    if (HostAuthorityRouter.Instance != null) HostAuthorityRouter.Instance.SendQuickPing("集火当前 Boss!");
                });
            CreateButton("PingHealBtn", summaryBar, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-146f, 0f),
                new Vector2(64f, 24f), "求奶", new Color(0.12f, 0.34f, 0.24f, 0.92f), out _).onClick.AddListener(() =>
                {
                    if (HostAuthorityRouter.Instance != null) HostAuthorityRouter.Instance.SendQuickPing("血线告急，求抬血/解控!");
                });
            CreateButton("OpenLobbyBtn", summaryBar, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-56f, 0f),
                new Vector2(100f, 24f), "联机 (F8)", new Color(0.28f, 0.20f, 0.42f, 0.95f), out _).onClick.AddListener(() =>
                {
                    if (CoopLobbyUI.Instance != null) CoopLobbyUI.Instance.ToggleVisible();
                });
        }

        private void LateUpdate()
        {
            if (_battle == null || _ctrl == null || _battle.BattleEndBool)
            {
                return;
            }

            RefreshStatusPanel();
            RefreshTrackTokens();
            RefreshAllySummary();
        }

        private void RefreshStatusPanel()
        {
            bool canAct = _ctrl.IsLocalPlayersTurn && _battle.ActWindow.On;
            _delayButton.interactable = canAct;
            _readyButton.interactable = canAct;

            int aliveCount = 0;
            int readyCount = 0;
            for (int i = 0; i < _ctrl.Allies.Count; i++)
            {
                if (_ctrl.Allies[i].IsAlive)
                {
                    aliveCount++;
                    if (_ctrl.Allies[i].IsReady) readyCount++;
                }
            }
            _readyButtonText.text = $"结束回合 ({readyCount}/{aliveCount})";

            switch (_ctrl.Phase)
            {
                case AtbPhase.WaitingAllyInput:
                    AtbAllyTrack cur = _ctrl.CurrentActiveTrack;
                    bool stunned = cur != null && cur.Ally != null && cur.Ally.GetStat.Stun;
                    string ownerTag = cur != null ? PartyOwnershipManager.Instance.GetSlotTag(cur.SlotIndex) : string.Empty;
                    string timerStr = (AtbConfig.EnableThinkTimeout || PartyOwnershipManager.Instance.IsCoopSession)
                        ? $" ({Mathf.CeilToInt(Mathf.Max(0f, _ctrl.ThinkTimerRemaining))}s)"
                        : string.Empty;
                    _statusTitle.text = cur != null
                        ? $"⏸ 停表 · {ownerTag} {cur.DisplayName}{(stunned ? " [眩晕]" : "")}{timerStr}"
                        : "⏸ 停表等待操作";
                    _statusTitle.color = cur != null ? AtbConfig.GetSlotColor(cur.SlotIndex) : Color.cyan;
                    if (!canAct && cur != null)
                    {
                        _statusSub.text = $"等待 {ownerTag} 操作中... (单机按 F1~F5 可切换测试视角)";
                    }
                    else
                    {
                        _statusSub.text = stunned
                            ? "普通牌锁定 · 露西牌/交换/延后(-120)可用"
                            : $"第 {_battle.TurnNum} 大回合 · 仅当前角色牌与露西牌可打";
                    }
                    break;

                case AtbPhase.Running:
                    _statusTitle.text = "▶ 行动条推进中...";
                    _statusTitle.color = new Color(0.98f, 0.78f, 0.24f, 1f);
                    _statusSub.text = $"第 {_battle.TurnNum} 大回合";
                    break;

                case AtbPhase.FastForwardTurnEnd:
                    _statusTitle.text = "⏭ 回合末快进结算";
                    _statusTitle.color = new Color(0.98f, 0.57f, 0.24f, 1f);
                    _statusSub.text = "结算剩余倒计时与敌方红点（友方余条冻结保留）";
                    break;

                case AtbPhase.ExecutingAction:
                    _statusTitle.text = "⚔ 技能结算中...";
                    _statusTitle.color = new Color(0.95f, 0.85f, 0.55f, 1f);
                    _statusSub.text = $"第 {_battle.TurnNum} 大回合";
                    break;

                default:
                    _statusTitle.text = "行动条初始化...";
                    _statusTitle.color = Color.gray;
                    _statusSub.text = string.Empty;
                    break;
            }
        }

        private void RefreshTrackTokens()
        {
            _usedTokens = 0;

            // 1. 敌方多动红点（上轨 y = +24）
            for (int i = 0; i < _ctrl.EnemyActions.Count; i++)
            {
                AtbEnemyActionTrack ea = _ctrl.EnemyActions[i];
                if (!ea.IsValid) continue;
                int disp = AtbConfig.ToDisplay(Mathf.RoundToInt(ea.DisplayAtb));
                Color bg = ea.IsBoss ? new Color(0.45f, 0.06f, 0.12f, 0.95f) : new Color(0.32f, 0.06f, 0.10f, 0.92f);
                Color border = ea.IsBoss ? new Color(0.98f, 0.78f, 0.24f, 1f) : new Color(0.97f, 0.44f, 0.44f, 0.95f);
                PlaceToken(ea.DisplayAtb, 24f, $"{ea.Label} {disp}", bg, border, 118f, 24f);
            }

            // 2. 玩家倒计时独立技能节点（中轨 y = 0）
            for (int i = 0; i < _ctrl.Countdowns.Count; i++)
            {
                AtbCountdownTrack cd = _ctrl.Countdowns[i];
                if (!cd.IsValid) continue;
                int rem = Mathf.Max(0, 1000 - AtbConfig.ToDisplay(Mathf.RoundToInt(cd.DisplayAtb)));
                string shortName = cd.SkillName.Length > 4 ? cd.SkillName.Substring(0, 4) : cd.SkillName;
                PlaceToken(cd.DisplayAtb, 0f, $"◆{shortName} -{rem}",
                    new Color(0.35f, 0.12f, 0.03f, 0.96f), new Color(0.98f, 0.57f, 0.24f, 1f), 124f, 24f);
            }

            // 3. 友方角色令牌（下轨 y = -24）
            for (int i = 0; i < _ctrl.Allies.Count; i++)
            {
                AtbAllyTrack al = _ctrl.Allies[i];
                if (!al.IsAlive) continue;
                int disp = AtbConfig.ToDisplay(Mathf.RoundToInt(al.DisplayAtb));
                bool isActive = _ctrl.CurrentActiveTrack == al && _ctrl.Phase == AtbPhase.WaitingAllyInput;
                Color slotColor = AtbConfig.GetSlotColor(al.SlotIndex);
                Color bg = isActive ? new Color(0.08f, 0.22f, 0.32f, 0.98f) : new Color(0.07f, 0.10f, 0.17f, 0.92f);
                string suffix = al.IsReady ? "✓" : (al.Ally.GetStat.Stun ? "晕" : string.Empty);
                PlaceToken(al.DisplayAtb, -24f, $"{al.SlotIndex + 1}P {disp}{suffix}", bg, slotColor, 96f, 24f);
            }

            // 4. 悬停卡牌落点虚影（仅停表态且悬停可打出卡牌时）
            AtbPreviewInfo preview = _ctrl.HoverPreview;
            if (preview.Active && _ctrl.Phase == AtbPhase.WaitingAllyInput)
            {
                int projDisp = AtbConfig.ToDisplay(preview.ProjectedAtb);
                int costDisp = AtbConfig.ToDisplay(preview.AtbCost);
                Color ghostColor = preview.IsLucyCard ? new Color(0.91f, 0.47f, 0.98f, 0.95f) : new Color(0.22f, 0.91f, 1f, 0.95f);
                PlaceToken(preview.ProjectedAtb, -42f, $"落点 {projDisp} (-{costDisp})",
                    new Color(0.05f, 0.08f, 0.16f, 0.94f), ghostColor, 134f, 22f);

                if (preview.HasCountdown)
                {
                    int cdDisp = AtbConfig.ToDisplay(preview.CountdownStartAtb);
                    PlaceToken(preview.CountdownStartAtb, 0f, $"+读条({cdDisp})",
                        new Color(0.32f, 0.10f, 0.02f, 0.85f), new Color(0.98f, 0.65f, 0.30f, 0.95f), 110f, 22f);
                }
            }

            for (int i = _usedTokens; i < _pooledTokens.Count; i++)
            {
                _pooledTokens[i].SetActive(false);
            }
        }

        private void RefreshAllySummary()
        {
            if (_allySummaryText == null)
            {
                return;
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < _ctrl.Allies.Count; i++)
            {
                AtbAllyTrack al = _ctrl.Allies[i];
                if (i > 0) sb.Append("   |   ");
                string hex = ColorUtility.ToHtmlStringRGB(AtbConfig.GetSlotColor(al.SlotIndex));
                int disp = AtbConfig.ToDisplay(Mathf.RoundToInt(al.DisplayAtb));
                string stateTag = !al.IsAlive ? "[阵亡]" : (al.IsReady ? "[已就绪]" : (_ctrl.CurrentActiveTrack == al ? "[行动中]" : string.Empty));
                string ownerTag = PartyOwnershipManager.Instance.GetSlotTag(al.SlotIndex);
                sb.Append($"<color=#{hex}>{ownerTag} {al.DisplayName}</color> {disp}/1000 (速{al.Speed}){stateTag}");
            }
            if (HostAuthorityRouter.Instance != null && HostAuthorityRouter.Instance.ActiveHoverIntents.Count > 0)
            {
                sb.Append("   <color=#fde047>» 意图:");
                foreach (KeyValuePair<int, HoverIntentPayload> kv in HostAuthorityRouter.Instance.ActiveHoverIntents)
                {
                    sb.Append($" [P{kv.Value.PlayerSeat} {kv.Value.HintText}]");
                }
                sb.Append("</color>");
            }
            _allySummaryText.text = sb.ToString();
        }

        private void PlaceToken(float microAtb, float yOffset, string text, Color bg, Color border, float width, float height)
        {
            GameObject tokenObj;
            if (_usedTokens < _pooledTokens.Count)
            {
                tokenObj = _pooledTokens[_usedTokens];
            }
            else
            {
                RectTransform rt = CreatePanel($"Token_{_pooledTokens.Count}", _tokensRoot,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(width, height), bg);
                AddOutline(rt.gameObject, border);
                CreateTmp("Label", rt, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero,
                    new Vector2(width - 4f, height), string.Empty, 13f, Color.white, TextAlignmentOptions.Center);
                tokenObj = rt.gameObject;
                _pooledTokens.Add(tokenObj);
            }

            _usedTokens++;
            tokenObj.SetActive(true);

            RectTransform rect = tokenObj.GetComponent<RectTransform>();
            float ratio = Mathf.Clamp01(microAtb / AtbConfig.MaxAtb);
            rect.anchoredPosition = new Vector2((ratio - 0.5f) * TrackWidth, yOffset);
            rect.sizeDelta = new Vector2(width, height);

            Image img = tokenObj.GetComponent<Image>();
            if (img != null) img.color = bg;

            Outline outline = tokenObj.GetComponent<Outline>();
            if (outline != null) outline.effectColor = border;

            TextMeshProUGUI label = tokenObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.rectTransform.sizeDelta = new Vector2(width - 4f, height);
                label.text = text;
            }
        }

        private RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = obj.AddComponent<Image>();
            img.color = color;
            return rt;
        }

        private void AddOutline(GameObject obj, Color color)
        {
            Outline outline = obj.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private TextMeshProUGUI CreateTmp(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, string content, float fontSize, Color color, TextAlignmentOptions align)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            if (_gameFont != null)
            {
                tmp.font = _gameFont;
            }
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = false;
            return tmp;
        }

        private Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, string label, Color bg, out TextMeshProUGUI tmpOut)
        {
            RectTransform rt = CreatePanel(name, parent, anchorMin, anchorMax, pos, size, bg);
            AddOutline(rt.gameObject, new Color(0.85f, 0.72f, 0.45f, 0.7f));
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = rt.GetComponent<Image>();
            tmpOut = CreateTmp("Text", rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(size.x - 6f, size.y), label, 14f, Color.white, TextAlignmentOptions.Center);
            return btn;
        }
    }
}
