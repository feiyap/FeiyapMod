using System;
using ChronoArkATBCoop.Net;
using ChronoArkATBCoop.UI;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 常驻 DontDestroyOnLoad 运行时宿主：每帧驱动 Steam P2P 收包、大厅心跳、热键(F8)与全链路同步路由
    /// </summary>
    public class CoopRuntimeHost : MonoBehaviour
    {
        public static CoopRuntimeHost Instance { get; private set; }

        public SteamLobbyService Lobby { get; private set; }
        public SteamP2PTransport Transport { get; private set; }
        public HostAuthorityRouter Router { get; private set; }
        public BattleSyncCoordinator BattleSync { get; private set; }
        public OutOfCombatSyncCoordinator FieldSync { get; private set; }
        public CoopLobbyUI LobbyUI { get; private set; }

        private bool _steamServicesBootstrapped;

        public static CoopRuntimeHost EnsureInitialized()
        {
            if (Instance != null)
            {
                return Instance;
            }
            GameObject go = new GameObject("ChronoArkATBCoop_RuntimeHost");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<CoopRuntimeHost>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Lobby = new SteamLobbyService();
            Transport = new SteamP2PTransport(id => Lobby.IsLobbyMember(id));
            Router = new HostAuthorityRouter(Lobby, Transport);
            BattleSync = new BattleSyncCoordinator(Router);
            FieldSync = new OutOfCombatSyncCoordinator(Router);
            LobbyUI = CoopLobbyUI.Attach(this);

            TryBootstrapSteam();
        }

        private void TryBootstrapSteam()
        {
            if (_steamServicesBootstrapped || !SteamManager.Initialized)
            {
                return;
            }
            Lobby.Initialize();
            Transport.Initialize();
            _steamServicesBootstrapped = true;
            Debug.Log("[ChronoArkATBCoop] Steamworks P2P 大厅与传输层已就绪。");
        }

        private void Update()
        {
            if (!_steamServicesBootstrapped && SteamManager.Initialized)
            {
                TryBootstrapSteam();
            }

            if (_steamServicesBootstrapped)
            {
                Transport.PollIncoming();
                Lobby.TickHeartbeatTimeout();
                Router.Tick();
            }

            if (Input.GetKeyDown(KeyCode.F8) && LobbyUI != null)
            {
                LobbyUI.ToggleVisible();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Transport?.Dispose();
                Lobby?.Dispose();
                Instance = null;
            }
        }
    }
}
