public class AI_Animatronics : AI
{
	public bool Flag;

	public override Skill SkillSelect(int ActionCount)
	{
		if (!Flag)
		{
			Flag = true;
			return BChar.Skills[1];
		}
		Flag = false;
		return BChar.Skills[0];
	}
}
