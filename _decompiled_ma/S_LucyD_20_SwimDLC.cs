using System.Collections.Generic;
using GameDataEditor;

public class S_LucyD_20_SwimDLC : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(3);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BattleSystem.instance.DummyChar);
		}
		BattleSystem.instance.AllyTeam.AP++;
	}
}
