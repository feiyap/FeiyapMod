using System;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.Net;
using HarmonyLib;
using UnityEngine;

namespace ChronoArkATBCoop.Patches
{
    /// <summary>
    /// 原版统一公共手牌与固定技能的行动条权限过滤、悬停落点预览、联机意图广播与交换/选牌弹窗同步
    /// </summary>
    public static class HandPermissionPatches
    {
        [HarmonyPatch(typeof(SkillButton), nameof(SkillButton.Click))]
        public static class SkillButtonPopupSyncPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(SkillButton __instance)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                if (router == null || !router.IsCoopActive || router.IsExecutingApprovedCommand || __instance == null)
                {
                    return true;
                }
                if (__instance.ClickDelegate != null && SelectSkillList.ButtonList != null && SelectSkillList.ButtonList.Count > 0 && __instance.Myskill != null)
                {
                    int idx = SelectSkillList.ButtonList.IndexOf(__instance.Myskill);
                    if (idx >= 0)
                    {
                        AtbBattleController ctrl = AtbBattleController.Instance;
                        router.SubmitCommand(NetMsgType.CmdPopupChoice, new CmdPopupChoicePayload
                        {
                            ActorSlot = ctrl != null && ctrl.CurrentActiveTrack != null ? ctrl.CurrentActiveTrack.SlotIndex : 0,
                            PopupKind = "SelectSkillList",
                            OptionIndex = idx,
                            ItemOrSkillKey = __instance.Myskill != null && __instance.Myskill.MySkill != null ? __instance.Myskill.MySkill.KeyID : string.Empty
                        });
                        return false;
                    }
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(SkillButton), nameof(SkillButton.UseWaste))]
        public static class SkillButtonExchangeSyncPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(SkillButton __instance)
            {
                HostAuthorityRouter router = HostAuthorityRouter.Instance;
                BattleSystem bs = BattleSystem.instance;
                if (router == null || !router.IsCoopActive || router.IsExecutingApprovedCommand || bs == null || __instance == null || __instance.Myskill == null)
                {
                    return true;
                }
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsLocalPlayersTurn)
                {
                    return false;
                }
                int handIdx = bs.AllyTeam != null && bs.AllyTeam.Skills != null ? bs.AllyTeam.Skills.IndexOf(__instance.Myskill) : -1;
                router.SubmitCommand(NetMsgType.CmdExchange, new CmdExchangePayload
                {
                    ActorSlot = ctrl.CurrentActiveTrack.SlotIndex,
                    HandIndex = handIdx,
                    SkillKey = __instance.Myskill.MySkill != null ? __instance.Myskill.MySkill.KeyID : string.Empty
                });
                return false;
            }
        }
        [HarmonyPatch(typeof(SkillButton), nameof(SkillButton.Update))]
        public static class SkillButtonUpdatePatch
        {
            [HarmonyPostfix]
            public static void Postfix(SkillButton __instance)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance == null || !__instance.isBattleMainSkills || __instance.IsNowCasting)
                {
                    return;
                }

                // 目标选择态（例如指向某张手牌的技能）保留原版可选逻辑，仅过滤主动出牌权限
                if (BattleSystem.instance != null && BattleSystem.instance.TargetSelecting)
                {
                    return;
                }

                bool allowed = ctrl.CanInteractSkill(__instance.Myskill);
                if (!allowed)
                {
                    __instance.interactable = false;
                    if (__instance.Ani != null && __instance.gameObject.activeSelf)
                    {
                        __instance.Ani.SetBool("On", false);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(SkillButton), nameof(SkillButton.OnPointerEnter), new Type[0])]
        public static class SkillButtonPointerEnterPatch
        {
            [HarmonyPostfix]
            public static void Postfix(SkillButton __instance)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance == null || !__instance.isBattleMainSkills || __instance.IsNowCasting)
                {
                    return;
                }
                if (__instance.interactable && __instance.Myskill != null)
                {
                    ctrl.SetHoverPreview(__instance.Myskill);
                }
                if (HostAuthorityRouter.Instance != null && HostAuthorityRouter.Instance.IsCoopActive && __instance.Myskill != null && __instance.Myskill.MySkill != null)
                {
                    HostAuthorityRouter.Instance.SendHoverIntent(NetTargetKind.HandSkill, -1, $"预览卡牌「{__instance.Myskill.MySkill.Name}」");
                }
            }
        }

        [HarmonyPatch(typeof(SkillButton), nameof(SkillButton.OnPointerExit), new Type[0])]
        public static class SkillButtonPointerExitPatch
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl != null)
                {
                    ctrl.ClearHoverPreview();
                }
                if (HostAuthorityRouter.Instance != null && HostAuthorityRouter.Instance.IsCoopActive)
                {
                    HostAuthorityRouter.Instance.SendHoverIntent(NetTargetKind.None, -1, string.Empty);
                }
            }
        }

        [HarmonyPatch(typeof(BasicSkill), "Update")]
        public static class BasicSkillUpdatePatch
        {
            [HarmonyPostfix]
            public static void Postfix(BasicSkill __instance)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance == null || __instance.buttonData == null)
                {
                    return;
                }

                if (BattleSystem.instance != null && BattleSystem.instance.TargetSelecting)
                {
                    return;
                }

                bool allowed = ctrl.CanInteractSkill(__instance.buttonData);
                if (!allowed)
                {
                    __instance.interactable = false;
                    if (__instance.MainAni != null && __instance.gameObject.activeSelf)
                    {
                        __instance.MainAni.SetBool("Enable", false);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(BasicSkill), nameof(BasicSkill.PointerEnter))]
        public static class BasicSkillPointerEnterPatch
        {
            [HarmonyPostfix]
            public static void Postfix(BasicSkill __instance)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl == null || !ctrl.IsActive || __instance == null || !__instance.interactable)
                {
                    return;
                }
                ctrl.SetHoverPreview(__instance.buttonData);
            }
        }

        [HarmonyPatch(typeof(BasicSkill), nameof(BasicSkill.PointerExit))]
        public static class BasicSkillPointerExitPatch
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                if (ctrl != null)
                {
                    ctrl.ClearHoverPreview();
                }
            }
        }
    }
}
