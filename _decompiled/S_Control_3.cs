using System.Collections.Generic;
using GameDataEditor;

public class S_Control_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw(2);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
