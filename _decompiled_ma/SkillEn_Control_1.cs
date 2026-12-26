using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Control_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		CanUseStun = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
