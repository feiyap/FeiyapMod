using System.Collections.Generic;

public class S_Queen_2 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.33f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseHeal = 0;
		if (Targets[0].HP <= Targets[0].GetStat.maxhp / 2)
		{
			SkillBasePlus.Target_BaseHeal = (int)(BChar.GetStat.reg * 0.33f);
		}
	}
}
