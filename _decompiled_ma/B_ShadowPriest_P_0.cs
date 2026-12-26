using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_ShadowPriest_P_0 : Buff, IP_Dead
{
	private Item_Active _MainThurible;

	public Item_Active MainThurible
	{
		get
		{
			if (_MainThurible == null && PartyInventory.InvenM.ReturnItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible) != null)
			{
				_MainThurible = PartyInventory.InvenM.ReturnItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible) as Item_Active;
			}
			return _MainThurible;
		}
	}

	public void Dead()
	{
		if (!(base.Usestate_L != null))
		{
			return;
		}
		if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_P_0) && base.Usestate_L.BuffReturn(GDEItemKeys.Buff_B_ShadowPriest_P_0).StackNum >= 2)
		{
			base.Usestate_L.BuffRemove(GDEItemKeys.Buff_B_ShadowPriest_P_0, ForceRemove: true);
			if (MainThurible != null)
			{
				GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
				if (BChar.Info.Ally)
				{
					gameObject.transform.position = BChar.GetPos();
				}
				else
				{
					gameObject.transform.position = BChar.GetTopPos();
				}
				gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_ShadowPriest.Charge);
				MainThurible.ChargeNow++;
			}
		}
		else
		{
			base.Usestate_L.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_P_0, base.Usestate_L);
		}
	}
}
