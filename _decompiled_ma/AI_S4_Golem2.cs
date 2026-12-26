using System.Collections.Generic;

public class AI_S4_Golem2 : AI
{
	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (ActionCount == 0)
		{
			return 99;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind("SkillExtended_S4_Golem2_Ex_0") != null)
			{
				list.Add(skill.Master);
				return list;
			}
		}
		return base.TargetSelect(SelectedSkill);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		return base.SkillSelect(ActionCount);
	}
}
