using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_PharosDPS_T_2 : Skill_Extended, IP_TargetAI
{
	private bool flag;

	public IEnumerator Attack()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		BChar.ParticleOut(MySkill, BattleSystem.instance.AllyTeam.FindChar_HighHP());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (!flag)
		{
			BattleSystem.instance.StartCoroutine(Attack());
			flag = true;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		flag = false;
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		return new List<BattleChar> { BattleSystem.instance.AllyTeam.FindChar_LowHP() };
	}

	public override void TurnUpdate()
	{
		base.TurnUpdate();
	}
}
