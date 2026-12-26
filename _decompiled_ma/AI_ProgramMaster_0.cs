public class AI_ProgramMaster_0 : AI
{
	public int WaitNum;

	public override Skill SkillSelect(int ActionCount)
	{
		if (WaitNum < 1)
		{
			WaitNum++;
			return BChar.Skills[0];
		}
		return BChar.Skills[1];
	}
}
