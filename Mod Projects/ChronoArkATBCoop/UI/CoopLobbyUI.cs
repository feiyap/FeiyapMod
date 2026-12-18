using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.Net;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkATBCoop.UI
{
    /// <summary>
    /// 全局 Steam 联机大厅、4人角色归属/站位编排、以及顶部实时播报条（按 F8 随时开关）
    /// </summary>
    public class CoopLobbyUI : MonoBehaviour
    {
        public static CoopLobbyUI Instance { get; private set; }

        private CoopRuntimeHost _host;
        private GameObject _modalRoot;
        private TextMeshProUGUI _statusText;
        private TextMeshProUGUI _membersText;
        private readonly TextMeshProUGUI[] _slotTexts = new TextMeshProUGUI[4];
        private readonly Button[] _assignBtns = new Button[4];
        private readonly Button[] _moveUpBtns = new Button[4];

        // 全局轻播报条（购买播报、队友 Ping、掉线/重连提示）
        private GameObject _toastObj;
        private TextMeshProUGUI _toastText;
        private float _toastTimer;

        private TMP_FontAsset _font;
        private bool _visible;

        public static CoopLobbyUI Attach(CoopRuntimeHost host)
        {
            GameObject go = new GameObject("ChronoArkATBCoop_LobbyUI");
            DontDestroyOnLoad(go);
            CoopLobbyUI ui = go.AddComponent<CoopLobbyUI>();
            ui.Initialize(host);
            return ui;
        }

        private void Initialize(CoopRuntimeHost host)
        {
            Instance = this;
            _host = host;

            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 120;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();
            TryResolveFont();
            BuildToastBanner();
            BuildLobbyModal();

            _modalRoot.SetActive(false);

            if (_host.Lobby != null)
            {
                _host.Lobby.OnLobbyUpdated += RefreshUI;
            }
            PartyOwnershipManager.Instance.OnOwnershipChanged += RefreshUI;
        }

        private void OnDestroy()
        {
            if (_host != null && _host.Lobby != null)
            {
                _host.Lobby.OnLobbyUpdated -= RefreshUI;
            }
            PartyOwnershipManager.Instance.OnOwnershipChanged -= RefreshUI;
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastObj != null)
                {
                    _toastObj.SetActive(false);
                }
            }

            if (_host != null && _host.Router != null && _host.Router.PendingPings.Count > 0)
            {
                QuickPingPayload ping = _host.Router.PendingPings.Dequeue();
                ShowToast($"[P{ping.PlayerSeat} {ping.PlayerName}] 标记：{ping.Text}", 4f);
            }
        }

        public void ToggleVisible()
        {
            TryResolveFont();
            _visible = !_visible;
            if (_modalRoot != null)
            {
                _modalRoot.SetActive(_visible);
            }
            if (_visible)
            {
                RefreshUI();
            }
        }

        public void ShowToast(string message, float duration = 3.5f)
        {
            TryResolveFont();
            if (_toastObj == null || _toastText == null) return;
            _toastText.text = message;
            _toastObj.SetActive(true);
            _toastTimer = duration;
        }

        private void TryResolveFont()
        {
            if (_font != null) return;
            if (BattleSystem.instance != null && BattleSystem.instance.ActWindow != null && BattleSystem.instance.ActWindow.MP != null)
            {
                _font = BattleSystem.instance.ActWindow.MP.font;
            }
            else
            {
                TMP_Text anyTmp = FindObjectOfType<TMP_Text>();
                if (anyTmp != null) _font = anyTmp.font;
            }
            if (_font != null)
            {
                TMP_Text[] tmps = GetComponentsInChildren<TMP_Text>(true);
                for (int i = 0; i < tmps.Length; i++)
                {
                    tmps[i].font = _font;
                }
            }
        }

        private void BuildToastBanner()
        {
            RectTransform rt = CreatePanel("CoopToastBanner", transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -174f),
                new Vector2(680f, 34f), new Color(0.06f, 0.10f, 0.18f, 0.92f));
            AddOutline(rt.gameObject, new Color(0.22f, 0.91f, 1f, 0.8f));
            _toastText = CreateTmp("ToastText", rt, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero,
                new Vector2(650f, 28f), string.Empty, 15f, new Color(0.92f, 0.97f, 1f, 1f), TextAlignmentOptions.Center);
            _toastObj = rt.gameObject;
            _toastObj.SetActive(false);
        }

        private void BuildLobbyModal()
        {
            RectTransform panel = CreatePanel("CoopLobbyModal", transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(760f, 520f), new Color(0.06f, 0.08f, 0.14f, 0.96f));
            AddOutline(panel.gameObject, new Color(0.78f, 0.65f, 0.42f, 0.85f));
            _modalRoot = panel.gameObject;

            CreateTmp("Title", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -26f),
                new Vector2(700f, 30f), "《超时空方舟》行动条 Steam 联机大厅 (F8 开关)", 20f,
                new Color(0.98f, 0.88f, 0.55f, 1f), TextAlignmentOptions.Center);

            _statusText = CreateTmp("Status", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f),
                new Vector2(700f, 24f), "正在读取 Steam 状态...", 15f,
                new Color(0.22f, 0.91f, 1f, 1f), TextAlignmentOptions.Center);

            // 房间操作按钮排
            CreateButton("BtnCreate", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-240f, -106f),
                new Vector2(150f, 36f), "创建好友房间", new Color(0.12f, 0.34f, 0.45f, 1f),
                () => _host.Lobby.CreateLobby());

            CreateButton("BtnInvite", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-80f, -106f),
                new Vector2(150f, 36f), "邀请 Steam 好友", new Color(0.14f, 0.38f, 0.28f, 1f),
                () => _host.Lobby.InviteFriends());

            CreateButton("BtnSync", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(80f, -106f),
                new Vector2(150f, 36f), "同步存档/重连", new Color(0.36f, 0.22f, 0.48f, 1f),
                () =>
                {
                    if (_host.Router.IsHost)
                    {
                        _host.Router.BroadcastLobbyState();
                        CoopSaveSyncService.BroadcastHostFullSnapshot(CSteamID.Nil);
                        ShowToast("房主已向全队推送当前存档与归属快照");
                    }
                    else
                    {
                        _host.Router.RequestResyncFromHost();
                        ShowToast("已向房主请求最新同步快照...");
                    }
                });

            CreateButton("BtnLeave", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(240f, -106f),
                new Vector2(150f, 36f), "离开房间", new Color(0.45f, 0.14f, 0.16f, 1f),
                () => _host.Lobby.LeaveLobby());

            // 成员列表
            RectTransform memBox = CreatePanel("MembersBox", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -162f), new Vector2(700f, 52f), new Color(0.09f, 0.12f, 0.20f, 0.9f));
            _membersText = CreateTmp("MembersText", memBox, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero,
                new Vector2(676f, 44f), "房间成员：单机模式", 14f, new Color(0.86f, 0.90f, 0.96f, 1f), TextAlignmentOptions.Left);

            // 1~4 号位归属与站位排布
            CreateTmp("SlotsHeader", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -210f),
                new Vector2(700f, 24f), "1~4 号位角色归属与同帧撞线优先级（1号位 > 2号位 > 3号位 > 4号位）", 14f,
                new Color(0.95f, 0.85f, 0.60f, 1f), TextAlignmentOptions.Left);

            for (int i = 0; i < 4; i++)
            {
                int slotIdx = i;
                float y = -252f - i * 54f;
                RectTransform row = CreatePanel($"SlotRow_{i}", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, y), new Vector2(700f, 44f), new Color(0.08f, 0.11f, 0.18f, 0.92f));
                AddOutline(row.gameObject, AtbConfig.GetSlotColor(i));

                _slotTexts[i] = CreateTmp($"SlotLabel_{i}", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                    new Vector2(215f, 0f), new Vector2(410f, 36f), string.Empty, 15f, Color.white, TextAlignmentOptions.Left);

                _assignBtns[i] = CreateButton($"AssignBtn_{i}", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                    new Vector2(-170f, 0f), new Vector2(140f, 30f), "切换归属玩家", new Color(0.16f, 0.24f, 0.36f, 1f),
                    () => CycleSlotOwner(slotIdx));

                _moveUpBtns[i] = CreateButton($"UpBtn_{i}", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                    new Vector2(-50f, 0f), new Vector2(82f, 30f), i == 0 ? "1号位" : "↑ 上移", new Color(0.24f, 0.20f, 0.34f, 1f),
                    () =>
                    {
                        if (slotIdx > 0 && PartyOwnershipManager.Instance.SwapPartySlots(slotIdx, slotIdx - 1))
                        {
                            _host.Router.BroadcastLobbyState();
                            RefreshUI();
                        }
                    });
            }

            CreateTmp("FooterHint", panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f),
                new Vector2(700f, 24f), "快捷键：F8 开关大厅 | 单机测试按 F1~F4 模拟各玩家视角，F5 恢复全控", 13f,
                new Color(0.65f, 0.72f, 0.82f, 1f), TextAlignmentOptions.Center);
        }

        private void CycleSlotOwner(int slotIdx)
        {
            if (!_host.Lobby.InLobby || !_host.Lobby.IsLocalHost || _host.Lobby.Members.Count == 0)
            {
                return;
            }
            List<LobbyMemberInfo> members = _host.Lobby.Members;
            ulong curOwner = PartyOwnershipManager.Instance.Slots[slotIdx].OwnerSteamId;
            int idx = 0;
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].SteamId.m_SteamID == curOwner)
                {
                    idx = (i + 1) % members.Count;
                    break;
                }
            }
            LobbyMemberInfo next = members[idx];
            PartyOwnershipManager.Instance.AssignSlotOwner(slotIdx, next.SteamId.m_SteamID, idx + 1, next.PersonaName);
            _host.Router.BroadcastLobbyState();
            RefreshUI();
        }

        public void RefreshUI()
        {
            if (_statusText == null || _host == null || _host.Lobby == null) return;

            _statusText.text = _host.Lobby.StatusMessage;

            if (_host.Lobby.InLobby)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder("房间成员：");
                for (int i = 0; i < _host.Lobby.Members.Count; i++)
                {
                    LobbyMemberInfo m = _host.Lobby.Members[i];
                    if (i > 0) sb.Append("  |  ");
                    sb.Append($"P{i + 1} {m.PersonaName}{(m.IsHost ? "(房主)" : "")}{(m.IsDisconnected ? "[掉线]" : "")}");
                }
                _membersText.text = sb.ToString();
            }
            else
            {
                _membersText.text = "房间成员：单机模式（点击上方「创建好友房间」即可通过 Steam 邀请 1~3 位好友联机）";
            }

            bool canEdit = !_host.Lobby.InLobby || _host.Lobby.IsLocalHost;
            for (int i = 0; i < 4; i++)
            {
                string charName = "未选角";
                if (PlayData.TSavedata != null && PlayData.TSavedata.Party != null && i < PlayData.TSavedata.Party.Count)
                {
                    charName = PlayData.TSavedata.Party[i].Name;
                }
                string ownerTag = PartyOwnershipManager.Instance.GetSlotTag(i);
                _slotTexts[i].text = $"{i + 1}号位  [{charName}]  —  归属：{ownerTag}";
                _assignBtns[i].interactable = _host.Lobby.InLobby && _host.Lobby.IsLocalHost && _host.Lobby.Members.Count > 1;
                _moveUpBtns[i].interactable = canEdit && i > 0;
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
            obj.AddComponent<Image>().color = color;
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
            if (_font != null) tmp.font = _font;
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, string label, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            RectTransform rt = CreatePanel(name, parent, anchorMin, anchorMax, pos, size, bg);
            AddOutline(rt.gameObject, new Color(0.85f, 0.72f, 0.45f, 0.7f));
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = rt.GetComponent<Image>();
            CreateTmp("Text", rt, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero,
                new Vector2(size.x - 6f, size.y), label, 14f, Color.white, TextAlignmentOptions.Center);
            btn.onClick.AddListener(onClick);
            return btn;
        }
    }
}
