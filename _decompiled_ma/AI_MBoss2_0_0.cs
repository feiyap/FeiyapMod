public class AI_MBoss2_0_0 : AI
{
	public int Ready;

	public bool FirstTurn = true;

	public override void Update()
	{
		base.Update();
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (FirstTurn)
		{
			FirstTurn = false;
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (FirstTurn)
		{
			return BChar.Skills[0];
		}
		if (Ready >= 2)
		{
			return BChar.Skills[0];
		}
		if (Ready >= 1)
		{
			return BChar.Skills[2];
		}
		return BChar.Skills[1];
	}
}
