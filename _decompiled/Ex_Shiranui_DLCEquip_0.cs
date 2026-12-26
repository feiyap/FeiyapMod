using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Shiranui_DLCEquip_0 : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusSkillPerFinal.Damage = 60;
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
