using System.Collections.Generic;

public class TutorialSandbag : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 3 || BattleSystem.instance.TurnNum == 6)
		{
			return null;
		}
		if (BattleSystem.instance.TurnNum == 4 || BattleSystem.instance.TurnNum == 5 || BattleSystem.instance.TurnNum == 7)
		{
			BChar.Skills[1].ExtendedAdd(new Extended_100Hit());
			return BChar.Skills[1];
		}
		BChar.Skills[0].ExtendedAdd(new Extended_100Hit());
		return BChar.Skills[0];
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (BattleSystem.instance.TurnNum == 1 || BattleSystem.instance.TurnNum == 2)
		{
			return 99;
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			return 2;
		}
		if (BattleSystem.instance.TurnNum == 5)
		{
			return 0;
		}
		if (BattleSystem.instance.TurnNum == 7)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			return new List<BattleChar> { BattleSystem.instance.AllyTeam.AliveChars[0] };
		}
		if (BattleSystem.instance.TurnNum == 2)
		{
			return new List<BattleChar> { BattleSystem.instance.AllyTeam.AliveChars[1] };
		}
		return base.TargetSelect(SelectedSkill);
	}
}
