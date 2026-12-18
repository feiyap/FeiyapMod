using System;
using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.Net;
using HarmonyLib;

namespace ChronoArkATBCoop.Patches
{
    /// <summary>
    /// 捕获出牌基础行动条代价、联机房主权威拦截、玩家倒计时入轨、敌方多动红点入轨与原版延迟倒计时转推条
    /// </summary>
    public static class SkillExecutionPatches
    {
        private static bool ShouldInterceptForCoopAuthority()
        {
            HostAuthorityRouter router = HostAuthorityRouter.Instance;
            return router != null && router.IsCoopActive && !router.IsExecutingApprovedCommand;
        }

        private static CmdPlaySkillPayload BuildPlaySkillPayload(BattleSystem bs, NetTargetKind targetKind, int targetIndex)
        {
            AtbBattleController ctrl = AtbBattleController.Instance;
            Skill s = bs.SelectedSkill;
            int handIdx = -1;
            if (!s.BasicSkill && bs.AllyTeam != null && bs.AllyTeam.Skills != null)
            {
                handIdx = bs.AllyTeam.Skills.IndexOf(s);
            }
            return new CmdPlaySkillPayload
            {
                ActorSlot = ctrl != null && ctrl.CurrentActiveTrack != null ? ctrl.CurrentActiveTrack.SlotIndex : 0,
                IsBasicSkill = s.BasicSkill,
                HandIndex = handIdx,
                SkillKey = s.MySkill != null ? s.MySkill.KeyID : string.Empty,
                TargetKind = targetKind,
                TargetIndex = targetIndex
            };
        }

        [HarmonyPatch(typeof(BattleSystem), nameof(BattleSystem.SkillTargetAdd), new Type[] { typeof(BattleChar) })]
        public static class SkillTargetAddCharPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(BattleSystem __instance, BattleChar Target)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance.SelectedSkill == null)
                {
                    return true;
                }
                if (!BattleSystem.IsSelect(Target, __instance.SelectedSkill))
                {
                    return true;
                }

                if (ShouldInterceptForCoopAuthority())
                {
                    NetTargetKind tk = NetTargetKind.None;
                    int idx = -1;
                    if (Target is BattleEnemy be && __instance.EnemyList != null)
                    {
                        tk = NetTargetKind.Enemy;
                        idx = __instance.EnemyList.IndexOf(be);
                    }
                    else if (Target is BattleAlly ba && __instance.AllyList != null)
                    {
                        tk = NetTargetKind.Ally;
                        idx = __instance.AllyList.IndexOf(ba);
                    }
                    CmdPlaySkillPayload payload = BuildPlaySkillPayload(__instance, tk, idx);
                    __instance.TargetSelectCancel();
                    HostAuthorityRouter.Instance.SubmitCommand(NetMsgType.CmdPlaySkill, payload);
                    return false;
                }

                ctrl.CapturePendingSkillPlay(__instance.SelectedSkill);
                return true;
            }
        }

        [HarmonyPatch(typeof(BattleSystem), nameof(BattleSystem.SkillTargetAdd), new Type[] { typeof(Skill) })]
        public static class SkillTargetAddSkillPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(BattleSystem __instance, Skill Target)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance.SelectedSkill == null)
                {
                    return true;
                }

                if (ShouldInterceptForCoopAuthority())
                {
                    int idx = (__instance.AllyTeam != null && __instance.AllyTeam.Skills != null && Target != null)
                        ? __instance.AllyTeam.Skills.IndexOf(Target)
                        : -1;
                    CmdPlaySkillPayload payload = BuildPlaySkillPayload(__instance, idx >= 0 ? NetTargetKind.HandSkill : NetTargetKind.None, idx);
                    __instance.TargetSelectCancel();
                    HostAuthorityRouter.Instance.SubmitCommand(NetMsgType.CmdPlaySkill, payload);
                    return false;
                }

                ctrl.CapturePendingSkillPlay(__instance.SelectedSkill);
                return true;
            }
        }

        [HarmonyPatch(typeof(BattleSystem), nameof(BattleSystem.CastEnqueue))]
        public static class CastEnqueuePatch
        {
            [HarmonyPostfix]
            public static void Postfix(BattleSystem __instance)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance.CastSkills == null || __instance.CastSkills.Count == 0)
                {
                    return;
                }
                CastingSkill latest = __instance.CastSkills[__instance.CastSkills.Count - 1];
                ctrl.RegisterAllyCountdown(latest);
            }
        }

        [HarmonyPatch(typeof(BattleSystem), nameof(BattleSystem.EnemyCastEnqueue))]
        public static class EnemyCastEnqueuePatch
        {
            [HarmonyPostfix]
            public static void Postfix(CastingSkill __result)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || __result == null)
                {
                    return;
                }
                ctrl.RegisterEnemyCast(__result);
            }
        }

        [HarmonyPatch(typeof(CastingSkill), nameof(CastingSkill.CastSpeed), MethodType.Setter)]
        public static class CastingSkillSpeedDelayPatch
        {
            [HarmonyPrefix]
            public static void Prefix(CastingSkill __instance, out int __state)
            {
                __state = __instance != null ? __instance.CastSpeed : 0;
            }

            [HarmonyPostfix]
            public static void Postfix(CastingSkill __instance, int __state)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance == null)
                {
                    return;
                }
                int newSpeed = __instance.CastSpeed;
                if (newSpeed > __state)
                {
                    ctrl.OnEnemyCastSpeedChanged(__instance, __state, newSpeed);
                }
            }
        }
    }
}
