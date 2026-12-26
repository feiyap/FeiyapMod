using System.Collections.Generic;
using GameDataEditor;

public class Stage6Chest : BaseEventObject
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Active()
	{
		new List<ItemBase>();
		if (PlayData.TSavedata.Stage6Reward.Count == 0)
		{
			for (int i = 0; i < 5; i++)
			{
				PlayData.TSavedata.Stage6Reward.Add(i);
			}
			PlayData.TSavedata.Stage6Reward = RandomManager.Shuffle(RandomClassKey.Stage6Reward, PlayData.TSavedata.Stage6Reward);
		}
		int num = PlayData.TSavedata.Stage6Reward.Random(RandomClassKey.Stage6Reward);
		PlayData.TSavedata.Stage6Reward.Remove(num);
		List<ItemBase> list = new List<ItemBase>();
		switch (num)
		{
		case 0:
		case 1:
			list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
			break;
		case 2:
		case 3:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
			break;
		case 4:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
			break;
		}
		InventoryManager.Reward(list);
		MyEventObj.Useless();
	}

	public void KeyActive()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			Active();
		}
	}
}
