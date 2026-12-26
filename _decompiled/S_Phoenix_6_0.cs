using System.Collections.Generic;

public class S_Phoenix_6_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.Heal(BChar, (int)((float)BChar.GetStat.maxhp * 0.2f), BChar.GetCri(), Force: true);
	}
}
