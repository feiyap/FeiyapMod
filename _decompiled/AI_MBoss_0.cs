public class AI_MBoss_0 : AI
{
	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (ActionCount == 0)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (ActionCount == 1)
		{
			return BChar.Skills[2];
		}
		return BChar.Skills[RandomManager.RandomInt(BChar.GetRandomClass().SkillSelect, 0, 2)];
	}
}
