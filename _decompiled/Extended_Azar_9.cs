using System.Collections.Generic;

public class Extended_Azar_9 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				Azar_Ex_0.Add(skill, BChar);
			}
		}
	}
}
