public class AI_StoryWitch : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			return null;
		}
		if (BattleSystem.instance.TurnNum == 2)
		{
			return null;
		}
		if (BattleSystem.instance.TurnNum == 3)
		{
			return BChar.Skills[0];
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			return BChar.Skills[0];
		}
		return null;
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (BattleSystem.instance.TurnNum == 3)
		{
			return -99;
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			return 99;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}
