using DarkTonic.MasterAudio;
using I2.Loc;

public class RE_EnchantingTable : RandomEventBaseScript
{
	public int UseNum;

	public override void EventInit()
	{
		base.EventInit();
		UseNum = 3;
	}

	public override string DescExtended(string OriginalDesc)
	{
		return base.DescExtended(OriginalDesc).Replace("&a", UseNum.ToString());
	}

	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] is Item_Equip)
		{
			if ((MyInven.InventoryItems[0] as Item_Equip).Enchant == null || !(MyInven.InventoryItems[0] as Item_Equip).Enchant.CurseEnchant)
			{
				MasterAudio.PlaySound("Enchent");
				if (RandomManager.RandomPer(MainData.Key, 100, 1))
				{
					ItemEnchant.RandomCurseEnchant(MyInven.InventoryItems[0] as Item_Equip);
					(MyInven.InventoryItems[0] as Item_Equip)._Isidentify = false;
				}
				else
				{
					ItemEnchant.RandomEnchant(MyInven.InventoryItems[0] as Item_Equip, (MyInven.InventoryItems[0] as Item_Equip).Enchant.Key, GoodEnchaents: true, Identify: true);
				}
				UseNum--;
				ToolTipWindow.itemTooltip(MyInven.transform.GetChild(0), MyInven.InventoryItems[0]);
			}
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		if (UseNum <= 0)
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
			EventDisable();
		}
	}
}
