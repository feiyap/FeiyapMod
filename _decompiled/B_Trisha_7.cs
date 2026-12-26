using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Trisha_7 : Buff, IP_BuffAdd
{
	public override string DescInit()
	{
		return base.DescInit().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 1.5f)).ToString());
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker == BChar && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
		{
			SelfDestroy(Fast: true);
			BattleSystem.DelayInput(Damage());
		}
	}

	public IEnumerator Damage()
	{
		yield return new WaitForSeconds(0.1f);
		BChar.Damage(base.Usestate_F, (int)(base.Usestate_F.GetStat.atk * 1.5f), Cri: false);
	}
}
