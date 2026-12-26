using DarkTonic.MasterAudio;
using I2.Loc;

public class RE_Souvenirshop : RandomEventBaseScript
{
	public string ItemKey;

	public bool Changed;

	public override void EventInit()
	{
		base.EventInit();
		if (string.IsNullOrEmpty(ItemKey))
		{
			ItemKey = PlayData.GetPassiveRandom().itemkey;
		}
	}

	public override void EventOpen()
	{
		MyInven.InventoryItems[0] = null;
		MyInven.AddNewItem(ItemBase.GetItem(ItemKey));
		base.EventOpen();
	}

	public override void UseButton1()
	{
		if (PlayData.Gold >= 600)
		{
			MasterAudio.PlaySound("CashRegister");
			PlayData.Gold -= 600;
			InventoryManager.Reward(MyInven.InventoryItems[0]);
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[1]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
		}
		base.UseButton1();
	}

	public override void UseButton2()
	{
		ItemKey = PlayData.GetPassiveRandom().itemkey;
		Changed = true;
		MyInven.InventoryItems[0] = null;
		MyInven.AddNewItem(ItemBase.GetItem(ItemKey));
		ButtonOff(1);
		ChangeDesc(base.Orderstrings[0], buttonoff: false);
		base.UseButton2();
	}
}
