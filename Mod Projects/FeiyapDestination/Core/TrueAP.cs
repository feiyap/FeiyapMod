using System;
using DarkTonic.MasterAudio;
using GameDataEditor;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace FeiyapDestination
{
    /// <summary>
    /// 真法力：回合末保留；默认先扣普通、再扣真（部分技能优先真）。
    /// </summary>
    public static class TrueAp
    {
        private static int _TrueAP;

        /// <summary>上一回「等待」是否消耗了法力（含真法力）。</summary>
        public static bool LastWaitUsedMana;

        public static int TrueAP
        {
            get { return _TrueAP; }
            set { SetTrueAP(value); }
        }

        public static int TotalAP
        {
            get
            {
                if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
                {
                    return _TrueAP;
                }
                return BattleSystem.instance.AllyTeam.AP + _TrueAP;
            }
        }

        public static bool PartyHasDestination()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return false;
            }
            foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (bc != null && bc.Info != null && bc.Info.KeyData == FeiyapKeys.Destination)
                {
                    return true;
                }
            }
            return false;
        }

        public static BattleChar FindDestination()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return null;
            }
            foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (bc != null && bc.Info != null && bc.Info.KeyData == FeiyapKeys.Destination)
                {
                    return bc;
                }
            }
            return null;
        }

        public static BattleAlly FindAnyAlly()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return null;
            }
            foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
            {
                BattleAlly ally = bc as BattleAlly;
                if (ally != null)
                {
                    return ally;
                }
            }
            return null;
        }

        /// <summary>清空真法力（战斗开始/结束）。</summary>
        public static void Clear()
        {
            _TrueAP = 0;
            LastFromNormal = 0;
            LastFromTrue = 0;
            LastWaitUsedMana = false;
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
        }

        public static void SetTrueAP(int value)
        {
            _TrueAP = Math.Max(0, value);
            if (_TrueAP > 10)
            {
                _TrueAP = 10;
            }
            if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null
                && BattleSystem.instance.AllyTeam.AP + _TrueAP > 10)
            {
                BattleSystem.instance.AllyTeam.AP = 10 - _TrueAP;
            }
            // 不走 ActWindow.Init，避免晶格动画被整表重置
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
        }

        /// <summary>将普通法力转为真法力。</summary>
        public static void ConvertNormalToTrue(int amount)
        {
            if (BattleSystem.instance == null)
            {
                return;
            }
            for (int i = 0; i < amount && BattleSystem.instance.AllyTeam.AP > 0; i++)
            {
                BattleSystem.instance.AllyTeam.AP--;
                _TrueAP++;
            }
            if (_TrueAP > 10)
            {
                _TrueAP = 10;
            }
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
        }

        public static int LastFromNormal;
        public static int LastFromTrue;

        public static bool LastFullyTrue
        {
            get { return LastFromNormal == 0 && LastFromTrue > 0; }
        }

        private static void RememberSpend(int fromNormal, int fromTrue)
        {
            LastFromNormal = fromNormal;
            LastFromTrue = fromTrue;
        }

        /// <summary>先扣普通，再扣真。返回实际消耗的真法力点数。</summary>
        public static int SpendApNormalThenTrue(BattleAlly ally, int cost)
        {
            if (cost <= 0 || ally == null)
            {
                RememberSpend(0, 0);
                return 0;
            }
            int remain = cost;
            int fromNormal = Math.Min(remain, ally.MyTeam.AP);
            ally.MyTeam.AP -= fromNormal;
            remain -= fromNormal;
            int fromTrue = Math.Min(remain, _TrueAP);
            _TrueAP -= fromTrue;
            RememberSpend(fromNormal, fromTrue);
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
            return fromTrue;
        }

        /// <summary>先扣真，再扣普通。返回消耗的真法力点数。</summary>
        public static int SpendApTrueThenNormal(BattleAlly ally, int cost)
        {
            if (cost <= 0 || ally == null)
            {
                RememberSpend(0, 0);
                return 0;
            }
            int remain = cost;
            int fromTrue = Math.Min(remain, _TrueAP);
            _TrueAP -= fromTrue;
            remain -= fromTrue;
            int fromNormal = Math.Min(remain, ally.MyTeam.AP);
            ally.MyTeam.AP -= fromNormal;
            RememberSpend(fromNormal, fromTrue);
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
            return fromTrue;
        }

        /// <summary>消耗全部真法力，返回消耗点数。</summary>
        public static int SpendAllTrue()
        {
            int spent = _TrueAP;
            _TrueAP = 0;
            RememberSpend(0, spent);
            TrueAp_ActWindow_Patch.RefreshNow(force: true);
            return spent;
        }

        public static bool SkillPrefersTrue(Skill skill)
        {
            if (skill == null)
            {
                return false;
            }
            foreach (Skill_Extended ex in skill.AllExtendeds)
            {
                if (ex is IPreferTrueAp)
                {
                    return true;
                }
            }
            return false;
        }

        public static void OnTrueApConsumed(int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            BattleChar dest = FindDestination();
            if (dest == null || dest.IsDead)
            {
                return;
            }
            for (int i = 0; i < amount; i++)
            {
                dest.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, dest, false, 0, false, -1, false);
            }
        }
    }

    [HarmonyPatch(typeof(BattleAlly))]
    public static class TrueAp_BattleAlly_Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch("UseSkillAfter")]
        public static bool UseSkillAfter_Prefix(BattleAlly __instance, Skill skill)
        {
            if (!TrueAp.PartyHasDestination() || skill == null || skill.FreeUse)
            {
                return true;
            }
            int ap = skill.AP;
            if (skill.UsedApNum < 0)
            {
                skill.UsedApNum = 0;
            }
            if (ap <= 0)
            {
                return true;
            }

            bool preferTrue = TrueAp.SkillPrefersTrue(skill);
            if (preferTrue)
            {
                if (TrueAp.TrueAP <= 0 && __instance.MyTeam.AP >= ap)
                {
                    TrueAp.LastFromNormal = ap;
                    TrueAp.LastFromTrue = 0;
                    return true;
                }
            }
            else
            {
                // 普通优先：仅当普通不足以支付且有真法力时接管
                if (TrueAp.TrueAP <= 0 || __instance.MyTeam.AP >= ap)
                {
                    TrueAp.LastFromNormal = ap;
                    TrueAp.LastFromTrue = 0;
                    return true;
                }
            }

            int trueSpent = preferTrue
                ? TrueAp.SpendApTrueThenNormal(__instance, ap)
                : TrueAp.SpendApNormalThenTrue(__instance, ap);
            skill.UsedApNum = ap;
            TrueAp.OnTrueApConsumed(trueSpent);

            if (skill.BasicSkill && !skill.IsNowCasting)
            {
                __instance.MyBasicSkill.ThisSkillUse = true;
                if (SaveManager.Difficalty == 2)
                {
                    __instance.MyBasicSkill.CoolDownNum = 2;
                    if (__instance.MyBasicSkill.buttonData.BasicOption)
                    {
                        __instance.MyBasicSkill.CoolDownNum--;
                    }
                }
                if (__instance.MyBasicSkill.buttonData.BasicOption)
                {
                    __instance.MyBasicSkill.InActive = true;
                }
            }
            if (!__instance.Dummy && !__instance.IsLucyNoC)
            {
                __instance.WindowAni.SetTrigger("Deselected");
            }
            foreach (IP_SkillUse_Team ip in __instance.IReturn<IP_SkillUse_Team>(null))
            {
                if (ip != null)
                {
                    ip.SkillUseTeam(skill);
                }
            }
            if (skill.OriginalSelectSkill != null)
            {
                if (skill.BasicOption)
                {
                    skill.OriginalSelectSkill.BasicOption = true;
                }
                __instance.UseSkillAfter(skill.OriginalSelectSkill);
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(BattleSystem))]
    public static class TrueAp_BattleSystem_Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch("BattleStart")]
        public static void BattleStart_Prefix()
        {
            TrueAp.Clear();
        }

        [HarmonyPrefix]
        [HarmonyPatch("BattleEnd")]
        public static void BattleEnd_Prefix()
        {
            TrueAp.Clear();
        }
    }

    [HarmonyPatch(typeof(BattleActWindow))]
    public static class TrueAp_ActWindow_Patch
    {
        private static int _lastAp = int.MinValue;
        private static int _lastTrue = int.MinValue;

        public static void RefreshNow(bool force = false)
        {
            if (BattleSystem.instance == null || BattleSystem.instance.ActWindow == null
                || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            if (!TrueAp.PartyHasDestination())
            {
                return;
            }
            RefreshApUi(BattleSystem.instance.ActWindow, BattleSystem.instance.AllyTeam, force);
        }

        private static void RefreshApUi(BattleActWindow window, BattleTeam team, bool force)
        {
            if (window == null || team == null || window.Crystals == null)
            {
                return;
            }
            int trueAp = TrueAp.TrueAP;
            if (!force && team.AP == _lastAp && trueAp == _lastTrue)
            {
                // 仅校正数字，避免反复 SetBool 触发晶格点亮动画
                int totalKeep = team.AP + trueAp;
                if (window.MP != null && window.MP.text != totalKeep.ToString())
                {
                    window.MP.text = totalKeep.ToString();
                }
                return;
            }
            _lastAp = team.AP;
            _lastTrue = trueAp;

            int total = team.AP + trueAp;
            if (window.MP != null)
            {
                window.MP.text = total.ToString();
            }
            for (int i = 0; i < window.Crystals.Length; i++)
            {
                Animator crystal = window.Crystals[i];
                if (crystal == null)
                {
                    continue;
                }
                crystal.SetBool("Lock", team.MAXAP <= i);
                crystal.SetBool("On", total > i);
                crystal.SetBool("Using", false);
                SetCrystalColor(crystal, Color.white);
            }
            int start = team.AP;
            for (int i = 0; i < trueAp; i++)
            {
                int idx = start + i;
                if (idx < 0 || idx >= window.Crystals.Length || window.Crystals[idx] == null)
                {
                    continue;
                }
                SetCrystalColor(window.Crystals[idx], new Color(0.35f, 0.75f, 1f, 1f));
            }
        }

        private static void SetCrystalColor(Animator crystal, Color color)
        {
            if (crystal == null)
            {
                return;
            }
            Image[] images = crystal.GetComponentsInChildren<Image>(true);
            if (images != null)
            {
                for (int i = 0; i < images.Length; i++)
                {
                    if (images[i] != null && images[i].gameObject.name == "On")
                    {
                        images[i].color = color;
                    }
                }
            }
            Transform on = crystal.transform.Find("On");
            if (on != null)
            {
                Image img = on.GetComponent<Image>();
                if (img != null)
                {
                    img.color = color;
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch("Init")]
        [HarmonyPriority(Priority.Last)]
        public static void Init_Postfix(BattleActWindow __instance, BattleTeam Team)
        {
            if (!TrueAp.PartyHasDestination())
            {
                return;
            }
            RefreshApUi(__instance, Team, force: true);
        }

        [HarmonyPostfix]
        [HarmonyPatch("Update")]
        [HarmonyPriority(Priority.Last)]
        public static void Update_Postfix(BattleActWindow __instance)
        {
            if (!TrueAp.PartyHasDestination() || BattleSystem.instance == null)
            {
                return;
            }
            // 仅在数值变化时刷新，避免右侧晶格反复播「点亮」动画
            RefreshApUi(__instance, BattleSystem.instance.AllyTeam, force: false);
        }
    }

    [HarmonyPatch(typeof(SkillButton))]
    public static class TrueAp_SkillButton_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch("Update")]
        [HarmonyPriority(Priority.Last)]
        public static void Update_Postfix(SkillButton __instance)
        {
            if (!TrueAp.PartyHasDestination() || BattleSystem.instance == null || __instance.Myskill == null)
            {
                return;
            }
            if (__instance.Myskill.Master == null || __instance.Myskill.Master.MyTeam != BattleSystem.instance.AllyTeam)
            {
                return;
            }
            int need = __instance.Myskill.AP_OverloadViewOnly;
            if (__instance.Myskill.Master.MyTeam.AP + TrueAp.TrueAP < need)
            {
                return;
            }
            if (__instance.Myskill.Master.GetStat.Stun && !__instance.Myskill.CanUseStun)
            {
                return;
            }
            if (__instance.Myskill.NotAvailable)
            {
                return;
            }
            // 原版仅用普通 AP 判灰；这里用总量重新点亮
            __instance.interactable = true;
            if (__instance.Ani != null && !__instance.IsNowCasting
                && (BattleSystem.instance.SelectedSkill == null
                    || BattleSystem.instance.SelectedSkill == __instance.Myskill))
            {
                __instance.Ani.SetBool("On", true);
            }
        }
    }

    [HarmonyPatch(typeof(WaitButton))]
    public static class TrueAp_WaitButton_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch("Update")]
        [HarmonyPriority(Priority.Last)]
        public static void Update_Postfix(WaitButton __instance)
        {
            if (!TrueAp.PartyHasDestination() || BattleSystem.instance == null)
            {
                return;
            }
            BattleTeam team = BattleSystem.instance.AllyTeam;
            if (team == null)
            {
                return;
            }
            // 等待次数用尽但还有真法力时，允许用法力等待
            if (team.WaitCount == 0 && team.AP == 0 && TrueAp.TrueAP > 0)
            {
                bool noLucyC = PlayData.TSavedata == null || PlayData.TSavedata.Party == null
                    || PlayData.TSavedata.Party.Find(a => a != null && a.KeyData == GDEItemKeys.Character_LucyC) == null;
                if (!noLucyC)
                {
                    return;
                }
                CanvasGroup cg = __instance.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
                if (__instance.Ani != null)
                {
                    __instance.Ani.SetBool("Disable", false);
                }
                if (__instance.Num != null)
                {
                    __instance.Num.gameObject.SetActive(false);
                    if (__instance.Num.transform.parent != null)
                    {
                        __instance.Num.transform.parent.gameObject.SetActive(true);
                    }
                }
                if (__instance.ManaObj != null)
                {
                    __instance.ManaObj.SetActive(true);
                }
                if (__instance.Icon != null)
                {
                    __instance.Icon.color = Color.red;
                }
                if (__instance.ManaText != null)
                {
                    __instance.ManaText.color = Color.red;
                }
                if (__instance.Effect != null && cg != null)
                {
                    __instance.Effect.SetActive(cg.interactable);
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch("WaitAct")]
        public static bool WaitAct_Prefix(WaitButton __instance)
        {
            if (!TrueAp.PartyHasDestination() || BattleSystem.instance == null)
            {
                return true;
            }
            if (BattleSystem.instance.TargetSelecting)
            {
                BattleSystem.instance.TargetSelectCancel();
            }
            if (BattleSystem.instance.ActWindow == null || !BattleSystem.instance.ActWindow.On)
            {
                return false;
            }

            BattleTeam team = BattleSystem.instance.AllyTeam;
            // 仍有等待次数：交给原版（不耗法力）
            if (team.WaitCount >= 1)
            {
                TrueAp.LastWaitUsedMana = false;
                return true;
            }

            bool hasLucyC = PlayData.TSavedata != null && PlayData.TSavedata.Party != null
                && PlayData.TSavedata.Party.Find(a => a != null && a.KeyData == GDEItemKeys.Character_LucyC) != null;
            if (hasLucyC)
            {
                return false;
            }

            // 普通+真 都不足以等待
            if (team.AP + TrueAp.TrueAP < 1)
            {
                return false;
            }

            BattleAlly ally = TrueAp.FindAnyAlly();
            if (ally == null)
            {
                return false;
            }

            int trueSpent = TrueAp.SpendApNormalThenTrue(ally, 1);
            TrueAp.OnTrueApConsumed(trueSpent);
            TrueAp.LastWaitUsedMana = true;

            team.TurnUseWaitNum++;
            team.TurnActionNum++;
            MasterAudio.PlaySound("WaitButton");
            foreach (IP_WaitButton ip in BattleSystem.instance.IReturn<IP_WaitButton>())
            {
                if (ip != null)
                {
                    ip.UseWaitButton();
                }
            }
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyTurn(false));
            return false;
        }
    }
}
