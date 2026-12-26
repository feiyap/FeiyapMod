using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class PokerDeck_CasinoDLC : PassiveItemBase, IP_HandFullWaste_Message, IP_BattleStart_UIOnBefore, IP_BattleEnd
{
	private bool flag0;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.PlusDraw = 2;
	}

	public IEnumerator HandFullWasteAfter(Skill WastedSkill)
	{
		if (!base.Deactiveitem && !flag0)
		{
			base.Deactiveitem = true;
			flag0 = true;
			BattleSystem.DelayInputAfter(Brust());
			yield return new WaitForFixedUpdate();
			flag0 = false;
		}
	}

	private IEnumerator Brust()
	{
		int num = 0;
		int num2;
		for (num2 = 0; num2 < BattleSystem.instance.AllyTeam.Skills.Count; num2++)
		{
			num++;
			BattleSystem.instance.AllyTeam.Skills[num2].Delete();
			num2--;
			if (num >= 8)
			{
				break;
			}
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			BattleSystem.instance.AllyTeam.AliveChars[i].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BattleSystem.instance.DummyCharEnemy, hide: false, 80);
		}
		ShinyEffect();
		PlusStat.PlusDraw = 0;
		yield break;
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		base.Deactiveitem = false;
		PlusStat.PlusDraw = 2;
	}

	public void BattleEnd()
	{
		base.Deactiveitem = false;
		PlusStat.PlusDraw = 2;
	}
}
