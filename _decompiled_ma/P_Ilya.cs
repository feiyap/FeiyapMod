using System.Collections;
using GameDataEditor;

public class P_Ilya : Passive_Char, IP_Discard, IP_LevelUp
{
	public bool ItemTake;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void LevelUp()
	{
		FieldSystem.DelayInput(Delay());
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
	}

	public IEnumerator Delay()
	{
		if (!ItemTake)
		{
			ItemTake = true;
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Ilya_PassiveConsume, 3));
		}
		yield return null;
	}
}
