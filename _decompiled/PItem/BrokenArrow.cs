using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class BrokenArrow : PassiveItemBase, IP_Dodge, IP_TurnEnd, IP_BattleEnd, IP_BattleStart_Ones
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (flag && SP.SkillData.Master.Info.Ally)
		{
			ShinyEffect();
			BattleSystem.DelayInput(Delay());
			flag = false;
			base.Deactiveitem = true;
		}
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_BrokenArrow, BattleSystem.instance.DummyChar);
	}

	public void BattleEnd()
	{
		flag = true;
		base.Deactiveitem = false;
	}

	public void TurnEnd()
	{
		flag = true;
		base.Deactiveitem = false;
	}

	public void BattleStart(BattleSystem Ins)
	{
		flag = true;
	}
}
