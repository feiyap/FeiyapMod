using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_SwordSanctuary : RandomEventBaseScript
{
	public override bool SpacialApp()
	{
		if (SaveManager.NowData.Quest_Dorchi >= 4)
		{
			return true;
		}
		return base.SpacialApp();
	}

	public override void EventOpen()
	{
		base.EventOpen();
		if (PlayData.TSavedata.BossClear)
		{
			MyInven.InventoryItems[0] = null;
			ChangeDesc(MainData.OrderStrings[1], buttonoff: true);
			EventDisable();
		}
		else
		{
			ItemBase item = ItemBase.GetItem(GDEItemKeys.Item_Equip_ForestSword_0);
			MyInven.InventoryItems[0] = null;
			MyInven.AddNewItem(item);
		}
	}

	public override void UseButton1()
	{
		base.UseButton1();
		InventoryManager.Reward(MyInven.InventoryItems[0]);
		MyInven.DelItem(0);
		ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
		PlayData.TSavedata.SwordSanctuary = true;
		MasterAudio.PlaySound("PullingSwordout");
		EventDisable();
	}
}
