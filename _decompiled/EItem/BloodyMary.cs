using System.Collections;
using UnityEngine;

namespace EItem;

public class BloodyMary : EquipBase, IP_BattleStart_Ones, IP_NearDeath
{
	public bool flag;

	public void BattleStart(BattleSystem Ins)
	{
		flag = false;
	}

	public override void Init()
	{
		PlusPerStat.Heal = 15;
		base.Init();
		OnePassive = true;
	}

	public void NearDeath(BattleAlly Ally)
	{
		if (!flag)
		{
			flag = true;
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.partybarrier.BarrierHP += (int)(BChar.GetStat.reg * 2f);
	}
}
