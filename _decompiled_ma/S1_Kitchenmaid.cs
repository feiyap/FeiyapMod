public class S1_Kitchenmaid : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (ActionCount == 0)
		{
			return BChar.Skills[0];
		}
		return BChar.Skills[1];
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (OriginSpeed <= 0)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}
