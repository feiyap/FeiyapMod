using System.Collections;
using GameDataEditor;

public class P_ShadowPriest : Passive_Char, IP_LevelUp, IP_EnemyAwake
{
	public bool ItemTake;

	public void LevelUp()
	{
		FieldSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		if (!ItemTake)
		{
			ItemTake = true;
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible));
		}
		yield return null;
	}

	public void EnemyAwake(BattleChar Enemy)
	{
		if (!Enemy.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_P))
		{
			Enemy.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_P, BChar, hide: true);
		}
	}
}
