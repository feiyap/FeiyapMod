using System.Collections.Generic;

public class TutorialSandbag2 : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 7 || BattleSystem.instance.TurnNum == 6)
		{
			return null;
		}
		BChar.Skills[1].ExtendedAdd(new Extended_100Hit());
		return BChar.Skills[1];
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (BattleSystem.instance.TurnNum == 4)
		{
			return 3;
		}
		if (BattleSystem.instance.TurnNum == 5)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		return base.TargetSelect(SelectedSkill);
	}
}
