using System.Collections.Generic;
using GameDataEditor;

public class AI_DorchiX : AI
{
	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		List<BattleChar> list = new List<BattleChar>();
		BattleChar battleChar = null;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_DorchiX_0_T))
			{
				battleChar = ally;
				list.Add(battleChar);
				break;
			}
		}
		if (battleChar == null)
		{
			return base.TargetSelect(SelectedSkill);
		}
		return list;
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			return BChar.Skills[0];
		}
		return base.SkillSelect(ActionCount);
	}
}
