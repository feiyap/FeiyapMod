using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_MBoss2_1_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_MBoss2_1_2, BChar);
	}
}
