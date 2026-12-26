public class AI_TrialofBrave_Enemy : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum % 2 == 1)
		{
			if (ActionCount == 0)
			{
				return BChar.Skills[1];
			}
			return BChar.Skills[0];
		}
		if (ActionCount == 0)
		{
			return BChar.Skills[2];
		}
		return BChar.Skills[3];
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (ActionCount == 0)
		{
			return RandomManager.RandomInt(BChar.GetRandomClass().Speed, 1, 3);
		}
		return 3 + RandomManager.RandomInt(BChar.GetRandomClass().Speed, 0, 2);
	}
}
