using System.Collections.Generic;

public class Extended_Public_20 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.MyTeam.partybarrier.BarrierHP += 11 + (4 * BChar.Info.LV - 1);
	}

	public override string DescExtended(string desc)
	{
		return desc.Replace("&a", (11 + 4 * MyChar.LV).ToString());
	}
}
