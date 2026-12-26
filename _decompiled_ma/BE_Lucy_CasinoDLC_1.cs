using GameDataEditor;

public class BE_Lucy_CasinoDLC_1 : PassiveBase, IP_BattleEnd
{
	public int gold_num;

	public void BattleEnd()
	{
		if (gold_num > 0)
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, gold_num));
		}
	}
}
