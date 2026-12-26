using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class HeavyJewelryBox : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
		OnePassive = true;
	}

	public void EnableItem()
	{
		new List<ItemBase>();
		new List<ItemBase>();
		PartyInventory.InvenM.ChangeMaxInventoryNum(-8, new List<string> { MyItem.itemkey });
		int num = 2;
		IncreaseArkPassiveNum(num);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
		GamepadManager.Remove(PartyInventory.Ins.InvenLayout);
		PartyInventory.Ins.InvenLayout = null;
		PartyInventory.Ins.PadLayoutSetting();
	}
}
