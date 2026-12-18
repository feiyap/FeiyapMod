using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    /// <summary>
    /// 基于游戏内置 Steamworks.SteamNetworking 的 P2P 双通道收发传输层
    /// Channel 0：Reliable 权威业务指令；Channel 1：UnreliableNoDelay 高频悬停意图与 Ping
    /// </summary>
    public class SteamP2PTransport : IDisposable
    {
        public const int ChannelReliable = 0;
        public const int ChannelUnreliable = 1;

        public event Action<CSteamID, NetEnvelope, int> OnEnvelopeReceived;
        public event Action<CSteamID, EP2PSessionError> OnSessionConnectFailed;

        private readonly Func<CSteamID, bool> _isAllowedPeer;
        private Callback<P2PSessionRequest_t> _cbSessionRequest;
        private Callback<P2PSessionConnectFail_t> _cbSessionFail;
        private byte[] _recvBuffer = new byte[65536];
        private bool _initialized;

        public SteamP2PTransport(Func<CSteamID, bool> isAllowedPeer)
        {
            _isAllowedPeer = isAllowedPeer;
        }

        public void Initialize()
        {
            if (_initialized || !SteamManager.Initialized)
            {
                return;
            }

            // 开启中继转发以保证国内复杂 NAT 环境下 Steam 好友直连成功率
            SteamNetworking.AllowP2PPacketRelay(true);
            _cbSessionRequest = Callback<P2PSessionRequest_t>.Create(HandleSessionRequest);
            _cbSessionFail = Callback<P2PSessionConnectFail_t>.Create(HandleSessionFail);
            _initialized = true;
        }

        private void HandleSessionRequest(P2PSessionRequest_t req)
        {
            if (_isAllowedPeer != null && !_isAllowedPeer(req.m_steamIDRemote))
            {
                Debug.LogWarning($"[ChronoArkATBCoop] 拒绝非本大厅成员的 P2P 会话请求: {req.m_steamIDRemote}");
                return;
            }
            SteamNetworking.AcceptP2PSessionWithUser(req.m_steamIDRemote);
            Debug.Log($"[ChronoArkATBCoop] 已接受 Steam P2P 会话: {req.m_steamIDRemote}");
        }

        private void HandleSessionFail(P2PSessionConnectFail_t fail)
        {
            EP2PSessionError err = (EP2PSessionError)fail.m_eP2PSessionError;
            Debug.LogWarning($"[ChronoArkATBCoop] Steam P2P 连接失败 ({fail.m_steamIDRemote}): {err}");
            OnSessionConnectFailed?.Invoke(fail.m_steamIDRemote, err);
        }

        public bool Send(CSteamID target, NetEnvelope env, bool reliable = true)
        {
            if (!_initialized || !SteamManager.Initialized || !target.IsValid() || env == null)
            {
                return false;
            }

            try
            {
                byte[] bytes = NetCodec.Encode(env);
                int channel = reliable ? ChannelReliable : ChannelUnreliable;
                EP2PSend sendType = reliable ? EP2PSend.k_EP2PSendReliable : EP2PSend.k_EP2PSendUnreliableNoDelay;
                return SteamNetworking.SendP2PPacket(target, bytes, (uint)bytes.Length, sendType, channel);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ChronoArkATBCoop] P2P 发送异常 ({env.Type}): {ex.Message}");
                return false;
            }
        }

        public void Broadcast(IEnumerable<CSteamID> peers, NetEnvelope env, bool reliable = true, ulong excludeSteamId = 0)
        {
            if (!_initialized || !SteamManager.Initialized || peers == null || env == null)
            {
                return;
            }

            byte[] bytes;
            try
            {
                bytes = NetCodec.Encode(env);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ChronoArkATBCoop] P2P 编码异常 ({env.Type}): {ex.Message}");
                return;
            }

            int channel = reliable ? ChannelReliable : ChannelUnreliable;
            EP2PSend sendType = reliable ? EP2PSend.k_EP2PSendReliable : EP2PSend.k_EP2PSendUnreliableNoDelay;

            foreach (CSteamID peer in peers)
            {
                if (!peer.IsValid() || peer.m_SteamID == excludeSteamId)
                {
                    continue;
                }
                SteamNetworking.SendP2PPacket(peer, bytes, (uint)bytes.Length, sendType, channel);
            }
        }

        public void PollIncoming()
        {
            if (!_initialized || !SteamManager.Initialized)
            {
                return;
            }
            DrainChannel(ChannelReliable);
            DrainChannel(ChannelUnreliable);
        }

        private void DrainChannel(int channel)
        {
            int guard = 0;
            while (guard < 64 && SteamNetworking.IsP2PPacketAvailable(out uint msgSize, channel))
            {
                guard++;
                if (msgSize == 0)
                {
                    break;
                }
                if (_recvBuffer.Length < msgSize)
                {
                    _recvBuffer = new byte[Math.Max((int)msgSize, _recvBuffer.Length * 2)];
                }

                if (SteamNetworking.ReadP2PPacket(_recvBuffer, (uint)_recvBuffer.Length, out uint bytesRead, out CSteamID remoteId, channel))
                {
                    if (_isAllowedPeer != null && !_isAllowedPeer(remoteId))
                    {
                        continue;
                    }
                    try
                    {
                        NetEnvelope env = NetCodec.Decode(_recvBuffer, (int)bytesRead);
                        if (env != null)
                        {
                            OnEnvelopeReceived?.Invoke(remoteId, env, channel);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[ChronoArkATBCoop] 解包来自 {remoteId} 的报文失败: {ex.Message}");
                    }
                }
            }
        }

        public void CloseSession(CSteamID peer)
        {
            if (_initialized && SteamManager.Initialized && peer.IsValid())
            {
                SteamNetworking.CloseP2PSessionWithUser(peer);
            }
        }

        public void Dispose()
        {
            _cbSessionRequest?.Dispose();
            _cbSessionRequest = null;
            _cbSessionFail?.Dispose();
            _cbSessionFail = null;
            _initialized = false;
        }
    }
}
