using System.Collections.Generic;
using GameDataEditor;

public class S_Control_4 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.4f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Control_4_T, BChar);
	}
}
