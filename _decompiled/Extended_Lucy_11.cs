using System.Collections.Generic;
using GameDataEditor;

public class Extended_Lucy_11 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Lucy_11, BattleSystem.instance.AllyTeam.LucyChar);
		BattleSystem.instance.AllyTeam.Draw();
	}
}
