using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Joey_7_4 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(BChar.GetStat.HIT_DOT + 100f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BattleEnemy battleEnemy = BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main);
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Joey_T_2, BChar);
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Joey_T_2, BChar);
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Joey_T_2, BChar);
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Joey_T_2, BChar);
		}
	}
}
