using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_LucysClosk_CasinoDLC : BuffSkillExHand
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusSkillPerFinal.Damage = 40;
		PlusSkillPerFinal.Heal = 40;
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
