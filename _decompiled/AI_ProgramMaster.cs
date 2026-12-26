using System.Collections.Generic;
using GameDataEditor;

public class AI_ProgramMaster : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (ActionCount == 1)
		{
			return BChar.Skills[0];
		}
		if (BattleSystem.instance.TurnNum % 2 == 1)
		{
			if (ActionCount == 0)
			{
				return BChar.Skills[3];
			}
		}
		else if (ActionCount == 0)
		{
			return BChar.Skills[1];
		}
		return base.SkillSelect(ActionCount);
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		return base.TargetSelect(SelectedSkill);
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (BattleSystem.instance.TurnNum == 1 && skill.MySkill.KeyID == GDEItemKeys.Skill_S_ProgramMaster_3)
		{
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}
