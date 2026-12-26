using System.Collections.Generic;

public class Extended_Lucy_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				Extended_Lucy_3_1 extended = new Extended_Lucy_3_1();
				skill.ExtendedAdd(extended);
			}
		}
	}
}
