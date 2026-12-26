using System.Collections.Generic;
using GameDataEditor;

public class S_Lucy_33_SwimDLC : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Lucy_33_SwimDLC, BattleSystem.instance.AllyTeam.LucyChar);
	}
}
