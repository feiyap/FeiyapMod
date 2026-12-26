using System.Collections.Generic;

public class Extended_Public_19 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.MyTeam.partybarrier.BarrierHP += 6 + 3 * BChar.Info.LV;
	}

	public override string DescExtended(string desc)
	{
		int num = 0;
		num = ((MyChar == null) ? 1 : MyChar.LV);
		return desc.Replace("&a", (6 + 3 * num).ToString());
	}
}
