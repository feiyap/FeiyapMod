public class Boss_Pope_AI : AI
{
	public int Turn;

	public int Num;

	public override Skill SkillSelect(int ActionCount)
	{
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 70f && Turn <= 0 && ActionCount == 0)
		{
			Turn = 1;
			return BChar.Skills[0];
		}
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 70f && ActionCount == 0)
		{
			Turn--;
		}
		if (Num == 0)
		{
			Num++;
			return BChar.Skills[1];
		}
		if (Num == 1)
		{
			Num++;
			return BChar.Skills[2];
		}
		Num = 0;
		return BChar.Skills[3];
	}
}
