using System.Collections.Generic;

public class S_Phoenix_12 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", (PlayData.TSavedata.PhoenixKick * 4).ToString()).Replace("&b", "4");
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = 0;
		if (MySkill.FreeUse)
		{
			SkillBasePlus.Target_BaseDMG = PlayData.TSavedata.PhoenixKick * 4;
		}
		PlayData.TSavedata.PhoenixKick++;
	}
}
