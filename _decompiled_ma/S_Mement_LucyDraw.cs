using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_LucyDraw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw();
		BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_Mement_LucyDraw_T, BChar);
		base.SkillUseSingle(SkillD, Targets);
	}
}
