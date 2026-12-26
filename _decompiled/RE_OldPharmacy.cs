using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_OldPharmacy : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SodaWater, 2));
		MasterAudio.PlaySound("DoorOpenNomal");
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}

	public override void UseButton2()
	{
		base.UseButton1();
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb, 2));
		MasterAudio.PlaySound("DoorOpenNomal");
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}
