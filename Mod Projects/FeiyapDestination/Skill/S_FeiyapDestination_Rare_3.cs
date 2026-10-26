using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 無我夢中：战斗开始置顶；無我由 SE_S 施加。
    /// </summary>
    public class S_FeiyapDestination_Rare_3 : Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (Skills_Deck == null || this.MySkill == null)
            {
                return;
            }
            if (Skills_Deck.Contains(this.MySkill))
            {
                Skills_Deck.Remove(this.MySkill);
                Skills_Deck.Insert(0, this.MySkill);
            }
        }
    }
}
