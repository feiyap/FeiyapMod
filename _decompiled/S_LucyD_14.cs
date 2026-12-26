using System.Collections.Generic;
using GameDataEditor;

public class S_LucyD_14 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		BattleSystem.instance.AllyTeam.AP += 2;
		BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_LucyD_14, BChar);
	}
}
