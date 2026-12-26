using System.Collections.Generic;
using GameDataEditor;

public class S_Lucy_17 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", (6 + PlayData.TSavedata.StageNum).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Lucy_17_T, MySkill.Master);
	}
}
