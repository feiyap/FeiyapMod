using System.Collections.Generic;

public class Extended_LucyD_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		MySkill.Master.MyTeam.DiscardCount += 2;
		MySkill.Master.MyTeam.Draw(2);
	}
}
