using GameDataEditor;

namespace PItem;

public class LostResearchJournal : PassiveItemBase, IP_PotionUse, IP_BattleStart_Ones, IP_BattleEnd
{
	private int UseNum;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		MyItem.UseStackNum = 0;
	}

	public void PotionUse()
	{
		MyItem.UseStackNum++;
		if (MyItem.UseStackNum >= 2)
		{
			MyItem.UseStackNum = 0;
			ShinyEffect();
			InventoryManager.Reward(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
		}
	}

	public void BattleEnd()
	{
		MyItem.UseStackNum = 0;
	}
}
