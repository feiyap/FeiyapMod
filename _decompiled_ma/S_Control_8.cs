using System.Collections.Generic;
using GameDataEditor;

public class S_Control_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
	}
}
