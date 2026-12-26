using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Leryn_11 : Buff, IP_HPChange
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.reg * 0.6f)).ToString());
	}

	public IEnumerator Addbuff()
	{
		if (!DestroyBuff)
		{
			yield return new WaitForSecondsRealtime(0.1f);
			BChar.BuffAdd(GDEItemKeys.Buff_P_Leryn_0, base.Usestate_L);
			BChar.BuffReturn(GDEItemKeys.Buff_P_Leryn_0).BarrierHP += (int)(base.Usestate_L.GetStat.reg * 0.6f);
			SelfStackDestroy();
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar == Char && !Healed)
		{
			BattleSystem.DelayInput(Addbuff());
		}
	}
}
