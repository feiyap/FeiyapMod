using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class BonFire : PassiveItemBase, IP_BattleStart_Ones, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.HP += (int)Misc.NumToPer(enemy.HP, 30f);
		}
	}

	public void EnableItem()
	{
		InventoryManager.Reward(new List<ItemBase>
		{
			ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch),
			ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch)
		});
	}
}
