using System.Collections.Generic;

public class Extended_Lucy_D_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				list.Add(skill);
			}
		}
		foreach (Skill item in list)
		{
			item.Delete();
		}
		BattleSystem.instance.AllyTeam.Draw(4);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		APChange = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				APChange--;
			}
		}
	}
}
