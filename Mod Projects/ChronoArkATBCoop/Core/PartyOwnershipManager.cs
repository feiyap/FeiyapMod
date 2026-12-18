using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 联机槽位归属信息（1~4 号位角色 ↔ Steam 玩家映射、掉线接管、单机本地 F1~F4 视角模拟）
    /// </summary>
    [Serializable]
    public class SlotOwnershipInfo
    {
        public int SlotIndex;
        public ulong OwnerSteamId;
        public int PlayerSeat; // 1..4 对应 P1..P4
        public string OwnerName = "本地玩家";
        public bool IsDisconnected;
    }

    public class PartyOwnershipManager
    {
        private static PartyOwnershipManager _instance;
        public static PartyOwnershipManager Instance => _instance ?? (_instance = new PartyOwnershipManager());

        public readonly SlotOwnershipInfo[] Slots = new SlotOwnershipInfo[4];

        /// <summary>是否处于真实 Steam 联机房间会话中</summary>
        public bool IsCoopSession { get; private set; }
        public bool IsLocalHost { get; private set; } = true;
        public ulong LocalSteamId { get; private set; }
        public string LocalPlayerName { get; private set; } = "本地玩家";

        /// <summary>
        /// 单机本地测试视角：-1 表示控制全部 4 个角色；0..3 表示仅模拟 P1..P4 视角测试分权与灰显
        /// </summary>
        public int LocalDebugSeatIndex { get; private set; } = -1;

        public event Action OnOwnershipChanged;

        private PartyOwnershipManager()
        {
            ResetToSolo();
        }

        public void SetLocalIdentity(ulong steamId, string name)
        {
            LocalSteamId = steamId;
            if (!string.IsNullOrEmpty(name))
            {
                LocalPlayerName = name;
            }
            if (!IsCoopSession)
            {
                for (int i = 0; i < 4; i++)
                {
                    Slots[i].OwnerSteamId = LocalSteamId;
                    Slots[i].OwnerName = LocalPlayerName;
                }
            }
        }

        public void ResetToSolo()
        {
            IsCoopSession = false;
            IsLocalHost = true;
            LocalDebugSeatIndex = -1;
            for (int i = 0; i < 4; i++)
            {
                Slots[i] = new SlotOwnershipInfo
                {
                    SlotIndex = i,
                    OwnerSteamId = LocalSteamId,
                    PlayerSeat = i + 1,
                    OwnerName = LocalPlayerName,
                    IsDisconnected = false
                };
            }
            OnOwnershipChanged?.Invoke();
        }

        /// <summary>
        /// 进入联机会话，按 1~4 名成员弹性自动分配 4 个角色槽位：
        /// 1人: [P1,P1,P1,P1] / 2人: [P1,P1,P2,P2] / 3人: [P1,P1,P2,P3] / 4人: [P1,P2,P3,P4]
        /// </summary>
        public void ConfigureCoopSession(bool isHost, List<KeyValuePair<ulong, string>> members)
        {
            IsCoopSession = true;
            IsLocalHost = isHost;
            LocalDebugSeatIndex = -1;

            if (members == null || members.Count == 0)
            {
                ResetToSolo();
                return;
            }

            int count = members.Count;
            int[] map;
            if (count == 1) map = new[] { 0, 0, 0, 0 };
            else if (count == 2) map = new[] { 0, 0, 1, 1 };
            else if (count == 3) map = new[] { 0, 0, 1, 2 };
            else map = new[] { 0, 1, 2, 3 };

            for (int slot = 0; slot < 4; slot++)
            {
                int memberIdx = Math.Min(map[slot], count - 1);
                Slots[slot] = new SlotOwnershipInfo
                {
                    SlotIndex = slot,
                    OwnerSteamId = members[memberIdx].Key,
                    PlayerSeat = memberIdx + 1,
                    OwnerName = members[memberIdx].Value,
                    IsDisconnected = false
                };
            }
            OnOwnershipChanged?.Invoke();
        }

        public void ApplySerializedSlots(SlotOwnershipInfo[] incoming)
        {
            if (incoming == null || incoming.Length < 4)
            {
                return;
            }
            for (int i = 0; i < 4; i++)
            {
                Slots[i] = incoming[i] ?? Slots[i];
                Slots[i].SlotIndex = i;
            }
            OnOwnershipChanged?.Invoke();
        }

        /// <summary>
        /// 调整指定角色槽位的控制玩家（大厅/营火拖拽换权）
        /// </summary>
        public void AssignSlotOwner(int slotIndex, ulong ownerSteamId, int playerSeat, string ownerName)
        {
            if (slotIndex < 0 || slotIndex >= 4) return;
            Slots[slotIndex].OwnerSteamId = ownerSteamId;
            Slots[slotIndex].PlayerSeat = playerSeat;
            Slots[slotIndex].OwnerName = ownerName;
            Slots[slotIndex].IsDisconnected = false;
            OnOwnershipChanged?.Invoke();
        }

        /// <summary>
        /// 交换 1~4 号位角色站位（同步交换 PlayData.TSavedata.Party 与归属槽位，影响同帧撞线优先级）
        /// </summary>
        public bool SwapPartySlots(int slotA, int slotB)
        {
            if (slotA < 0 || slotA >= 4 || slotB < 0 || slotB >= 4 || slotA == slotB)
            {
                return false;
            }
            if (PlayData.TSavedata != null && PlayData.TSavedata.Party != null &&
                slotA < PlayData.TSavedata.Party.Count && slotB < PlayData.TSavedata.Party.Count)
            {
                Character tmpChar = PlayData.TSavedata.Party[slotA];
                PlayData.TSavedata.Party[slotA] = PlayData.TSavedata.Party[slotB];
                PlayData.TSavedata.Party[slotB] = tmpChar;
            }

            SlotOwnershipInfo tmp = Slots[slotA];
            Slots[slotA] = Slots[slotB];
            Slots[slotB] = tmp;
            Slots[slotA].SlotIndex = slotA;
            Slots[slotB].SlotIndex = slotB;
            OnOwnershipChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// 成员掉线/重连状态更新：掉线时房主自动临时接管其名下全部角色，重连后无缝交还
        /// </summary>
        public void SetMemberDisconnected(ulong steamId, bool disconnected)
        {
            bool changed = false;
            for (int i = 0; i < 4; i++)
            {
                if (Slots[i].OwnerSteamId == steamId)
                {
                    Slots[i].IsDisconnected = disconnected;
                    changed = true;
                }
            }
            if (changed)
            {
                OnOwnershipChanged?.Invoke();
            }
        }

        /// <summary>单机调试：按 F1~F4 切换模拟 P1~P4 视角，按 F5 恢复全控</summary>
        public void SetLocalDebugSeat(int slotIndexOrMinusOne)
        {
            if (IsCoopSession) return;
            LocalDebugSeatIndex = Mathf.Clamp(slotIndexOrMinusOne, -1, 3);
            OnOwnershipChanged?.Invoke();
        }

        public bool CanLocalPlayerControlSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 4)
            {
                return false;
            }

            if (!IsCoopSession)
            {
                // 单机模式下支持 F1~F4 视角模拟测试
                return LocalDebugSeatIndex < 0 || LocalDebugSeatIndex == slotIndex;
            }

            SlotOwnershipInfo info = Slots[slotIndex];
            if (info.OwnerSteamId == LocalSteamId)
            {
                return true;
            }

            // 掉线托管：该槽位玩家掉线时，由房主自动接管
            if (IsLocalHost && info.IsDisconnected)
            {
                return true;
            }

            return false;
        }

        public bool IsSlotControlledBy(int slotIndex, ulong steamId)
        {
            if (slotIndex < 0 || slotIndex >= 4) return false;
            SlotOwnershipInfo info = Slots[slotIndex];
            if (info.OwnerSteamId == steamId) return true;
            if (IsCoopSession && info.IsDisconnected && steamId == GetHostSteamId()) return true;
            return false;
        }

        public ulong GetHostSteamId()
        {
            return Slots[0] != null ? Slots[0].OwnerSteamId : LocalSteamId;
        }

        public string GetSlotTag(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 4) return "P?";
            SlotOwnershipInfo info = Slots[slotIndex];
            if (!IsCoopSession)
            {
                if (LocalDebugSeatIndex >= 0)
                {
                    return LocalDebugSeatIndex == slotIndex ? $"P{slotIndex + 1}(模拟你)" : $"P{slotIndex + 1}(模拟队友)";
                }
                return $"{slotIndex + 1}号位";
            }

            if (info.OwnerSteamId == LocalSteamId)
            {
                return $"P{info.PlayerSeat}(你)";
            }
            if (info.IsDisconnected)
            {
                return $"P{info.PlayerSeat}(房主托管)";
            }
            return $"P{info.PlayerSeat} {ShortName(info.OwnerName)}";
        }

        private static string ShortName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "队友";
            return name.Length > 4 ? name.Substring(0, 4) : name;
        }
    }
}
