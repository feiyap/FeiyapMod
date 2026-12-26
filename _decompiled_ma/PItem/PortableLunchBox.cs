using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class PortableLunchBox : PassiveItemBase, IP_BattleUseingItem, IP_BattleStart_Ones, PassiveItem_EnableItem
{
	public bool flag;

	public static List<string> FoodList = new List<string>
	{
		GDEItemKeys.Item_Consume_GoldenBread,
		GDEItemKeys.Item_Consume_Bread,
		GDEItemKeys.Item_Consume_Dinner
	};

	public void BattleUseingItem(ItemBase Item)
	{
		if (FoodList.Contains(Item.itemkey))
		{
			flag = false;
			base.Deactiveitem = true;
			ShinyEffect();
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		flag = true;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoActiveBattleend = false;
	}

	public void EnableItem()
	{
		IncreaseArkPassiveNum();
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
	}
}
