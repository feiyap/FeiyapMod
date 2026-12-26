using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_Midas : RandomEventBaseScript
{
	public int Money = 1500;

	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] == null)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		if (MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Active_LucysNecklace || MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		if (MyInven.InventoryItems[0] is Item_Active && (MyInven.InventoryItems[0] as Item_Active).Data.Special)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		Money -= MyInven.InventoryItems[0].Price();
		int num = MyInven.InventoryItems[0].Price();
		if (Money <= 0)
		{
			num -= -Money;
			Money = 0;
			EventDisable();
		}
		if (num != 0)
		{
			MasterAudio.PlaySound("Midas");
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, num));
			if (MyInven.InventoryItems[0].StackCount > 0)
			{
				MyInven.DelItemStack(0);
			}
			else
			{
				MyInven.DelItem(0);
			}
		}
	}

	public override string DescExtended(string OriginalDesc)
	{
		return base.DescExtended(OriginalDesc).Replace("&a", Money.ToString());
	}
}
