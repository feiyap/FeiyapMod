namespace PItem;

public class CherryDice_CasinoDLC : PassiveItemBase, IP_BattleStart_Ones
{
	private ItemBase potion;

	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		potion = ItemBase.GetPotionRandom();
		(potion as Item_Potions).NotCount = true;
		potion.IsBattleTempItem = true;
		InventoryManager.Reward(potion);
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
