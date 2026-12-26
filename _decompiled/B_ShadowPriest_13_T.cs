using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_ShadowPriest_13_T : Buff, IP_DealDamage, IP_DamageTake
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

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!(User != null) || BChar.Info.Ally != User.Info.Ally || User.Dummy || MainThurible == null)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
		{
			if (BattleSystem.instance.AllyList[i].Info.KeyData == GDEItemKeys.Character_ShadowPriest)
			{
				GameObject gameObject = Misc.UIInst(BattleSystem.instance.AllyList[i].BattleInfo.EffectViewOb);
				if (BattleSystem.instance.AllyList[i].Info.Ally)
				{
					gameObject.transform.position = BattleSystem.instance.AllyList[i].GetPos();
				}
				else
				{
					gameObject.transform.position = BattleSystem.instance.AllyList[i].GetTopPos();
				}
				gameObject.GetComponent<EffectView>().TextOut(BattleSystem.instance.AllyList[i].Info.Ally, ScriptLocalization.CharText_ShadowPriest.Charge);
				break;
			}
		}
		MainThurible.ChargeNow++;
	}

	public void DealDamage(BattleChar Take, int Damage, bool IsCri, bool IsDot)
	{
		if (Damage >= 1)
		{
			BChar.Heal(BChar, (int)((float)Damage * 0.4f), Cri: false);
		}
	}
}
