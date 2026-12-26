using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_TimeVault : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		if (MyInven.InventoryItems[0] != null)
		{
			if (MyInven.InventoryItems[0] is Item_Active && (MyInven.InventoryItems[0] as Item_Active).Data.Special)
			{
				EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.CantSaveItem);
				return;
			}
			if (MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Misc_RWEnterItem)
			{
				EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.CantSaveItem);
				return;
			}
			if (!(MyInven.InventoryItems[0] is Item_Active) && !(MyInven.InventoryItems[0] is Item_Equip) && !(MyInven.InventoryItems[0] is Item_Passive))
			{
				EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.CantSaveItem);
				return;
			}
			MasterAudio.PlaySound("TimeVaultDoor");
			SaveManager.NowData.SaveedKey = MyInven.InventoryItems[0].itemkey;
			InventoryManager.Reward(MyInven.InventoryItems[0]);
			MyInven.ItemView = true;
			EventDisable(MyUI.MainEventData.OrderStrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}
}
