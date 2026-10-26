using System;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapDestination
{
    /// <summary>
    /// 幾星霜：每经过 1 回合，伤害变为原来的 1.1 倍，并额外施加 1 层剑痕。
    /// </summary>
    public class S_FeiyapDestination_3 : Skill_Extended, IP_PlayerTurn
    {
        public int TurnAge;

        public override void Init()
        {
            base.Init();
            // 需在手牌中响应回合开始以叠成长，故保持 OnePassive=false
            this.RefreshDmg();
        }

        public void Turn()
        {
            this.TurnAge++;
            this.RefreshDmg();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.RefreshDmg();
        }

        private float GrowthMult()
        {
            return Mathf.Pow(1.1f, this.TurnAge);
        }

        private void RefreshDmg()
        {
            // SE 基础 120%；SkillBasePlus 补足到 atk * 1.2 * 1.1^n
            if (this.BChar == null)
            {
                this.SkillBasePlus.Target_BaseDMG = 0;
                return;
            }
            float atk = this.BChar.GetStat.atk;
            int total = (int)(atk * 1.2f * this.GrowthMult());
            int baseOnly = (int)(atk * 1.2f);
            this.SkillBasePlus.Target_BaseDMG = Math.Max(0, total - baseOnly);
        }

        public override void SkillUseSingle(Skill SkillD, System.Collections.Generic.List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.RefreshDmg();
            if (Targets == null || Targets.Count == 0)
            {
                return;
            }
            BattleChar target = Targets[0];
            if (this.TurnAge > 0)
            {
                SkillUtil.ApplyPozhan(target, this.BChar, this.TurnAge);
            }
        }

        public override string DescExtended(string desc)
        {
            int a = 0;
            if (this.BChar != null)
            {
                a = (int)(this.BChar.GetStat.atk * 1.2f * this.GrowthMult());
            }
            return base.DescExtended(desc).Replace("&a", a.ToString());
        }
    }
}
