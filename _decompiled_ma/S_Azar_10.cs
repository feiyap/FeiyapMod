using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Azar_10 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Azar_Ex_0) != null)
		{
			BattleSystem.DelayInput(PlusAttack(Targets[0]));
		}
	}

	public IEnumerator PlusAttack(BattleChar hit)
	{
		yield return new WaitForSecondsRealtime(0.3f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_10, BChar, BChar.MyTeam);
		if (BChar != null && !BChar.Dummy && !BChar.IsDead)
		{
			if (!hit.IsDead)
			{
				BChar.ParticleOut(MySkill, skill, hit);
			}
			else if (BattleSystem.instance.EnemyList.Count > 0)
			{
				BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
			}
		}
	}
}
