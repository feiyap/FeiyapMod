using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_GoldPile : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 500));
		MasterAudio.PlaySound("Coins");
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}
