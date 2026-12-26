using System.Collections.Generic;

public class S_Prime_12 : Skill_Extended
{
	public override void FixedUpdate()
	{
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsHeal)
			{
				num++;
			}
		}
		APChange = -num;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsHeal)
			{
				list.Add(skill);
			}
		}
		if (list.Count != 0)
		{
			list.Random(BChar.GetRandomClass().Main).NotCount = true;
		}
	}
}
