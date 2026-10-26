using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapDestination
{
    /// <summary>
    /// 無我夢中：输出延长莲心/剑圣心；防御拦截后免费打出胧夜舟（或残心斩时改为枯山水）。
    /// </summary>
    public class B_FeiyapDestination_Muga : Buff, IP_PlayerTurn, IP_DamageTake, IP_TargetedAlly
    {
        public bool usedThisTurn;

        public bool IsOffenseMode
        {
            get
            {
                P_FeiyapDestination p = this.BChar != null ? this.BChar.Info.Passive as P_FeiyapDestination : null;
                return p == null || p.CurrentJob == JobMode.Offense;
            }
        }

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.usedThisTurn = false;
        }

        public void Turn()
        {
            this.usedThisTurn = false;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!this.IsOffenseMode)
            {
                return;
            }
            this.KeepBuffTime(ModItemKeys.Buff_B_FeiyapDestination_Lianxin);
            this.KeepBuffTime(ModItemKeys.Buff_B_FeiyapDestination_Kenshin);
        }

        private void KeepBuffTime(string key)
        {
            if (!this.BChar.BuffFind(key, false))
            {
                return;
            }
            Buff b = this.BChar.BuffReturn(key, false);
            if (b == null || b.StackInfo == null)
            {
                return;
            }
            for (int i = 0; i < b.StackInfo.Count; i++)
            {
                if (b.StackInfo[i].RemainTime > 0 && b.StackInfo[i].RemainTime < 99)
                {
                    b.StackInfo[i].RemainTime = 99;
                }
            }
        }

        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            // 防御拦截主要由莲心处理；此处不重复拦截
            yield break;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (this.IsOffenseMode || this.usedThisTurn || Dmg <= 0)
            {
                return;
            }
            P_FeiyapDestination p = this.BChar.Info.Passive as P_FeiyapDestination;
            // 拦截后 PendingInterceptReduce 会被清空；若本帧刚被清空也视为拦截后
            if (p == null)
            {
                return;
            }
            // 被命中且本回合尚未触发：视为拦截/承伤后的反击窗口
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            this.usedThisTurn = true;
            BattleSystem.DelayInput(this.CoAfterIntercept(User));
        }

        private IEnumerator CoAfterIntercept(BattleChar attacker)
        {
            yield return new WaitForSecondsRealtime(0.15f);
            if (this.BChar == null || this.BChar.IsDead)
            {
                yield break;
            }
            // 有残心斩：消耗并获得枯山水
            if (this.BChar.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Zanxin, false))
            {
                Buff zx = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Zanxin, false);
                if (zx != null)
                {
                    zx.SelfDestroy();
                }
                SkillUtil.AddKushanshuiToHand(this.BChar);
                yield break;
            }
            // 否则免费打出胧夜舟
            BattleChar target = attacker;
            if (target == null || target.IsDead || target.Info.Ally)
            {
                if (BattleSystem.instance != null && BattleSystem.instance.EnemyTeam.AliveChars.Count > 0)
                {
                    target = BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main);
                }
            }
            if (target == null || target.IsDead)
            {
                yield break;
            }
            Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_FeiyapDestination_0, this.BChar, this.BChar.MyTeam);
            skill.FreeUse = true;
            skill.PlusHit = true;
            yield return BattleSystem.instance.ForceAction(skill, target, false, false, true, null);
            yield break;
        }
    }
}
