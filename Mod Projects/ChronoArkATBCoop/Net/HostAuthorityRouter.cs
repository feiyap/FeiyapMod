using System;
using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    /// <summary>
    /// 房主权威指令路由器：单机走零开销本地回环，联机走 Host 校验编号广播 + 轻量状态校验和 + 实时 Channel 1 意图流
    /// </summary>
    public class HostAuthorityRouter
    {
        public static HostAuthorityRouter Instance { get; private set; }

        public SteamLobbyService Lobby { get; }
        public SteamP2PTransport Transport { get; }

        /// <summary>正在重放经过房主权威批准的指令时为 true，避免补丁二次拦截递归</summary>
        public bool IsExecutingApprovedCommand { get; private set; }

        public readonly Dictionary<int, HoverIntentPayload> ActiveHoverIntents = new Dictionary<int, HoverIntentPayload>();
        public readonly Dictionary<ulong, RelicVotePayload> ActiveRelicVotes = new Dictionary<ulong, RelicVotePayload>();
        public readonly Queue<QuickPingPayload> PendingPings = new Queue<QuickPingPayload>();

        public event Action<NetEnvelope> OnApprovedCommandExecute;
        public event Action<FullSaveResyncPayload> OnFullResyncReceived;
        public event Action<FieldPlayerPosPayload> OnRemoteFieldPos;
        public event Action<FieldMapPingPayload> OnRemoteMapPing;
        public event Action<RelicVotePayload> OnRelicVoteUpdated;

        private int _nextSeq = 1;
        private float _lastHeartbeatSent;
        private float _lastHoverSent;
        private float _lastFieldPosSent;

        public HostAuthorityRouter(SteamLobbyService lobby, SteamP2PTransport transport)
        {
            Lobby = lobby;
            Transport = transport;
            Instance = this;

            Transport.OnEnvelopeReceived += HandleIncomingEnvelope;
            Lobby.OnMemberJoined += HandleMemberJoined;
            Lobby.OnMemberDisconnected += HandleMemberDisconnected;
        }

        public bool IsCoopActive => Lobby != null && Lobby.InLobby && PartyOwnershipManager.Instance.IsCoopSession;
        public bool IsHost => !IsCoopActive || Lobby.IsLocalHost;

        public void Tick()
        {
            if (!IsCoopActive || !SteamManager.Initialized)
            {
                return;
            }

            float now = Time.realtimeSinceStartup;
            if (now - _lastHeartbeatSent >= 3f)
            {
                _lastHeartbeatSent = now;
                NetEnvelope hb = new NetEnvelope
                {
                    Type = NetMsgType.Heartbeat,
                    SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId
                };
                if (IsHost)
                {
                    Transport.Broadcast(Lobby.GetRemotePeers(), hb, reliable: false);
                }
                else if (Lobby.HostSteamId.IsValid())
                {
                    Transport.Send(Lobby.HostSteamId, hb, reliable: false);
                }
            }
        }

        /// <summary>
        /// 提交权威指令：单机立即本地回环执行；联机客机发给房主审核；房主直接编号广播并本地执行
        /// </summary>
        public void SubmitCommand<T>(NetMsgType type, T payload)
        {
            NetEnvelope env = new NetEnvelope
            {
                Type = type,
                SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId,
                PayloadJson = NetCodec.ToJson(payload)
            };

            if (!IsCoopActive)
            {
                ExecuteApprovedLocally(env);
                return;
            }

            if (IsHost)
            {
                ApproveAndBroadcastAsHost(env);
            }
            else if (Lobby.HostSteamId.IsValid())
            {
                Transport.Send(Lobby.HostSteamId, env, reliable: true);
            }
        }

        /// <summary>房主广播完整大厅状态（槽位分配 + 当前运行随机种子）</summary>
        public void BroadcastLobbyState()
        {
            if (!IsCoopActive || !IsHost) return;
            LobbyStatePayload payload = new LobbyStatePayload
            {
                ModVersion = SteamLobbyService.CurrentModVersion,
                RandomSeed = (PlayData.TSavedata != null && PlayData.TSavedata.randomSave != null) ? PlayData.TSavedata.randomSave._seed : 0,
                Slots = PartyOwnershipManager.Instance.Slots
            };
            NetEnvelope env = new NetEnvelope
            {
                Type = NetMsgType.LobbyStateSync,
                SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId,
                PayloadJson = NetCodec.ToJson(payload)
            };
            Transport.Broadcast(Lobby.GetRemotePeers(), env, reliable: true);
        }

        /// <summary>发送高频悬停意图连线（Channel 1，10Hz 节流）</summary>
        public void SendHoverIntent(NetTargetKind targetKind, int targetIndex, string hintText)
        {
            if (!IsCoopActive) return;
            float now = Time.realtimeSinceStartup;
            if (targetKind != NetTargetKind.None && now - _lastHoverSent < 0.1f) return;
            _lastHoverSent = now;

            HoverIntentPayload payload = new HoverIntentPayload
            {
                PlayerSeat = GetLocalSeat(),
                PlayerName = PartyOwnershipManager.Instance.LocalPlayerName,
                TargetKind = targetKind,
                TargetIndex = targetIndex,
                HintText = hintText
            };
            BroadcastUnreliable(NetMsgType.HoverIntent, payload);
        }

        /// <summary>发送战术快捷 Ping（全队展示）</summary>
        public void SendQuickPing(string text, NetTargetKind targetKind = NetTargetKind.None, int targetIndex = -1)
        {
            QuickPingPayload payload = new QuickPingPayload
            {
                PlayerSeat = GetLocalSeat(),
                PlayerName = PartyOwnershipManager.Instance.LocalPlayerName,
                Text = text,
                TargetKind = targetKind,
                TargetIndex = targetIndex
            };
            PendingPings.Enqueue(payload);
            if (IsCoopActive)
            {
                BroadcastUnreliable(NetMsgType.QuickPing, payload);
            }
        }

        /// <summary>发送公共三选一（遗物/露西书）推荐投票</summary>
        public void SendRelicVote(int optionIndex)
        {
            RelicVotePayload payload = new RelicVotePayload
            {
                VoterSteamId = PartyOwnershipManager.Instance.LocalSteamId,
                PlayerSeat = GetLocalSeat(),
                VoterName = PartyOwnershipManager.Instance.LocalPlayerName,
                OptionIndex = optionIndex
            };
            ActiveRelicVotes[payload.VoterSteamId] = payload;
            OnRelicVoteUpdated?.Invoke(payload);
            if (IsCoopActive)
            {
                BroadcastUnreliable(NetMsgType.RelicVote, payload);
            }
        }

        /// <summary>房主高频同步大地图位置（15Hz）</summary>
        public void BroadcastFieldPosition(Vector3 worldPos, Vector2 tilePos)
        {
            if (!IsCoopActive || !IsHost) return;
            float now = Time.realtimeSinceStartup;
            if (now - _lastFieldPosSent < 0.066f) return;
            _lastFieldPosSent = now;

            FieldPlayerPosPayload payload = new FieldPlayerPosPayload
            {
                PosX = worldPos.x,
                PosY = worldPos.y,
                PosZ = worldPos.z,
                TileX = Mathf.RoundToInt(tilePos.x),
                TileY = Mathf.RoundToInt(tilePos.y)
            };
            BroadcastUnreliable(NetMsgType.FieldPlayerPos, payload);
        }

        public void SendFieldMapPing(int tileX, int tileY)
        {
            FieldMapPingPayload payload = new FieldMapPingPayload
            {
                PlayerSeat = GetLocalSeat(),
                PlayerName = PartyOwnershipManager.Instance.LocalPlayerName,
                TileX = tileX,
                TileY = tileY
            };
            OnRemoteMapPing?.Invoke(payload);
            if (IsCoopActive)
            {
                BroadcastUnreliable(NetMsgType.FieldMapPing, payload);
            }
        }

        public void SendFullResyncTo(CSteamID target, FullSaveResyncPayload payload)
        {
            if (!IsCoopActive || !IsHost || payload == null) return;
            NetEnvelope env = new NetEnvelope
            {
                Type = NetMsgType.FullSaveResync,
                SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId,
                PayloadJson = NetCodec.ToJson(payload)
            };
            if (target.IsValid())
            {
                Transport.Send(target, env, reliable: true);
            }
            else
            {
                Transport.Broadcast(Lobby.GetRemotePeers(), env, reliable: true);
            }
        }

        public void RequestResyncFromHost()
        {
            if (!IsCoopActive || IsHost || !Lobby.HostSteamId.IsValid()) return;
            Transport.Send(Lobby.HostSteamId, new NetEnvelope
            {
                Type = NetMsgType.RequestResync,
                SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId
            }, reliable: true);
        }

        private void BroadcastUnreliable<T>(NetMsgType type, T payload)
        {
            NetEnvelope env = new NetEnvelope
            {
                Type = type,
                SenderSteamId = PartyOwnershipManager.Instance.LocalSteamId,
                PayloadJson = NetCodec.ToJson(payload)
            };
            Transport.Broadcast(Lobby.GetRemotePeers(), env, reliable: false);
        }

        private void HandleMemberJoined(CSteamID joined)
        {
            if (IsHost)
            {
                Lobby.RefreshMembers(reallocateSlots: PlayData.TSavedata == null || PlayData.TSavedata.Party.Count == 0);
                BroadcastLobbyState();
            }
        }

        private void HandleMemberDisconnected(CSteamID left)
        {
            Transport.CloseSession(left);
            if (IsHost)
            {
                BroadcastLobbyState();
            }
        }

        private void HandleIncomingEnvelope(CSteamID sender, NetEnvelope env, int channel)
        {
            Lobby.RecordHeartbeat(sender);

            switch (env.Type)
            {
                case NetMsgType.Heartbeat:
                    return;

                case NetMsgType.LobbyStateSync:
                    if (!IsHost)
                    {
                        LobbyStatePayload ls = NetCodec.FromJson<LobbyStatePayload>(env.PayloadJson);
                        if (ls != null)
                        {
                            PartyOwnershipManager.Instance.ApplySerializedSlots(ls.Slots);
                            if (ls.RandomSeed != 0 && PlayData.TSavedata != null && PlayData.TSavedata.randomSave != null)
                            {
                                PlayData.TSavedata.randomSave.SetRandom(ls.RandomSeed);
                            }
                        }
                    }
                    return;

                case NetMsgType.HoverIntent:
                    HoverIntentPayload hi = NetCodec.FromJson<HoverIntentPayload>(env.PayloadJson);
                    if (hi != null)
                    {
                        if (hi.TargetKind == NetTargetKind.None) ActiveHoverIntents.Remove(hi.PlayerSeat);
                        else ActiveHoverIntents[hi.PlayerSeat] = hi;
                    }
                    return;

                case NetMsgType.QuickPing:
                    QuickPingPayload qp = NetCodec.FromJson<QuickPingPayload>(env.PayloadJson);
                    if (qp != null) PendingPings.Enqueue(qp);
                    return;

                case NetMsgType.RelicVote:
                    RelicVotePayload rv = NetCodec.FromJson<RelicVotePayload>(env.PayloadJson);
                    if (rv != null)
                    {
                        ActiveRelicVotes[rv.VoterSteamId] = rv;
                        OnRelicVoteUpdated?.Invoke(rv);
                    }
                    return;

                case NetMsgType.FieldPlayerPos:
                    if (!IsHost)
                    {
                        FieldPlayerPosPayload fp = NetCodec.FromJson<FieldPlayerPosPayload>(env.PayloadJson);
                        if (fp != null) OnRemoteFieldPos?.Invoke(fp);
                    }
                    return;

                case NetMsgType.FieldMapPing:
                    FieldMapPingPayload mp = NetCodec.FromJson<FieldMapPingPayload>(env.PayloadJson);
                    if (mp != null) OnRemoteMapPing?.Invoke(mp);
                    return;

                case NetMsgType.FullSaveResync:
                    if (!IsHost)
                    {
                        FullSaveResyncPayload rs = NetCodec.FromJson<FullSaveResyncPayload>(env.PayloadJson);
                        if (rs != null) OnFullResyncReceived?.Invoke(rs);
                    }
                    return;

                case NetMsgType.RequestResync:
                    if (IsHost)
                    {
                        OnApprovedCommandExecute?.Invoke(env);
                    }
                    return;
            }

            // 权威业务指令流转：房主收到客机请求 -> 合法性校验 -> 编号广播并本地执行；客机收到房主已编号指令 -> 本地重放与摘要比对
            if (IsHost)
            {
                if (!ValidateCommandAuthority(sender.m_SteamID, env))
                {
                    Debug.LogWarning($"[ChronoArkATBCoop] 房主拒绝非法越权指令 {env.Type} 来自 {sender}");
                    return;
                }
                ApproveAndBroadcastAsHost(env);
            }
            else
            {
                if (sender != Lobby.HostSteamId)
                {
                    return;
                }
                ExecuteApprovedLocally(env);
                VerifyClientDigest(env);
            }
        }

        private bool ValidateCommandAuthority(ulong senderSteamId, NetEnvelope env)
        {
            if (senderSteamId == PartyOwnershipManager.Instance.LocalSteamId)
            {
                return true;
            }

            switch (env.Type)
            {
                case NetMsgType.CmdPlaySkill:
                    CmdPlaySkillPayload ps = NetCodec.FromJson<CmdPlaySkillPayload>(env.PayloadJson);
                    return ps != null && PartyOwnershipManager.Instance.IsSlotControlledBy(ps.ActorSlot, senderSteamId);

                case NetMsgType.CmdDelay:
                    CmdDelayPayload dl = NetCodec.FromJson<CmdDelayPayload>(env.PayloadJson);
                    return dl != null && PartyOwnershipManager.Instance.IsSlotControlledBy(dl.ActorSlot, senderSteamId);

                case NetMsgType.CmdToggleReady:
                    CmdReadyPayload rd = NetCodec.FromJson<CmdReadyPayload>(env.PayloadJson);
                    return rd != null && PartyOwnershipManager.Instance.IsSlotControlledBy(rd.ActorSlot, senderSteamId);

                case NetMsgType.CmdExchange:
                    CmdExchangePayload ex = NetCodec.FromJson<CmdExchangePayload>(env.PayloadJson);
                    return ex != null && PartyOwnershipManager.Instance.IsSlotControlledBy(ex.ActorSlot, senderSteamId);

                case NetMsgType.CmdPopupChoice:
                case NetMsgType.StorePurchase:
                case NetMsgType.InventoryEquipSync:
                    return true;

                default:
                    return false;
            }
        }

        private void ApproveAndBroadcastAsHost(NetEnvelope env)
        {
            env.Seq = _nextSeq++;
            env.Digest = ComputeCurrentBattleDigest();
            Transport.Broadcast(Lobby.GetRemotePeers(), env, reliable: true);
            ExecuteApprovedLocally(env);
        }

        private void ExecuteApprovedLocally(NetEnvelope env)
        {
            IsExecutingApprovedCommand = true;
            try
            {
                OnApprovedCommandExecute?.Invoke(env);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ChronoArkATBCoop] 执行权威指令 {env.Type} (#{env.Seq}) 异常: {ex}");
            }
            finally
            {
                IsExecutingApprovedCommand = false;
            }
        }

        private void VerifyClientDigest(NetEnvelope env)
        {
            if (string.IsNullOrEmpty(env.Digest))
            {
                return;
            }
            string localDigest = ComputeCurrentBattleDigest();
            if (!string.IsNullOrEmpty(localDigest) && localDigest != env.Digest)
            {
                Debug.LogWarning($"[ChronoArkATBCoop] 检测到状态摘要差异 (#{env.Seq}): Host={env.Digest} vs Local={localDigest}");
            }
        }

        public static string ComputeCurrentBattleDigest()
        {
            BattleSystem bs = BattleSystem.instance;
            if (bs == null || bs.AllyTeam == null)
            {
                return string.Empty;
            }
            int allyHpSum = 0;
            if (bs.AllyList != null)
            {
                for (int i = 0; i < bs.AllyList.Count; i++) allyHpSum += bs.AllyList[i].HP;
            }
            int enemyHpSum = 0;
            if (bs.EnemyList != null)
            {
                for (int i = 0; i < bs.EnemyList.Count; i++) enemyHpSum += bs.EnemyList[i].HP;
            }
            return $"T{bs.TurnNum}_AP{bs.AllyTeam.AP}_AH{allyHpSum}_EH{enemyHpSum}_H{bs.AllyTeam.Skills.Count}";
        }

        private int GetLocalSeat()
        {
            ulong me = PartyOwnershipManager.Instance.LocalSteamId;
            for (int i = 0; i < 4; i++)
            {
                if (PartyOwnershipManager.Instance.Slots[i].OwnerSteamId == me)
                {
                    return PartyOwnershipManager.Instance.Slots[i].PlayerSeat;
                }
            }
            return 1;
        }
    }
}
