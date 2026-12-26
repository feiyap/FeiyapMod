using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;

[Serializable]
public class TempSaveData
{
	public RandomSave randomSave = new RandomSave();

	public List<CustomValue> CustomValues = new List<CustomValue>();

	public bool DeletedFile;

	public bool Ark_SkillChanged;

	public bool HopeMode;

	public int LastBossTry;

	public int MasterBossTry;

	public int AzarSoloTry;

	public bool CanOpenCharStat = true;

	public int GeneratorNum;

	public SpecialRule SpRule;

	public BloodyMist bMist;

	public List<Character> Party = new List<Character>();

	public List<string> CharacterUsedkey = new List<string>();

	public Character LucyInfo = new Character();

	[XmlIgnore]
	public List<ItemBase> Inventory = new List<ItemBase>(5);

	[XmlIgnore]
	public List<ItemBase> ActiveInventory = new List<ItemBase>();

	public List<Data_Item> Data_InventoryItems = new List<Data_Item>();

	public List<ItemBase> Data_InventoryEquip = new List<ItemBase>();

	public List<Data_Item> Data_PassiveItems = new List<Data_Item>();

	public Data_Item Data_ActiveSlot;

	public Data_Map Data_StageMapData = new Data_Map();

	public List<Data_Buff> Data_Lucybuffs = new List<Data_Buff>();

	public SpecialStoreSave Data_MasterMapStore;

	public SpecialStoreSave Data_SpecialStoreSave;

	public List<string> PassiveList = new List<string>();

	public List<string> ActiveList = new List<string>();

	public List<string> EquipList_Unique = new List<string>();

	public List<string> EquipList_Legendary = new List<string>();

	public List<string> LucySkillList_Legendary = new List<string>();

	public List<string> RareEventLList = new List<string>();

	public List<string> EnemyQueueList = new List<string>();

	public List<string> RandomEvent_ChooseEvents = new List<string>();

	public List<string> RandomEvent_ChooseEvents_Rare = new List<string>();

	public List<string> IlyaPassive = new List<string>();

	public List<string> UseItemKeys = new List<string>();

	public Stat PartyPlusStat = new Stat();

	public int StageBattleNum;

	public int StageGetedBattleSoul;

	public bool StageArkPartOn;

	public string NowStageMapKey;

	public bool GoRedWild;

	public bool CantStoryAndAchievethisrun;

	public bool GoAchiveShotcut;

	[XmlIgnore]
	public List<ItemBase> Passive_Itembase = new List<ItemBase>();

	public PartySoulUpgrade SoulUpgrade;

	public int _Gold;

	public int _Soul;

	public int _AP = 3;

	public int _PartySpeed;

	public int StageNum;

	public int StorePassiveBuyNum;

	public bool IsReplay;

	public ReplayType _ReplayType;

	public List<string> IdentifyItems = new List<string>();

	public List<string> DonAliveChars = new List<string>();

	public List<string> LucySkills = new List<string>();

	public List<string> CampDialogueKeys = new List<string>();

	[XmlIgnore]
	public List<Buff> FieldBuffs = new List<Buff>();

	[XmlIgnore]
	public List<Buff> LucyBuffs = new List<Buff>();

	public string LastPickChar1;

	public string LastPickChar2;

	public int item_StraightFlushPer;

	public int Item_FoxOrb;

	public int PhoenixKick;

	public int SilverStein_4_Rare;

	public bool Phoenix6;

	public int Phoenix6_Count;

	public long TimeTick;

	public bool GetRecord;

	public bool GetGoldApple;

	public bool GetLegend;

	public bool GameClear;

	public int HopeModeLevel;

	public bool HopeModeBossCradit;

	public bool GameStarted;

	public bool QuickRestart;

	public int SunMoonStarQuest;

	public bool CampAnvilPlus;

	public int ArkPassivePlus;

	public int MaxinventoryNumPlus;

	public bool ArkKeyOn;

	public int AnvilCount = 2;

	public int ReRollCount = 1;

	public bool SwordSanctuary;

	public bool TheInquisition;

	public bool BossClear;

	public bool Crimson_Open;

	public bool CrimsonChest_0;

	public bool CrimsonChest_1;

	public bool CrimsonChest_2;

	public bool IsGetDLCTicket;

	public bool IsGetDLCTicket_Casino;

	public bool IsShiranuiStory;

	public bool IsCasinoStory;

	public bool IsJohanQuest;

	public int PopcornRewardInt;

	public int MasterAgree;

	public bool LerynPassive;

	public List<string> SavedNowItems = new List<string>();

	public List<string> NowBossQueueKeys = new List<string>();

	public int TrialofTimeDifficulty;

	public int NowMaxMemberNum;

	public int _SkillMinNum = 5;

	public string TrialofTimetier1reward;

	public string TrialofTimetier2reward;

	public string TrialofTimetier3reward;

	public bool IsResult;

	public bool UseNecklaceOn;

	public bool CasinoDLCTicketGet;

	[XmlIgnore]
	public bool IsLoaded;

	public float Timer;

	public List<string> HighTierReward = new List<string>();

	public List<int> HiddenChestReward = new List<int>();

	public List<int> Stage6Reward = new List<int>();

	public EPlayMode NowPlayMode;

	public bool MainStory6PhoenixLevelup;

	public bool CanUseReRoll
	{
		get
		{
			if (ReRollCount >= 1)
			{
				return true;
			}
			return false;
		}
	}

	public int SkillMinNum
	{
		get
		{
			int result = _SkillMinNum;
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.CharacterSkillMin != 0)
			{
				result = PlayData.TSavedata.SpRule.RuleChange.CharacterSkillMin;
			}
			if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.RuleChange.CharacterSkillMin != 0)
			{
				result = PlayData.TSavedata.bMist.RuleChange.CharacterSkillMin;
			}
			return result;
		}
	}

	public T GetCustomValue<T>() where T : class
	{
		foreach (CustomValue customValue in CustomValues)
		{
			if (customValue is T)
			{
				return customValue as T;
			}
		}
		return null;
	}

	public List<T> GetCustomValues<T>() where T : class
	{
		List<T> list = new List<T>();
		foreach (CustomValue customValue in CustomValues)
		{
			if (customValue is T)
			{
				list.Add(customValue as T);
			}
		}
		return list;
	}

	public CustomValue AddCustomValue(CustomValue value)
	{
		CustomValues.Add(value);
		return value;
	}

	public CustomValue GetCustomValueByName(string Name)
	{
		foreach (CustomValue customValue in CustomValues)
		{
			if (customValue.Name == Name)
			{
				return customValue;
			}
		}
		return null;
	}

	public List<CustomValue> GetCustomValuesByName(string Name)
	{
		List<CustomValue> list = new List<CustomValue>();
		foreach (CustomValue customValue in CustomValues)
		{
			if (customValue.Name == Name)
			{
				list.Add(customValue);
			}
		}
		return list;
	}

	public static Data_Item ItemToData(ItemBase item)
	{
		Data_Item result = new Data_Item
		{
			Key = item.itemkey,
			Stack = item.StackCount
		};
		if (item is Item_Active)
		{
			result.ChargeNow = (item as Item_Active)._ChargeNow;
			result.Active = true;
		}
		if (item is Item_Skill)
		{
			result.Skill = true;
			result.IsSkill = (item as Item_Skill).SkillData.Key;
		}
		if (item is Item_Passive)
		{
			result.ChargeNow = (item as Item_Passive).UseStackNum;
			result.UseStack = (item as Item_Passive).IsUseStack;
		}
		return result;
	}

	public void Save()
	{
		Data_InventoryItems = new List<Data_Item>();
		Data_InventoryEquip = new List<ItemBase>();
		Data_PassiveItems = new List<Data_Item>();
		Data_Lucybuffs = new List<Data_Buff>();
		foreach (Character item in Party)
		{
			item.SavePassing_Save();
		}
		foreach (ItemBase item2 in Inventory)
		{
			if (item2 != null)
			{
				if (!(item2 is Item_Equip))
				{
					Data_InventoryItems.Add(ItemToData(item2));
				}
				else
				{
					Data_InventoryEquip.Add(item2);
				}
			}
		}
		foreach (ItemBase item3 in Passive_Itembase)
		{
			if (item3 != null && !item3.IsBattleTempItem)
			{
				Data_PassiveItems.Add(ItemToData(item3));
			}
		}
		if (!PlayData.TSavedata.IsLoaded)
		{
			Data_StageMapData = new Data_Map();
			Data_StageMapData.Save();
		}
		foreach (Buff item4 in LucyInfo.Buffs_Field)
		{
			Data_Lucybuffs.Add(Data_Buff.Save(item4));
		}
		if (ActiveInventory.Count != 0 && ActiveInventory[0] != null)
		{
			Data_ActiveSlot.Active = true;
			Data_ActiveSlot.Key = ActiveInventory[0].itemkey;
			Item_Active item_Active = ActiveInventory[0] as Item_Active;
			Data_ActiveSlot.ChargeNow = item_Active.ChargeLeftBattle;
			Data_ActiveSlot.Stack = item_Active.ChargeNow;
		}
		if (FieldSystem.instance.NowMap != null && (FieldSystem.instance.NowMap.MapName == "ClockTower" || FieldSystem.instance.NowMap.MapName == "MasterMap" || FieldSystem.instance.NowMap.MapName == "MasterMap2" || FieldSystem.instance.NowMap.MapName == "Story_Root"))
		{
			PlayData.TSavedata.NowStageMapKey = FieldSystem.instance.NowMap.MapName;
			if (FieldSystem.instance.NowMap.MapName == "Story_Root" && PlayData.TSavedata.GoRedWild)
			{
				PlayData.TSavedata.NowStageMapKey = GDEItemKeys.Stage_Stage_Crimson_2;
			}
			if (FieldSystem.instance.NowMap.MapName == "MasterMap")
			{
				MasterSDMap component = FieldSystem.instance.NowMap.GetComponent<MasterSDMap>();
				if (component != null)
				{
					component.specialStore.Save.Save();
					Data_MasterMapStore = component.specialStore.Save;
					SpecialStoreSave data_MasterMapStore = Data_MasterMapStore;
					if (data_MasterMapStore != null && data_MasterMapStore.StoreItems.Count <= 0)
					{
						Data_MasterMapStore = null;
					}
				}
			}
		}
		else if (StageSystem.instance.Map != null && StageSystem.instance.Map.StageData != null)
		{
			PlayData.TSavedata.NowStageMapKey = StageSystem.instance.Map.StageData.Key;
		}
		if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage2_Camp && !string.IsNullOrEmpty(PlayData.SpalcialRule) && PlayData.TSavedata.SpRule.OpenSpecialStore && Data_SpecialStoreSave != null)
		{
			Data_SpecialStoreSave.Save();
			if (Data_SpecialStoreSave.StoreItems.Count <= 0)
			{
				Data_SpecialStoreSave = null;
			}
		}
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)))
		{
			foreach (CharInfoSkillData item5 in (PlayData.TSavedata.SpRule as SR_AllRandom).SaveSkill)
			{
				(PlayData.TSavedata.SpRule as SR_AllRandom).SkillSave(item5);
			}
		}
		SaveManager.savemanager.TempSave = PlayData.TSavedata;
		SaveManager.savemanager.TempSave.TimeTick += PlayData.RunPlayTime.ElapsedTicks;
		PlayData.RunPlayTime.Reset();
		PlayData.RunPlayTime.Start();
		SaveManager.savemanager.Save();
	}

	public void Load()
	{
		List<Character> list = new List<Character>();
		list.AddRange(Party);
		Party.Clear();
		List<ItemBase> inventory = PlayData.TSavedata.Inventory;
		List<ItemBase> passive_Itembase = PlayData.TSavedata.Passive_Itembase;
		List<ItemBase> activeInventory = PlayData.TSavedata.ActiveInventory;
		PlayData.TSavedata = this;
		PlayData.TSavedata.Inventory = inventory;
		PlayData.TSavedata.Passive_Itembase = passive_Itembase;
		PlayData.TSavedata.ActiveInventory = activeInventory;
		Inventory.Clear();
		int num = PlayData.MaxInventory + PlayData.TSavedata.MaxinventoryNumPlus;
		if (PlayData.TSavedata.SpRule != null)
		{
			PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
			PlayData.SpalcialRule = PlayData.TSavedata.SpRule.Key;
		}
		HopeMode = SaveManager.NowData.GameOptions.CasualMode;
		if (!string.IsNullOrEmpty(PlayData.TSavedata.Data_ActiveSlot.Key))
		{
			Item_Active item_Active = ItemBase.GetItem(PlayData.TSavedata.Data_ActiveSlot.Key) as Item_Active;
			item_Active.ChargeLeftBattle = PlayData.TSavedata.Data_ActiveSlot.ChargeNow;
			item_Active.ChargeNow = PlayData.TSavedata.Data_ActiveSlot.Stack;
			PartyInventory.Ins.ActiveInven.AddNewItem(item_Active);
			PartyInventory.Ins.ActiveInven.ActiveChargeImageOn();
			PartyInventory.Ins.ActiveInven.ActiveChargeUpdate(item_Active);
		}
		for (int i = 0; i < list.Count; i++)
		{
			FieldSystem.PartyAdd(list[i].KeyData);
			Party[i].SavePassing_Load(list[i]);
		}
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)))
		{
			(PlayData.TSavedata.SpRule as SR_AllRandom).SkillLoad();
		}
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)))
		{
			(PlayData.TSavedata.SpRule as SR_AllRandom).SkillLoad();
		}
		PlayData.TSavedata.Passive_Itembase.Clear();
		for (int j = 0; j < 4; j++)
		{
			PlayData.TSavedata.Passive_Itembase.Add(null);
		}
		for (int k = 0; k < PlayData.TSavedata.ArkPassivePlus; k++)
		{
			PlayData.TSavedata.Passive_Itembase.Add(null);
		}
		for (int l = 0; l < Data_PassiveItems.Count; l++)
		{
			if (Passive_Itembase.Count > l)
			{
				Passive_Itembase[l] = ItemBase.GetItem(Data_PassiveItems[l].Key);
				if (Passive_Itembase[l] is Item_Passive)
				{
					(Passive_Itembase[l] as Item_Passive).IsUseStack = Data_PassiveItems[l].UseStack;
					(Passive_Itembase[l] as Item_Passive).UseStackNum = Data_PassiveItems[l].ChargeNow;
				}
			}
		}
		for (int m = 0; m < num; m++)
		{
			Inventory.Add(null);
		}
		for (int n = 0; n < PartyInventory.InvenM.InventoryItems.Count; n++)
		{
			PartyInventory.InvenM.InventoryItems[n] = null;
		}
		for (int num2 = 0; num2 < PartyInventory.InvenM._BeforeItems.Count; num2++)
		{
			PartyInventory.InvenM._BeforeItems[num2] = null;
		}
		PartyInventory.InvenM.CreateInven(Inventory);
		for (int num3 = 0; num3 < Data_InventoryItems.Count; num3++)
		{
			if (Data_InventoryItems[num3].Skill)
			{
				PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(new GDESkillData(Data_InventoryItems[num3].IsSkill)));
				continue;
			}
			ItemBase item = ItemBase.GetItem(Data_InventoryItems[num3].Key, Data_InventoryItems[num3].Stack);
			PartyInventory.InvenM.AddNewItem(item);
			if (Data_InventoryItems[num3].Active)
			{
				(item as Item_Active)._ChargeNow = Data_InventoryItems[num3].ChargeNow;
			}
		}
		foreach (ItemBase item2 in Data_InventoryEquip)
		{
			PartyInventory.InvenM.AddNewItem(EquipLoad(item2 as Item_Equip));
		}
		PlayData.BattleLucy.Buffs = new List<Buff>();
		PlayData.BattleLucy.Info.Buffs_Field = new List<Buff>();
		PlayData.TSavedata.LucyInfo.Buffs_Field = new List<Buff>();
		if (PlayData.TSavedata.LucyInfo.GetBattleChar != null)
		{
			PlayData.TSavedata.LucyInfo.GetBattleChar.Buffs = new List<Buff>();
		}
		if (Data_Lucybuffs != null)
		{
			foreach (Data_Buff data_Lucybuff in Data_Lucybuffs)
			{
				data_Lucybuff.Load(LucyInfo.GetBattleChar);
			}
		}
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			if (list[num4].SavePassing.Buffs == null)
			{
				continue;
			}
			foreach (Data_Buff buff in list[num4].SavePassing.Buffs)
			{
				buff.Load(Party[num4].GetBattleChar);
			}
		}
	}

	public static ItemBase EquipLoad(Item_Equip equip)
	{
		Item_Equip item_Equip = ItemBase.GetItem(equip.itemkey) as Item_Equip;
		item_Equip._Isidentify = equip._Isidentify;
		item_Equip.InitFlag = equip.InitFlag;
		if (equip.ItemScript != null)
		{
			item_Equip.ItemScript = equip.ItemScript;
			item_Equip.ItemScript.MyItem = item_Equip;
		}
		if (equip.Enchant != null)
		{
			item_Equip.Enchant = equip.Enchant;
			item_Equip.Enchant.EnchantData.MyItem = item_Equip;
		}
		if (equip.Curse != null)
		{
			item_Equip.Curse = equip.Curse;
			item_Equip.Curse.MyItem = item_Equip;
		}
		return item_Equip;
	}
}
