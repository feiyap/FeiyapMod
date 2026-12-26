using GameDataEditor;
using I2.Loc;

public class RE_Library : RandomEventBaseScript
{
	public bool State;

	public override void UseButton1()
	{
		base.UseButton1();
		if (!State)
		{
			State = true;
			ChangeDesc(MyUI.MainEventData.OrderStrings[1], buttonoff: false);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[0], ScriptLocalization.UI_RandomEventUI.NeedKey);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
		}
		else if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity, 1));
			ChangeDesc(MyUI.MainEventData.OrderStrings[2], buttonoff: true);
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedKey);
		}
	}
}
