using System.Collections.Generic;

public class Extended_Public_30 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", (BChar.GetStat.maxhp / 10).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0] == BChar)
		{
			BChar.Heal(BChar, BChar.GetStat.maxhp / 10, BChar.GetCri());
		}
	}
}
