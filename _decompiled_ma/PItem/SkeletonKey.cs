using GameDataEditor;

namespace PItem;

public class SkeletonKey : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 5));
	}
}
