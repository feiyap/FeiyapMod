using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 花将散：删除目标技能，抽 2，按费用获得剑圣心。
    /// </summary>
    public class S_FeiyapDestination_7 : Skill_Extended
    {
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            if (Targets == null || Targets.Count == 0 || Targets[0] == null)
            {
                return;
            }
            Skill deleted = Targets[0];
            int ap = deleted.AP;
            BattleChar prefer = deleted.Master;
            deleted.Delete(false);
            if (prefer != null)
            {
                BattleSystem.instance.AllyTeam.CharacterDraw(prefer, null);
                BattleSystem.instance.AllyTeam.CharacterDraw(prefer, null);
            }
            else
            {
                BattleSystem.instance.AllyTeam.Draw(2);
            }
            if (ap > 0)
            {
                SkillUtil.GainKenshin(this.BChar, ap, 2);
            }
        }
    }
}
