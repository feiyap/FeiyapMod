using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EItem;

public class RedChip_CasinoDLC : EquipBase, IP_BuffAdd
{
	private bool flag;

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (flag)
		{
			return;
		}
		flag = true;
		if (BuffUser == BChar && !BuffTaker.NullCheck() && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff)
		{
			List<BattleChar> list = new List<BattleChar>();
			list.AddRange(BattleSystem.instance.AllyList.FindAll((BattleAlly i) => i != BChar));
			BattleChar battleChar = list.OrderByDescending((BattleChar i) => i.GetStat.atk).FirstOrDefault();
			if (!battleChar.NullCheck() && !battleChar.BuffFind("B_RedChip_CasinoDLC"))
			{
				battleChar.BuffAdd("B_RedChip_CasinoDLC", BChar);
			}
			if (!BChar.BuffFind("B_RedChip_CasinoDLC"))
			{
				BChar.BuffAdd("B_RedChip_CasinoDLC", BChar);
			}
		}
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		flag = false;
		yield break;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.PlusMPUse.PlusMP_Deck = 1;
		PlusStat.PlusMPUse.PlusMP_UsedDeck = 1;
		PlusPerStat.Damage = 15;
		PlusStat.HIT_DEBUFF = 10f;
		PlusStat.HIT_DOT = 10f;
	}
}
