using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 银碗盛雪：普通法力全转真；银碗与大死一番由 SE_S 施加。
    /// </summary>
    public class S_FeiyapDestination_Rare_1 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance != null)
            {
                int ap = BattleSystem.instance.AllyTeam.AP;
                TrueAp.ConvertNormalToTrue(ap);
            }
        }
    }
}
