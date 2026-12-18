using System;
using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    public class LobbyMemberInfo
    {
        public CSteamID SteamId;
        public string PersonaName;
        public bool IsHost;
        public float LastHeartbeatTime;
        public bool IsDisconnected;
    }

    /// <summary>
    /// 基于 Steamworks.SteamMatchmaking 的 1~4 人联机大厅生命周期管理（建房/邀请/加入/掉线检测与重连）
    /// </summary>
    public class SteamLobbyService : IDisposable
    {
        public const string LobbyMetaModKey = "chronoark_atb_coop_mod";
        public const string LobbyMetaVersionKey = "chronoark_atb_coop_ver";
        public const string CurrentModVersion = "0.1.0";
        private const float HeartbeatTimeoutSeconds = 12f;

        public CSteamID CurrentLobbyId { get; private set; } = CSteamID.Nil;
        public CSteamID HostSteamId { get; private set; } = CSteamID.Nil;
        public bool InLobby => CurrentLobbyId.IsValid();
        public bool IsLocalHost => InLobby && SteamManager.Initialized && HostSteamId == SteamUser.GetSteamID();
        public string StatusMessage { get; private set; } = "未加入联机房间（当前单机模式）";

        public readonly List<LobbyMemberInfo> Members = new List<LobbyMemberInfo>();

        public event Action OnLobbyUpdated;
        public event Action<CSteamID> OnMemberJoined;
        public event Action<CSteamID> OnMemberDisconnected;

        private CallResult<LobbyCreated_t> _crLobbyCreated;
        private CallResult<LobbyEnter_t> _crLobbyEnter;
        private Callback<GameLobbyJoinRequested_t> _cbJoinRequested;
        private Callback<LobbyChatUpdate_t> _cbChatUpdate;
        private Callback<LobbyDataUpdate_t> _cbDataUpdate;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized || !SteamManager.Initialized)
            {
                return;
            }

            CSteamID me = SteamUser.GetSteamID();
            string myName = SteamFriends.GetPersonaName();
            PartyOwnershipManager.Instance.SetLocalIdentity(me.m_SteamID, myName);

            _crLobbyCreated = CallResult<LobbyCreated_t>.Create(HandleLobbyCreated);
            _crLobbyEnter = CallResult<LobbyEnter_t>.Create(HandleLobbyEnter);
            _cbJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(HandleJoinRequested);
            _cbChatUpdate = Callback<LobbyChatUpdate_t>.Create(HandleLobbyChatUpdate);
            _cbDataUpdate = Callback<LobbyDataUpdate_t>.Create(HandleLobbyDataUpdate);
            _initialized = true;
            StatusMessage = $"Steam 已就绪 ({myName}) · 未在房间中";
        }

        public void CreateLobby(ELobbyType lobbyType = ELobbyType.k_ELobbyTypeFriendsOnly)
        {
            if (!_initialized || !SteamManager.Initialized)
            {
                StatusMessage = "Steam 未初始化，无法创建房间";
                return;
            }
            if (InLobby)
            {
                LeaveLobby();
            }

            StatusMessage = "正在创建 4 人 Steam 联机房间...";
            SteamAPICall_t call = SteamMatchmaking.CreateLobby(lobbyType, 4);
            _crLobbyCreated.Set(call);
            OnLobbyUpdated?.Invoke();
        }

        public void JoinLobby(CSteamID lobbyId)
        {
            if (!_initialized || !SteamManager.Initialized || !lobbyId.IsValid())
            {
                return;
            }
            if (InLobby && CurrentLobbyId == lobbyId)
            {
                return;
            }
            if (InLobby)
            {
                LeaveLobby();
            }

            StatusMessage = "正在加入好友的 Steam 联机房间...";
            SteamAPICall_t call = SteamMatchmaking.JoinLobby(lobbyId);
            _crLobbyEnter.Set(call);
            OnLobbyUpdated?.Invoke();
        }

        public void InviteFriends()
        {
            if (!InLobby || !SteamManager.Initialized)
            {
                StatusMessage = "请先创建或加入一个房间后再邀请好友";
                return;
            }
            SteamFriends.ActivateGameOverlayInviteDialog(CurrentLobbyId);
        }

        public void LeaveLobby()
        {
            if (InLobby && SteamManager.Initialized)
            {
                SteamMatchmaking.LeaveLobby(CurrentLobbyId);
            }
            CurrentLobbyId = CSteamID.Nil;
            HostSteamId = CSteamID.Nil;
            Members.Clear();
            PartyOwnershipManager.Instance.ResetToSolo();
            StatusMessage = "已离开房间（恢复单机模式）";
            OnLobbyUpdated?.Invoke();
        }

        public bool IsLobbyMember(CSteamID id)
        {
            if (!InLobby || !id.IsValid())
            {
                return false;
            }
            for (int i = 0; i < Members.Count; i++)
            {
                if (Members[i].SteamId == id)
                {
                    return true;
                }
            }
            // 兜底直接查询 Steam 大厅成员列表（防成员加入瞬间回调时序差）
            int count = SteamMatchmaking.GetNumLobbyMembers(CurrentLobbyId);
            for (int i = 0; i < count; i++)
            {
                if (SteamMatchmaking.GetLobbyMemberByIndex(CurrentLobbyId, i) == id)
                {
                    return true;
                }
            }
            return false;
        }

        public List<CSteamID> GetRemotePeers()
        {
            List<CSteamID> peers = new List<CSteamID>();
            if (!InLobby || !SteamManager.Initialized)
            {
                return peers;
            }
            ulong me = SteamUser.GetSteamID().m_SteamID;
            for (int i = 0; i < Members.Count; i++)
            {
                if (Members[i].SteamId.m_SteamID != me && !Members[i].IsDisconnected)
                {
                    peers.Add(Members[i].SteamId);
                }
            }
            return peers;
        }

        public void RecordHeartbeat(CSteamID sender)
        {
            for (int i = 0; i < Members.Count; i++)
            {
                if (Members[i].SteamId == sender)
                {
                    Members[i].LastHeartbeatTime = Time.realtimeSinceStartup;
                    if (Members[i].IsDisconnected)
                    {
                        Members[i].IsDisconnected = false;
                        PartyOwnershipManager.Instance.SetMemberDisconnected(sender.m_SteamID, false);
                        OnLobbyUpdated?.Invoke();
                    }
                    return;
                }
            }
        }

        public void TickHeartbeatTimeout()
        {
            if (!InLobby || !IsLocalHost || !SteamManager.Initialized)
            {
                return;
            }
            ulong me = SteamUser.GetSteamID().m_SteamID;
            float now = Time.realtimeSinceStartup;
            for (int i = 0; i < Members.Count; i++)
            {
                LobbyMemberInfo m = Members[i];
                if (m.SteamId.m_SteamID == me || m.IsDisconnected) continue;
                if (m.LastHeartbeatTime > 0f && now - m.LastHeartbeatTime > HeartbeatTimeoutSeconds)
                {
                    m.IsDisconnected = true;
                    PartyOwnershipManager.Instance.SetMemberDisconnected(m.SteamId.m_SteamID, true);
                    StatusMessage = $"队友 {m.PersonaName} 心跳超时，已由房主临时接管其角色";
                    OnMemberDisconnected?.Invoke(m.SteamId);
                    OnLobbyUpdated?.Invoke();
                }
            }
        }

        private void HandleLobbyCreated(LobbyCreated_t result, bool ioFailure)
        {
            if (ioFailure || result.m_eResult != EResult.k_EResultOK)
            {
                StatusMessage = $"创建 Steam 房间失败: {result.m_eResult}";
                OnLobbyUpdated?.Invoke();
                return;
            }

            CurrentLobbyId = new CSteamID(result.m_ulSteamIDLobby);
            HostSteamId = SteamUser.GetSteamID();
            SteamMatchmaking.SetLobbyData(CurrentLobbyId, LobbyMetaModKey, "ChronoArkATBCoop");
            SteamMatchmaking.SetLobbyData(CurrentLobbyId, LobbyMetaVersionKey, CurrentModVersion);

            RefreshMembers(reallocateSlots: true);
            StatusMessage = $"已创建房间 ({Members.Count}/4) · 点击「邀请好友」拉入队友";
            OnLobbyUpdated?.Invoke();
        }

        private void HandleLobbyEnter(LobbyEnter_t result, bool ioFailure)
        {
            if (ioFailure)
            {
                StatusMessage = "加入 Steam 房间时发生 IO 错误";
                OnLobbyUpdated?.Invoke();
                return;
            }

            CurrentLobbyId = new CSteamID(result.m_ulSteamIDLobby);
            HostSteamId = SteamMatchmaking.GetLobbyOwner(CurrentLobbyId);
            string ver = SteamMatchmaking.GetLobbyData(CurrentLobbyId, LobbyMetaVersionKey);
            if (!string.IsNullOrEmpty(ver) && ver != CurrentModVersion)
            {
                Debug.LogWarning($"[ChronoArkATBCoop] 房间模组版本差异: 房主={ver}, 本地={CurrentModVersion}");
            }

            RefreshMembers(reallocateSlots: IsLocalHost);
            StatusMessage = IsLocalHost
                ? $"房主就绪 ({Members.Count}/4)"
                : $"已加入好友房间 ({Members.Count}/4) · 等待房主同步";
            OnLobbyUpdated?.Invoke();
        }

        private void HandleJoinRequested(GameLobbyJoinRequested_t req)
        {
            Debug.Log($"[ChronoArkATBCoop] 收到 Steam 好友房间邀请: {req.m_steamIDLobby}");
            JoinLobby(req.m_steamIDLobby);
        }

        private void HandleLobbyChatUpdate(LobbyChatUpdate_t update)
        {
            if (!InLobby || update.m_ulSteamIDLobby != CurrentLobbyId.m_SteamID)
            {
                return;
            }

            CSteamID changedUser = new CSteamID(update.m_ulSteamIDUserChanged);
            EChatMemberStateChange flags = (EChatMemberStateChange)update.m_rgfChatMemberStateChange;

            if ((flags & EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
            {
                RefreshMembers(reallocateSlots: false);
                PartyOwnershipManager.Instance.SetMemberDisconnected(changedUser.m_SteamID, false);
                StatusMessage = $"玩家 {SteamFriends.GetFriendPersonaName(changedUser)} 加入了房间 ({Members.Count}/4)";
                OnMemberJoined?.Invoke(changedUser);
            }
            else if ((flags & (EChatMemberStateChange.k_EChatMemberStateChangeLeft |
                               EChatMemberStateChange.k_EChatMemberStateChangeDisconnected |
                               EChatMemberStateChange.k_EChatMemberStateChangeKicked)) != 0)
            {
                PartyOwnershipManager.Instance.SetMemberDisconnected(changedUser.m_SteamID, true);
                RefreshMembers(reallocateSlots: false);
                StatusMessage = $"队友已离开/掉线，名下角色已由房主接管 ({Members.Count}/4)";
                OnMemberDisconnected?.Invoke(changedUser);
            }

            OnLobbyUpdated?.Invoke();
        }

        private void HandleLobbyDataUpdate(LobbyDataUpdate_t update)
        {
            if (!InLobby || update.m_ulSteamIDLobby != CurrentLobbyId.m_SteamID)
            {
                return;
            }
            HostSteamId = SteamMatchmaking.GetLobbyOwner(CurrentLobbyId);
            OnLobbyUpdated?.Invoke();
        }

        public void RefreshMembers(bool reallocateSlots)
        {
            if (!InLobby || !SteamManager.Initialized)
            {
                return;
            }

            HostSteamId = SteamMatchmaking.GetLobbyOwner(CurrentLobbyId);
            Members.Clear();

            int count = SteamMatchmaking.GetNumLobbyMembers(CurrentLobbyId);
            List<KeyValuePair<ulong, string>> listForAlloc = new List<KeyValuePair<ulong, string>>();
            float now = Time.realtimeSinceStartup;

            // 先放房主，确保房主默认排在 P1
            for (int i = 0; i < count; i++)
            {
                CSteamID id = SteamMatchmaking.GetLobbyMemberByIndex(CurrentLobbyId, i);
                if (id == HostSteamId)
                {
                    string name = SteamFriends.GetFriendPersonaName(id);
                    Members.Add(new LobbyMemberInfo { SteamId = id, PersonaName = name, IsHost = true, LastHeartbeatTime = now });
                    listForAlloc.Add(new KeyValuePair<ulong, string>(id.m_SteamID, name));
                }
            }
            for (int i = 0; i < count; i++)
            {
                CSteamID id = SteamMatchmaking.GetLobbyMemberByIndex(CurrentLobbyId, i);
                if (id != HostSteamId)
                {
                    string name = SteamFriends.GetFriendPersonaName(id);
                    Members.Add(new LobbyMemberInfo { SteamId = id, PersonaName = name, IsHost = false, LastHeartbeatTime = now });
                    listForAlloc.Add(new KeyValuePair<ulong, string>(id.m_SteamID, name));
                }
            }

            if (reallocateSlots || !PartyOwnershipManager.Instance.IsCoopSession)
            {
                PartyOwnershipManager.Instance.ConfigureCoopSession(IsLocalHost, listForAlloc);
            }
        }

        public void Dispose()
        {
            LeaveLobby();
            _crLobbyCreated?.Dispose();
            _crLobbyEnter?.Dispose();
            _cbJoinRequested?.Dispose();
            _cbChatUpdate?.Dispose();
            _cbDataUpdate?.Dispose();
            _initialized = false;
        }
    }
}
