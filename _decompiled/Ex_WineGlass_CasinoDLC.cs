using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class Ex_WineGlass_CasinoDLC : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleEnemy battleEnemy = BattleSystem.instance.EnemyList.OrderByDescending((BattleEnemy v) => v.HP).ToList().FirstOrDefault();
		if (!battleEnemy.NullCheck())
		{
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 120);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
