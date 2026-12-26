using System.Collections.Generic;
using GameDataEditor;

public class B_Phoenix_10_1 : Buff, IP_BattleEnd
{
	public void BattleEnd()
	{
		int num = BattleSystem.instance.GetBattleValue<BV_Phoenix_10_1>().num;
		int maxStack = ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread).MaxStack;
		List<ItemBase> list = new List<ItemBase>();
		while (num > maxStack)
		{
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, maxStack));
			num -= maxStack;
		}
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, num));
		InventoryManager.Reward(list);
	}

	public override void Init()
	{
		base.Init();
		BattleSystem.instance.BattleValues.Add(new BV_Phoenix_10_1());
	}
}
