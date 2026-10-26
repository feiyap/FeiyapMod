using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 叶隐：将最多 3 点普通法力转为真法力；不足部分以莲心补足。
    /// </summary>
    public class S_FeiyapDestination_8 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int before = TrueAp.TrueAP;
            int convert = 3;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.AllyTeam.AP < convert)
                {
                    convert = BattleSystem.instance.AllyTeam.AP;
                }
            }
            TrueAp.ConvertNormalToTrue(convert);
            int gained = TrueAp.TrueAP - before;
            if (gained < 0)
            {
                gained = 0;
            }
            if (gained > 3)
            {
                gained = 3;
            }
            int missing = 3 - gained;
            for (int i = 0; i < missing; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, this.BChar, false, 0, false, 2, false);
            }
        }
    }
}
