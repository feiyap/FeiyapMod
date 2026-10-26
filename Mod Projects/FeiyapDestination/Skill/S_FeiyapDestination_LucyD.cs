using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 三碗半：抽 2 并回复 2 法力；每次使用费用 +1。
    /// </summary>
    public class S_FeiyapDestination_LucyD : Skill_Extended
    {
        public int BattleUses;

        public override void Init()
        {
            base.Init();
            this.APChange = this.BattleUses;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.APChange = this.BattleUses;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(2);
            BattleSystem.instance.AllyTeam.AP += 2;
            this.BattleUses++;
            this.APChange = this.BattleUses;
        }
    }
}
