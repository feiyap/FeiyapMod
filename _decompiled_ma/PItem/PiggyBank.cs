using GameDataEditor;

namespace PItem;

public class PiggyBank : PassiveItemBase, PassiveItem_EnableItem
{
	public void EnableItem()
	{
		int stack = (int)((float)PlayData.Gold * 0.5f);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, stack));
		IncreaseArkPassiveNum();
	}

	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}
}
