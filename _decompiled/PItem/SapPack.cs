using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class SapPack : PassiveItemBase, IP_BuffRemove
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffRemove(BattleChar buffMaster, Buff buff)
	{
		if (!buffMaster.IsDead && buff.BuffData.Key == GDEItemKeys.Buff_B_Neardeath)
		{
			BattleSystem.DelayInputAfter(Heal(buffMaster));
		}
	}

	public IEnumerator Heal(BattleChar buffMaster)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		ShinyEffect();
		buffMaster.Heal(buffMaster, 4f, Cri: false, Force: true);
	}
}
