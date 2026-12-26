using System.Collections.Generic;
using GameDataEditor;

public class S_LucyD_21_SwimDLC : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(3);
		BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_LucyD_21_SwimDLC, BChar);
	}
}
