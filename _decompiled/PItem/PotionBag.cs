using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class PotionBag : PassiveItemBase, PassiveItem_EnableItem, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		Ins.AllyTeam.MaxPotionNum += 2;
	}

	public void EnableItem()
	{
		IncreaseArkPassiveNum();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys);
		InventoryManager.Reward(new List<ItemBase>
		{
			ItemBase.GetItem(dataKeys.Random(MyItem.itemkey)),
			ItemBase.GetItem(dataKeys.Random(MyItem.itemkey))
		});
	}
}
