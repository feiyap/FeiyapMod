using System.Collections.Generic;

public class S_Lucy_16 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill && skill.AP > num)
			{
				num = skill.AP;
			}
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2 != MySkill && skill2.AP == num)
			{
				list.Add(skill2);
			}
		}
		foreach (Skill item in list)
		{
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(item.Master, item));
		}
	}
}
