using System.Collections.Generic;
using GameDataEditor;

public class S_Whetstone : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Whetstone, BattleSystem.instance.AllyTeam.LucyChar);
	}
}
