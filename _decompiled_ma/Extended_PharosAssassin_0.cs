using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_PharosAssassin_0 : Skill_Extended
{
	private bool flag;

	public IEnumerator Attack(BattleChar hit)
	{
		yield return new WaitForSecondsRealtime(0.5f);
		if (hit.IsDead)
		{
			BChar.ParticleOut(MySkill, BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main));
		}
		else
		{
			BChar.ParticleOut(MySkill, hit);
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (!flag)
		{
			BattleSystem.instance.StartCoroutine(Attack(hit));
			flag = true;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		flag = false;
	}
}
