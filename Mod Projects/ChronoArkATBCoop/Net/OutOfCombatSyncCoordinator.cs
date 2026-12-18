using System;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.UI;
using GameDataEditor;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    /// <summary>
    /// M4 局外全流程同步协调器：大地图跟随与 Ping、进战种子同步、共享商店购买播报、公共遗物推荐投票与确认
    /// </summary>
    public class OutOfCombatSyncCoordinator
    {
        private readonly HostAuthorityRouter _router;

        public OutOfCombatSyncCoordinator(HostAuthorityRouter router)
        {
            _router = router;
            _router.OnApprovedCommandExecute += HandleApprovedCommand;
            _router.OnRemoteFieldPos += HandleRemoteFieldPos;
            _router.OnRemoteMapPing += HandleRemoteMapPing;
            _router.OnRelicVoteUpdated += HandleRelicVoteUpdated;
        }

        private void HandleRemoteFieldPos(FieldPlayerPosPayload pos)
        {
            if (pos == null || FieldSystem.instance == null || StageSystem.instance == null || BattleSystem.instance != null)
            {
                return;
            }
            if (FieldSystem.instance.Player != null)
            {
                FieldSystem.instance.Player.transform.position = new Vector3(pos.PosX, pos.PosY, pos.PosZ);
            }
            Vector2 newTile = new Vector2(pos.TileX, pos.TileY);
            if (StageSystem.instance.PlayerPos != newTile)
            {
                StageSystem.instance.PlayerPos = newTile;
                StageSystem.instance.UpdateMove();
            }
        }

        private void HandleRemoteMapPing(FieldMapPingPayload ping)
        {
            if (ping == null || CoopLobbyUI.Instance == null) return;
            CoopLobbyUI.Instance.ShowToast($"[地图建议] P{ping.PlayerSeat} {ping.PlayerName} 标记了坐标 ({ping.TileX}, {ping.TileY})", 4f);
        }

        private void HandleRelicVoteUpdated(RelicVotePayload vote)
        {
            if (vote == null) return;
            if (CoopLobbyUI.Instance != null)
            {
                CoopLobbyUI.Instance.ShowToast($"[公共三选一] P{vote.PlayerSeat} {vote.VoterName} 推荐选项 #{vote.OptionIndex + 1}", 3.5f);
            }

            // 全员一致投票自动确认（仅房主判定并广播最终确认）
            if (_router.IsHost && _router.Lobby != null && _router.Lobby.InLobby)
            {
                int onlineCount = 0;
                for (int i = 0; i < _router.Lobby.Members.Count; i++)
                {
                    if (!_router.Lobby.Members[i].IsDisconnected) onlineCount++;
                }
                if (onlineCount >= 2 && _router.ActiveRelicVotes.Count >= onlineCount)
                {
                    bool allSame = true;
                    foreach (RelicVotePayload v in _router.ActiveRelicVotes.Values)
                    {
                        if (v.OptionIndex != vote.OptionIndex) { allSame = false; break; }
                    }
                    if (allSame)
                    {
                        _router.ActiveRelicVotes.Clear();
                        _router.SubmitCommand(NetMsgType.RelicConfirm, new RelicConfirmPayload
                        {
                            OptionIndex = vote.OptionIndex,
                            ItemKey = string.Empty
                        });
                    }
                }
            }
        }

        private void HandleApprovedCommand(NetEnvelope env)
        {
            if (env == null) return;

            switch (env.Type)
            {
                case NetMsgType.FieldEnterBattle:
                    ExecuteFieldEnterBattle(NetCodec.FromJson<FieldEnterBattlePayload>(env.PayloadJson));
                    break;

                case NetMsgType.StorePurchase:
                    ExecuteStorePurchase(NetCodec.FromJson<StorePurchasePayload>(env.PayloadJson), env.SenderSteamId);
                    break;

                case NetMsgType.RelicConfirm:
                    ExecuteRelicConfirm(NetCodec.FromJson<RelicConfirmPayload>(env.PayloadJson));
                    break;
            }
        }

        private void ExecuteFieldEnterBattle(FieldEnterBattlePayload cmd)
        {
            if (cmd == null || FieldSystem.instance == null || BattleSystem.instance != null)
            {
                return;
            }

            // 客机先对齐随机种子，再以相同遭遇队列进战，保证抽牌与敌方 AI 确定性一致
            if (!_router.IsHost)
            {
                if (cmd.RandomSeed != 0 && PlayData.TSavedata != null && PlayData.TSavedata.randomSave != null)
                {
                    PlayData.TSavedata.randomSave.SetRandom(cmd.RandomSeed);
                }
                GDEEnemyQueueData queue = !string.IsNullOrEmpty(cmd.QueueKey) ? new GDEEnemyQueueData(cmd.QueueKey) : null;
                if (queue != null)
                {
                    FieldSystem.instance.BattleStart(queue, cmd.MapKey, cmd.NormalBattle, cmd.Curse, cmd.RewardKey, cmd.Preset, cmd.NoGameOver);
                }
            }
        }

        private void ExecuteStorePurchase(StorePurchasePayload cmd, ulong senderSteamId)
        {
            if (cmd == null) return;

            // 本地发起方已由原版 BuyItem 执行扣钱与入包；其他端同步扣共享钱包并入公共背包
            bool isOriginClient = senderSteamId == PartyOwnershipManager.Instance.LocalSteamId;
            if (!isOriginClient && !string.IsNullOrEmpty(cmd.ItemKey))
            {
                ItemBase item = ItemBase.GetItem(cmd.ItemKey, 1);
                if (item != null && PlayData.Gold >= cmd.Price)
                {
                    PlayData.Gold -= cmd.Price;
                    if (PartyInventory.InvenM != null)
                    {
                        PartyInventory.InvenM.AddNewItem(item);
                    }
                }
            }

            if (CoopLobbyUI.Instance != null)
            {
                string displayName = cmd.ItemKey;
                try
                {
                    ItemBase temp = ItemBase.GetItem(cmd.ItemKey, 1);
                    if (temp != null && !string.IsNullOrEmpty(temp.GetName)) displayName = temp.GetName;
                }
                catch { }
                CoopLobbyUI.Instance.ShowToast($"[共享商店] {cmd.BuyerName} 花费 {cmd.Price}G 购买了「{displayName}」", 3.5f);
            }
        }

        private void ExecuteRelicConfirm(RelicConfirmPayload cmd)
        {
            if (cmd == null) return;
            _router.ActiveRelicVotes.Clear();

            SelectItemUI ui = UnityEngine.Object.FindObjectOfType<SelectItemUI>();
            if (ui == null) return;

            RandomItemBtn[] buttons = ui.GetComponentsInChildren<RandomItemBtn>();
            if (buttons != null && cmd.OptionIndex >= 0 && cmd.OptionIndex < buttons.Length && buttons[cmd.OptionIndex] != null)
            {
                buttons[cmd.OptionIndex].OnPointerClick();
            }
        }
    }
}
