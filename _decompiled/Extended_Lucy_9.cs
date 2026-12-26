using System.Collections.Generic;
using GameDataEditor;

public class Extended_Lucy_9 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Lucy_9, BattleSystem.instance.AllyTeam.LucyChar);
	}
}
