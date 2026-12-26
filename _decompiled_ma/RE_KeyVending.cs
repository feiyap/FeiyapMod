using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_KeyVending : RandomEventBaseScript
{
	public int UseNum;

	public override void EventInit()
	{
		base.EventInit();
		UseNum = 2;
	}

	public override string DescExtended(string OriginalDesc)
	{
		return base.DescExtended(OriginalDesc).Replace("&a", UseNum.ToString());
	}

	public override void UseButton1()
	{
		if (PlayData.Gold < 400)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			return;
		}
		UseNum--;
		MasterAudio.PlaySound("KeysJingle");
		PlayData.Gold -= 400;
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
		if (UseNum <= 0)
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
			EventDisable();
		}
	}
}
