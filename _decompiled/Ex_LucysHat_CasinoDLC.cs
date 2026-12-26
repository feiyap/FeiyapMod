using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_LucysHat_CasinoDLC : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusSkillPerFinal.Damage = 30;
		PlusSkillPerFinal.Heal = 30;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		MainBuff.SelfDestroy();
	}
}
