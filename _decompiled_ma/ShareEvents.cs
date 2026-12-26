using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TileTypes;
using UnityEngine;

public class ShareEvents : BaseEventObject
{
	[HideInInspector]
	public HiddenWall HiddenChestInfo;

	public void UselessCheck()
	{
		MyEventObj.Useless();
	}

	public void Cabin_Reward()
	{
		InventoryManager.Reward(GDEItemKeys.Reward_Object_S);
	}

	public void Cabin_Horror()
	{
	}

	public void Cabin_Damage()
	{
		Character character = PlayData.TSavedata.Party.Random();
		character.Damage(character.get_stat.maxhp / 2);
	}

	public void Cabin_Monster()
	{
	}

	public void RecordDrap(ref List<ItemBase> RewardItems)
	{
		if (SaveManager.NowData.TutorialEnd)
		{
			if (!SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key))
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_1));
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key))
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_2));
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key))
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_4));
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key))
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_6));
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key) && SaveManager.NowData.storydata.MainStoryProgress >= 2)
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_7));
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Project2_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.LucyDiary_Key) && SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.Betrayal_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.News_Key) && SaveManager.NowData.storydata.MainStoryProgress >= 2)
			{
				RewardItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Record_9));
			}
			PlayData.TSavedata.GetRecord = true;
		}
	}

	public bool Record()
	{
		List<string> list = new List<string>();
		list.Add(ScriptRecordLocalization.RecordKeys.Betrayal_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.LucyDiary_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.News_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.OldDiary_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.OldPicture_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.Project2_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.WarmDay_Key);
		list.Add(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key);
		if (SaveManager.NowData.unlockList.UnlockRecord.Count == 0 && Misc.RandomPer(100, 95))
		{
			return true;
		}
		if (!PlayData.TSavedata.GetRecord && Misc.RandomPer(100, 40))
		{
			foreach (string item in list)
			{
				if (!SaveManager.NowData.unlockList.UnlockRecord.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Chest_Open()
	{
		MyEventObj.Useless();
		if ((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward.Count != 0)
		{
			InventoryManager.Reward((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward);
		}
		else
		{
			InventoryManager.Reward(GDEItemKeys.Reward_Object_S);
		}
		MasterAudio.PlaySound("Open_Wagon");
	}

	public void Skulls_Open()
	{
		MyEventObj.Useless();
		List<ItemBase> RewardItems = new List<ItemBase>();
		RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Corpse));
		if (Record())
		{
			RecordDrap(ref RewardItems);
		}
		else
		{
			RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_SmallReward));
		}
		InventoryManager.Reward(RewardItems);
		MasterAudio.PlaySound("Open_Skulls");
	}

	public void Golds_Open()
	{
		MyEventObj.Useless();
		List<ItemBase> RewardItems = new List<ItemBase>();
		RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Golds));
		if (Record())
		{
			RecordDrap(ref RewardItems);
		}
		else
		{
			RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_SmallReward));
		}
		InventoryManager.Reward(RewardItems);
		MasterAudio.PlaySound("Open_GoldBag");
	}

	public void Jar_Open()
	{
		MyEventObj.Useless();
		if ((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward.Count != 0)
		{
			InventoryManager.Reward((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward);
		}
		else
		{
			List<ItemBase> RewardItems = new List<ItemBase>();
			RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Jar));
			if (RandomManager.RandomPer(RandomClassKey.JarShareEvents, 100, 25))
			{
				if (Record())
				{
					RecordDrap(ref RewardItems);
				}
				else
				{
					RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Jar));
				}
			}
			InventoryManager.Reward(RewardItems);
		}
		MasterAudio.PlaySound("Open_Jar");
	}

	public void Wagon_Open()
	{
		MyEventObj.Useless();
		if ((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward.Count != 0)
		{
			InventoryManager.Reward((MyEventObj.Tile.Info.Type as TileTypes.Event).PlusReward);
		}
		else
		{
			List<ItemBase> RewardItems = new List<ItemBase>();
			RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_BrokenCart));
			if (Record())
			{
				RecordDrap(ref RewardItems);
			}
			else
			{
				RewardItems.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_SmallReward));
			}
			InventoryManager.Reward(RewardItems);
		}
		MasterAudio.PlaySound("Open_Wagon");
	}

	public void RedWilderness_Open()
	{
		MyEventObj.Useless();
		List<ItemBase> list = new List<ItemBase>();
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
		switch (Random.Range(0, 4))
		{
		case 0:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHerb));
			break;
		case 1:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing));
			break;
		case 2:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Dinner));
			break;
		case 3:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
			break;
		}
		InventoryManager.Reward(list);
		MasterAudio.PlaySound("Open_Wagon");
	}

	public void Lib_Lucy()
	{
		InventoryManager.Reward(ItemBase.GetItem(new GDESkillData(PlayData.LucyRandomSkill())));
	}

	public void Lib_Public()
	{
		InventoryManager.Reward(new List<ItemBase>
		{
			ItemBase.GetItem(new GDESkillData(PlayData.PublicRandomSkill())),
			ItemBase.GetItem(new GDESkillData(PlayData.PublicRandomSkill()))
		});
	}

	public void Cabin_SReward()
	{
		MyEventObj.Useless();
		InventoryManager.Reward(GDEItemKeys.Reward_Object_S);
	}

	public void Cabin_Battle()
	{
	}

	public void Cabin_LReward()
	{
		MyEventObj.Useless();
		InventoryManager.Reward(GDEItemKeys.Reward_Object_L);
	}

	public void Cabin_Trap()
	{
		Character character = PlayData.TSavedata.Party.Random();
		character.Damage((int)Misc.PerToNum(character.get_stat.maxhp, 20f));
	}

	public void Objective()
	{
		MyEventObj.Useless();
	}

	public void NeedPHealGold()
	{
		if (PlayData.Gold < 100)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void PartyHeal()
	{
		PlayData.Gold -= 100;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.Incapacitated = false;
			item.HealHP();
		}
	}

	public void HiddenChest()
	{
		if (HiddenChestInfo != null)
		{
			HiddenChestInfo.Used = true;
		}
		List<ItemBase> list = new List<ItemBase>();
		list.Add(ItemBase.GetItem(PlayData.GetHighTierReward()));
		if (list.Count != 0)
		{
			InventoryManager.Reward(list);
		}
		MasterAudio.PlaySound("Open_BigChest");
	}
}
