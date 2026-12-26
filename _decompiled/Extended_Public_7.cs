using System.Collections.Generic;

public class Extended_Public_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.MyTeam.AP += 2;
	}
}
