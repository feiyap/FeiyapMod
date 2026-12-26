using System.Collections.Generic;

public class AI_Fugitive : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 20f)
		{
			return BChar.Skills[2];
		}
		return new List<Skill>
		{
			BChar.Skills[0],
			BChar.Skills[1]
		}.Random(BChar.GetRandomClass().SkillSelect);
	}
}
