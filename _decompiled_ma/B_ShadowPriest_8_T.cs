using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_ShadowPriest_8_T : Buff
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

	public override void SelfdestroyPlus()
	{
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
}
