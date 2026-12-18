using System.Collections;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.Net;
using ChronoArkATBCoop.UI;
using GameDataEditor;
using HarmonyLib;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Patches
{
    /// <summary>
    /// M4 局外联机补丁：大地图移动跟随、开战种子广播、战后/营火自动存档快照、共享商店播报与公共三选一投票确认
    /// </summary>
    public static class OutOfCombatSyncPatches
    {
        /// <summary>
        /// 大地图位置同步：房主每帧节流广播世界坐标与六边形格子，客机由远程坐标驱动
        /// </summary>
        [HarmonyPatch(typeof(StageSystem), nameof(StageSystem.PlayerCollider))]
        public static class StagePlayerColliderSyncPatch
        {
            [HarmonyPostfix]
            public static void Postfix(StageSystem __instance)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || BattleSystem.instance != null || __instance == null)
                {
                    return;
                }
                if (router.IsHost && FieldSystem.instance != null && FieldSystem.instance.Player != null)
                {
                    router.BroadcastFieldPosition(FieldSystem.instance.Player.transform.position, __instance.PlayerPos);
                }
            }
        }

        /// <summary>
        /// 统一拦截 BattleStartCo（同时覆盖 BattleStart 与 BattleStart_MapEnemy）：
        /// 房主广播遭遇队列与随机种子；客机等待房主开战指令防双端重复触怪
        /// </summary>
        [HarmonyPatch(typeof(FieldSystem), "BattleStartCo")]
        public static class FieldBattleStartSyncPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(
                GDEEnemyQueueData QueueData,
                string MapKey,
                bool curse,
                string RewardKey,
                string Preset,
                bool NomalBattle,
                bool NoGameOver,
                ref IEnumerator __result)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || router.IsExecutingApprovedCommand)
                {
                    return true;
                }

                if (!router.IsHost)
                {
                    __result = EmptyCo();
                    return false;
                }

                int seed = (PlayData.TSavedata != null && PlayData.TSavedata.randomSave != null)
                    ? PlayData.TSavedata.randomSave._seed
                    : 0;

                router.SubmitCommand(NetMsgType.FieldEnterBattle, new FieldEnterBattlePayload
                {
                    QueueKey = QueueData != null ? QueueData.Key : string.Empty,
                    MapKey = MapKey ?? string.Empty,
                    Curse = curse,
                    RewardKey = RewardKey ?? string.Empty,
                    Preset = Preset ?? string.Empty,
                    NormalBattle = NomalBattle,
                    NoGameOver = NoGameOver,
                    RandomSeed = seed
                });

                return true;
            }

            private static IEnumerator EmptyCo()
            {
                yield break;
            }
        }

        /// <summary>
        /// 战斗结束返回大地图后：房主自动广播全量存档快照，保障战利品/血量/背包多端一致
        /// </summary>
        [HarmonyPatch(typeof(FieldSystem), nameof(FieldSystem.BattleEnd))]
        public static class FieldBattleEndSnapshotPatch
        {
            [HarmonyPostfix]
            public static void Postfix(ref IEnumerator __result)
            {
                __result = WrapBattleEnd(__result);
            }

            private static IEnumerator WrapBattleEnd(IEnumerator original)
            {
                while (original != null && original.MoveNext())
                {
                    yield return original.Current;
                }

                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router != null && router.IsCoopActive && router.IsHost)
                {
                    yield return new WaitForSeconds(0.5f);
                    CoopSaveSyncService.BroadcastHostFullSnapshot(CSteamID.Nil);
                }
            }
        }

        /// <summary>
        /// 进入营火时：房主自动落盘并推送联机快照，支持中途退出后下次读档拉好友续玩
        /// </summary>
        [HarmonyPatch(typeof(CampUI), nameof(CampUI.Init))]
        public static class CampAutoSaveSyncPatch
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || !router.IsHost)
                {
                    return;
                }
                try
                {
                    if (SaveManager.savemanager != null)
                    {
                        SaveManager.savemanager.Save();
                    }
                    CoopSaveSyncService.BroadcastHostFullSnapshot(CSteamID.Nil);
                    if (CoopLobbyUI.Instance != null)
                    {
                        CoopLobbyUI.Instance.ShowToast("营火联机检查点已自动存档并同步全队", 3.5f);
                    }
                }
                catch
                {
                }
            }
        }

        /// <summary>
        /// 共享商店购买播报与同步：玩家自由花公共钱包，购后即时同步全队金币与公共背包
        /// </summary>
        [HarmonyPatch(typeof(StoreItemButton), nameof(StoreItemButton.BuyItem))]
        public static class StoreBuySyncPatch
        {
            [HarmonyPrefix]
            public static void Prefix(StoreItemButton __instance, ItemBase Item)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || router.IsExecutingApprovedCommand || __instance == null || Item == null)
                {
                    return;
                }
                if (PlayData.Gold >= __instance.priceNum)
                {
                    router.SubmitCommand(NetMsgType.StorePurchase, new StorePurchasePayload
                    {
                        BuyerName = PartyOwnershipManager.Instance.LocalPlayerName,
                        ItemKey = Item.itemkey,
                        Price = __instance.priceNum
                    });
                }
            }
        }

        /// <summary>
        /// 公共遗物/奖励三选一（SelectItemUI）：客机点击标出推荐投票；房主点击确认并全队同步选中
        /// </summary>
        [HarmonyPatch(typeof(RandomItemBtn), nameof(RandomItemBtn.OnPointerClick))]
        public static class RelicVoteAndConfirmPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(RandomItemBtn __instance)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || router.IsExecutingApprovedCommand || __instance == null || __instance.Main == null)
                {
                    return true;
                }

                RandomItemBtn[] siblings = __instance.Main.GetComponentsInChildren<RandomItemBtn>();
                int idx = -1;
                if (siblings != null)
                {
                    for (int i = 0; i < siblings.Length; i++)
                    {
                        if (siblings[i] == __instance)
                        {
                            idx = i;
                            break;
                        }
                    }
                }
                if (idx < 0) return true;

                if (!router.IsHost)
                {
                    router.SendRelicVote(idx);
                    if (CoopLobbyUI.Instance != null)
                    {
                        CoopLobbyUI.Instance.ShowToast($"已推荐选项 #{idx + 1}，等待房主确认（全员一致时自动确认）", 3f);
                    }
                    return false;
                }

                string itemKey = (__instance.InventoryItems != null && __instance.InventoryItems.Count > 0 && __instance.InventoryItems[0] != null)
                    ? __instance.InventoryItems[0].itemkey
                    : string.Empty;

                router.SubmitCommand(NetMsgType.RelicConfirm, new RelicConfirmPayload
                {
                    OptionIndex = idx,
                    ItemKey = itemKey
                });
                return false;
            }
        }
    }
}
