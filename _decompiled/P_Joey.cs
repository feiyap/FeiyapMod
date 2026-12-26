using System.Collections;
using GameDataEditor;

public class P_Joey : Passive_Char, IP_LevelUp
{
	public int LevelPotion;

	public void LevelUp()
	{
		FieldSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		if (LevelPotion + 1 <= MyChar.LV)
		{
			LevelPotion++;
			InventoryManager.Reward(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
		}
		yield return null;
	}
}
