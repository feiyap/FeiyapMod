using System.Collections.Generic;
using GameDataEditor;

public class AI_Boss_Reaper : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (ActionCount == 1)
		{
			return BChar.Skills[0];
		}
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			return BChar.Skills[3];
		}
		List<Skill> list = new List<Skill>();
		list.Add(BChar.Skills[1]);
		list.Add(BChar.Skills[2]);
		return SkillRandomSelect(list);
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_Boss_Reaper_0)
		{
			List<BattleChar> list = new List<BattleChar>();
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill.ExtendedFind("SkillExtended_Reaper_Ex_0") != null)
				{
					list.Add(skill.Master);
					return list;
				}
			}
		}
		return base.TargetSelect(SelectedSkill);
	}
}
