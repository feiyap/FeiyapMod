using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_Shotgun_1 : Skill_Extended, IP_DamageTake, IP_PlayerTurn, IP_SkillCastingStart
{
	public int PlusDamage;

	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
		PlusDamage = 0;
		CountingExtedned = true;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Target == BChar)
		{
			PlusDamage += Dmg;
			SkillBasePlus.Target_BaseDMG = PlusDamage;
		}
	}

	public void Turn()
	{
		PlusDamage = 0;
		SkillBasePlus.Target_BaseDMG = PlusDamage;
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(Tempienum());
	}

	public IEnumerator Tempienum()
	{
		yield return new WaitForFixedUpdate();
		PlusDamage = 0;
		SkillBasePlus.Target_BaseDMG = PlusDamage;
	}

	public void SkillCasting(CastingSkill ThisSkill)
	{
		PlusDamage = 0;
		SkillBasePlus.Target_BaseDMG = PlusDamage;
	}
}
