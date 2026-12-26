using System.Collections.Generic;

public class Extended_RandomDiscard : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if ((BChar.MyTeam.Skills.Count == 1 && BChar.MyTeam.Skills[0] == SkillD) || BChar.MyTeam.Skills.Count < 1)
		{
			return;
		}
		do
		{
			Skill skill = BChar.MyTeam.Skills.Random(BChar.GetRandomClass().Main);
			if (skill != SkillD)
			{
				skill.Delete();
				break;
			}
		}
		while (BChar.MyTeam.Skills.Count > 1);
	}
}
