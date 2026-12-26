using System.Collections.Generic;
using GameDataEditor;

public class FieldStore : BaseEventObject
{
	public FieldStoreSave Save
	{
		get
		{
			return MainSaveData as FieldStoreSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public List<ItemBase> StoreItems
	{
		get
		{
			return Save.StoreItems;
		}
		set
		{
			Save.StoreItems = value;
		}
	}

	public int IdenfityGold
	{
		get
		{
			return Save.IdenfityGold;
		}
		set
		{
			Save.IdenfityGold = value;
		}
	}

	public override void Init()
	{
		Save = new FieldStoreSave();
		if (!PlayData.TSavedata.IsGetDLCTicket && CharacterSkinData.SteamDLCCheck(2780000u) && SaveManager.NowData.DLCTicketItems.FindAll((string v) => v.Contains("Swim")).Count < 16)
		{
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC));
			if (!SaveManager.NowData.unlockList.FoundConsumable.Contains(GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC))
			{
				SaveManager.NowData.unlockList.FoundConsumable.Add(GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC);
			}
		}
		if (!PlayData.TSavedata.IsGetDLCTicket_Casino && CharacterSkinData.SteamDLCCheck(3193720u) && SaveManager.NowData.DLCTicketItems.FindAll((string v) => v.Contains("Casino")).Count < 20)
		{
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_DLC_Ticket_CasinoDLC));
			if (!SaveManager.NowData.unlockList.FoundConsumable.Contains(GDEItemKeys.Item_Consume_DLC_Ticket_CasinoDLC))
			{
				SaveManager.NowData.unlockList.FoundConsumable.Add(GDEItemKeys.Item_Consume_DLC_Ticket_CasinoDLC);
			}
		}
		if (SaveManager.Difficalty == 2)
		{
			IdenfityGold = 200;
		}
		else
		{
			IdenfityGold = 150;
		}
		if (PlayData.TSavedata.StageNum == 5)
		{
			StoreItems.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
			StoreItems.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
			StoreItems.Add(PlayData.GetPassiveRandom());
			StoreItems.Add(PlayData.GetPassiveRandom());
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 2));
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
		}
		else
		{
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 1));
			StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 1));
			if (PlayData.TSavedata.StorePassiveBuyNum < 3)
			{
				StoreItems.Add(PlayData.GetPassiveRandom());
			}
			RandomClass randomClass = RandomClass.CreateRandomClass(RandomSave.Instance.getRandomClass(RandomClassKey.FieldStore));
			GDESkillData gDESkillData;
			do
			{
				gDESkillData = PlayData.ALLSKILLLIST.Random(randomClass);
			}
			while ((gDESkillData.Lock && !SaveManager.IsUnlock(gDESkillData.Key)) || !(gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill));
			StoreItems.Add(ItemBase.GetItem(gDESkillData));
			StoreItems.Add(GetScroll());
			StoreItems.Add(GetPotion());
			List<ItemBase> list = new List<ItemBase>();
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 1));
			list.Add(GetScroll());
			list.Add(GetScroll());
			list.Add(GetPotion());
			RandomClass randomClass2 = RandomClass.CreateRandomClass(RandomSave.Instance.getRandomClass(RandomClassKey.FieldStore));
			GDESkillData gDESkillData2;
			do
			{
				gDESkillData2 = PlayData.ALLSKILLLIST.Random(randomClass2);
			}
			while ((gDESkillData2.Lock && !SaveManager.IsUnlock(gDESkillData2.Key)) || !(gDESkillData2.Category.Key == GDEItemKeys.SkillCategory_PublicSkill));
			list.Add(ItemBase.GetItem(gDESkillData2));
			StoreItems.AddRange(list.Random(RandomClassKey.FieldStore, 3));
			if (PlayData.TSavedata.StageNum == 1)
			{
				StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookSuport, 1));
			}
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_AllRandom)
			{
				StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillLock, 1));
			}
			if (PlayData.TSavedata.StageNum == 1 && SaveManager.NowData.statistics.BossKills.Find((BossKill a) => a.BossKey == GDEItemKeys.EnemyQueue_Queue_S4_King) != null)
			{
				if (SaveManager.NowData.StoreQuestClear)
				{
					if (RandomManager.RandomPer(RandomClassKey.FieldStore, 100, 5) && !SaveManager.NowData.GameOptions.CasualMode)
					{
						StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Specialpackage));
					}
				}
				else
				{
					StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Specialpackage));
				}
			}
		}
		base.Init();
	}

	public ItemBase GetScroll()
	{
		int num = 0;
		ItemBase item = ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread);
		while (true)
		{
			num++;
			item = InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll)[0];
			if (item.itemkey != GDEItemKeys.Item_Scroll_Scroll_Mapping && item.itemkey != GDEItemKeys.Item_Scroll_Scroll_Purification)
			{
				break;
			}
			if (num >= 50)
			{
				return ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread);
			}
		}
		return item;
	}

	public ItemBase GetPotion()
	{
		return InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0];
	}

	public void OpenStore()
	{
		BuyWindow component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_StoreUI, AddressableLoadManager.ManageType.Battle).GetComponent<BuyWindow>();
		if (component.OriginItems == null)
		{
			component.Init(StoreItems, this);
		}
	}
}
