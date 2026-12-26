using System.Collections.Generic;

public class S_Phoenix_7 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.33f)).ToString()).Replace("&b", ((int)((float)BChar.GetStat.maxhp * 0.33f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].Damage(BChar, (int)((float)BChar.GetStat.maxhp * 0.33f), Cri: false, Pain: true);
		BChar.Heal(BChar, (int)((float)BChar.GetStat.maxhp * 0.33f), BChar.GetCri(), Force: true);
	}
}
