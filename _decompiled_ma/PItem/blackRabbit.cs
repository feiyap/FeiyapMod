using GameDataEditor;

namespace PItem;

public class blackRabbit : PassiveItemBase, PassiveItem_EnableItem
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", SaveManager.NowData.SaveMoney.ToString());
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		int num = SaveManager.NowData.SaveMoney;
		if (num > 4000)
		{
			num = 4000;
		}
		SaveManager.NowData.SaveMoney = 0;
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, num));
	}
}
