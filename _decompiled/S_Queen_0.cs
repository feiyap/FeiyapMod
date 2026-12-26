using System.Collections.Generic;

public class S_Queen_0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.5f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Targets[0].Damage(BChar, (int)(BChar.GetStat.reg * 0.5f), Cri: false, Pain: true);
	}
}
