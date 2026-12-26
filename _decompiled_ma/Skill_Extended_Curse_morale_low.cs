using System.Collections.Generic;

public class Skill_Extended_Curse_morale_low : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.MyTeam.AP--;
	}
}
