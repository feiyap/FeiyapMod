using System.Collections;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.UI;
using HarmonyLib;
using UnityEngine;

namespace ChronoArkATBCoop.Patches
{
    /// <summary>
    /// 挂接 BattleSystem 大回合生命周期：保留原版大回合回蓝/抽牌/结算，在回合内部由行动条总控接管
    /// </summary>
    [HarmonyPatch(typeof(BattleSystem))]
    public static class BattleLoopPatches
    {
        [HarmonyPatch(nameof(BattleSystem.BattleInit))]
        [HarmonyPostfix]
        public static void BattleInit_Postfix(BattleSystem __instance)
        {
            AtbBattleController ctrl = AtbBattleController.Attach(__instance);
            if (ctrl != null)
            {
                AtbBattleHudUI.Attach(__instance, ctrl);
            }
        }

        [HarmonyPatch("MyTurn")]
        [HarmonyPostfix]
        public static void MyTurn_Postfix(BattleSystem __instance, ref IEnumerator __result)
        {
            __result = WrapMyTurn(__instance, __result);
        }

        private static IEnumerator WrapMyTurn(BattleSystem battle, IEnumerator original)
        {
            while (original != null && original.MoveNext())
            {
                yield return original.Current;
            }

            if (battle != null && !battle.BattleEndBool)
            {
                AtbBattleController ctrl = AtbBattleController.Instance ?? AtbBattleController.Attach(battle);
                if (ctrl != null)
                {
                    ctrl.OnMacroTurnReady();
                }
            }
        }

        [HarmonyPatch(nameof(BattleSystem.EnemyTurn))]
        [HarmonyPrefix]
        public static bool EnemyTurn_Prefix(BattleSystem __instance, bool EndButton, ref IEnumerator __result)
        {
            AtbBattleController ctrl = AtbBattleController.Instance;
            if (ctrl == null || ctrl.Battle != __instance || !ctrl.IsManagedBattle)
            {
                return true;
            }

            // 非结束回合时：屏蔽原版 CastSpeed<=0 自动触发路径，交由行动条撞线 1000 统一触发
            if (!EndButton)
            {
                __result = NoOpEnemyTurn(__instance);
                return false;
            }

            // 结束回合路径：仅允许我们的快进协程清空队列后，或原版强制结束回合标志生效时放行
            bool forceEnd = __instance.ActWindow != null && __instance.ActWindow.TurnEndFlag;
            if (!ctrl.IsAllowingVanillaTurnEnd && !forceEnd)
            {
                __result = EmptyCoroutine();
                return false;
            }

            return true;
        }

        private static IEnumerator NoOpEnemyTurn(BattleSystem battle)
        {
            if (battle == null)
            {
                yield break;
            }
            battle.EnemyCheck = false;
            battle.AllyTeam.OneUpdate();
            yield return battle.StartCoroutine(battle.ActAfter());
        }

        private static IEnumerator EmptyCoroutine()
        {
            yield break;
        }

        [HarmonyPatch(nameof(BattleSystem.TurnEnd))]
        [HarmonyPrefix]
        public static bool TurnEnd_Prefix(BattleSystem __instance)
        {
            AtbBattleController ctrl = AtbBattleController.Instance;
            if (ctrl == null || ctrl.Battle != __instance || !ctrl.IsActive)
            {
                return true;
            }

            if (__instance.CantTurnEnd || __instance.DelayWait || !__instance.ActWindow.On)
            {
                return false;
            }

            // 将原版「结束回合」按钮路由为当前行动角色的「就绪 / 全员就绪快进结算」
            ctrl.RequestReadyCurrentAlly();
            return false;
        }

        [HarmonyPatch(nameof(BattleSystem.ActAfter))]
        [HarmonyPostfix]
        public static void ActAfter_Postfix(BattleSystem __instance, ref IEnumerator __result)
        {
            __result = WrapActAfter(__instance, __result);
        }

        private static IEnumerator WrapActAfter(BattleSystem battle, IEnumerator original)
        {
            while (original != null && original.MoveNext())
            {
                yield return original.Current;
            }

            AtbBattleController ctrl = AtbBattleController.Instance;
            if (ctrl != null && ctrl.Battle == battle && ctrl.IsActive)
            {
                ctrl.OnActAfterFinished();
            }
        }

        [HarmonyPatch(nameof(BattleSystem.BattleEnd))]
        [HarmonyPostfix]
        public static void BattleEnd_Postfix()
        {
            if (AtbBattleHudUI.Instance != null)
            {
                Object.Destroy(AtbBattleHudUI.Instance.gameObject);
            }
        }
    }
}
