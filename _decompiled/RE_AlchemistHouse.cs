using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_AlchemistHouse : RandomEventBaseScript
{
	public bool State;

	public override void UseButton1()
	{
		if (!State)
		{
			MasterAudio.PlaySound("GlassBottles");
			List<ItemBase> list = new List<ItemBase>();
			list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			InventoryManager.Reward(list);
			ChangeDesc(MainData.OrderStrings[1], buttonoff: false);
			ButtonTextChange(0, MainData.OrderStrings[2], MainData.OrderStrings[3]);
			State = true;
		}
		else if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			MasterAudio.PlaySound("GlassBottles");
			List<ItemBase> list2 = new List<ItemBase>();
			list2.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list2.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
			InventoryManager.Reward(list2);
			ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedKey);
		}
	}
}
