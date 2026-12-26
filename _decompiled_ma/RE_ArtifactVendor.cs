using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_ArtifactVendor : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (PlayData.Gold < 800)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			return;
		}
		PlayData.Gold -= 800;
		GetRelics();
		ChangeDesc("끝", buttonoff: true);
		EventDisable();
	}

	public override void UseButton2()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) <= 0)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedKey);
			return;
		}
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
		GetRelics();
		ChangeDesc("끝", buttonoff: true);
		EventDisable();
	}

	private void GetRelics()
	{
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
		{
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom()
		});
	}
}
