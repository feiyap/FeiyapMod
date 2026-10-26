using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 斋时雨：全队屏障（残心斩由 SE_T 施加）。
    /// </summary>
    public class S_FeiyapDestination_Rare_2 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets == null)
            {
                return;
            }
            int barrier = SkillUtil.AtkPer(this.BChar, 5f);
            for (int i = 0; i < Targets.Count; i++)
            {
                BattleChar ally = Targets[i];
                if (ally == null || ally.IsDead)
                {
                    continue;
                }
                SkillUtil.AddBarrier(ally, this.BChar, barrier);
            }
        }

        public override string DescExtended(string desc)
        {
            int a = SkillUtil.AtkPer(this.BChar, 5f);
            return base.DescExtended(desc)
                .Replace("&a", a.ToString())
                .Replace("(攻击力的500%)", "<color=#FF7A33>(攻击力的500%)</color>");
        }
    }
}
