using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_GoldenOven : RandomEventBaseScript
{
	public override void EventOpen()
	{
		base.EventOpen();
		MyInven.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
	}

	public override void UseButton1()
	{
		base.UseButton1();
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 2));
		ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
		MasterAudio.PlaySound("CampFire_Fire");
		MasterAudio.PlaySound("OvenTimer");
		EventDisable();
	}

	public override void UseButton2()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) >= 3)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 3);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
			ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
			MasterAudio.PlaySound("CampFire_Fire");
			MasterAudio.PlaySound("OvenTimer");
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedBread);
		}
		base.UseButton2();
	}
}
