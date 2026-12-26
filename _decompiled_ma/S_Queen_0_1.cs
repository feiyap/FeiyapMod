using System.Collections.Generic;

public class S_Queen_0_1 : Skill_Extended
{
	public BattleChar Targetsave;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", (Targetsave == null) ? "null" : Targetsave.Info.Name).Replace("&b", ((int)(BChar.GetStat.reg * 0.2f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SkillBasePlus.Target_BaseHeal = 0;
		if (Targetsave != null && Targets[0] == Targetsave)
		{
			SkillBasePlus.Target_BaseHeal = (int)(BChar.GetStat.reg * 0.2f);
		}
	}
}
