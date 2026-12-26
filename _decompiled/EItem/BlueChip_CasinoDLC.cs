using System.Collections;
using System.Collections.Generic;

namespace EItem;

public class BlueChip_CasinoDLC : EquipBase, IP_BuffAdd
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.PlusMPUse.PlusMP_Deck = 1;
		PlusStat.PlusMPUse.PlusMP_UsedDeck = 1;
		PlusPerStat.Heal = 15;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (flag)
		{
			return;
		}
		flag = true;
		if (BuffUser == BChar && !BuffTaker.NullCheck() && BuffTaker.Info.Ally && !addedbuff.BuffData.Debuff)
		{
			List<BattleEnemy> list = BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main, 2);
			if (list != null || list.Count > 0)
			{
				foreach (BattleEnemy item in list)
				{
					if (!item.BuffFind("B_BlueChip_CasinoDLC"))
					{
						item.BuffAdd("B_BlueChip_CasinoDLC", BChar);
					}
				}
			}
		}
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		flag = false;
		yield break;
	}
}
