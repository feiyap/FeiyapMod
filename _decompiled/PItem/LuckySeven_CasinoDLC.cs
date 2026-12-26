using GameDataEditor;

namespace PItem;

public class LuckySeven_CasinoDLC : PassiveItemBase, IP_ScrollUse, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		IncreaseArkPassiveNum();
	}

	public void ScrollUse()
	{
		if (MyItem.UseStackNum <= 5)
		{
			MyItem.UseStackNum++;
			if (RandomManager.RandomPer(RandomClassKey.Relic0, 100, 20) || MyItem.UseStackNum >= 5)
			{
				ShinyEffect();
				MyItem.UseStackNum = 99;
				MyItem.Deactivateinfield = true;
				InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 1500));
			}
		}
		else
		{
			MyItem.Deactivateinfield = true;
		}
	}
}
