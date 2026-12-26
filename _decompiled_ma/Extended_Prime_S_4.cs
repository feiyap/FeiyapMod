using System.Collections.Generic;

public class Extended_Prime_S_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.partybarrier.BarrierHP += (int)((float)BChar.GetStat.maxhp * 0.5f);
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.5f)).ToString());
	}
}
