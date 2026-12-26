using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayData
{
	public static TempSaveData TSavedata = new TempSaveData();

	public static bool StoryPart;

	public static NowSkipStoryPart NowStoryPart;

	public static int[] MPUpgradeNum = new int[6] { 2, 5, 8, 10, 13, 99 };

	public static int[] SPDUpgradeNum = new int[5] { 2, 5, 10, 15, 99 };

	public static int[] DrawUpgradeNum = new int[9] { 2, 2, 3, 4, 5, 6, 7, 8, 99 };

	public static int[] SlotUpgradeNum = new int[2] { 20, 50 };

	public static int[] FriendShipUpgradeNum = new int[3] { 1, 2, 3 };

	public static List<ScrollSprite> ScrollImages = new List<ScrollSprite>();

	public static Stopwatch RunPlayTime = new Stopwatch();

	public static List<string> CautionBuffs = new List<string>();

	public static bool FieldNoLucyRoomInit;

	public static string SpalcialRule;

	public static bool IsSkip;

	private static List<Item_Passive> G_Passive = new List<Item_Passive>();

	public static List<ItemBase> StoreItems = new List<ItemBase>();

	public static List<GDESkillData> _ALLSKILLLIST = new List<GDESkillData>();

	public static List<GDESkillData> _ALLRARESKILLLIST = new List<GDESkillData>();

	public static List<ItemBase> ALLITEMLIST = new List<ItemBase>();

	public static GDESkillData WorkinprogressSkill;

	public static bool DreamWakeScene;

	public static bool UseMod;

	public static int MaxInventory;

	public static string BattleQueue;

	public static string BattlePreset;

	public static string BattleReward;

	public static string BattleMap;

	public static bool BattleCurse;

	public static bool BattleNoGameover;

	public static bool NomalBattle;

	public static string CheatChat;

	public static bool GameStarted;

	public static bool EnemyCastView;

	public static GameObject BattleAllyObject;

	public static GameObject BattleDummyObject;

	public static GameObject BattleLucyObject;

	public static GameObject CharEquipObject;

	private static List<BattleAlly> _SaveBattleallys = new List<BattleAlly>();

	private static List<BattleChar> _SaveBattleLucy = new List<BattleChar>();

	private static BattleTeam G_TempBattleTeam;

	private static bool _DatabaseInit;

	public static List<Item_Passive> Passive
	{
		get
		{
			G_Passive.Clear();
			foreach (ItemBase item in TSavedata.Passive_Itembase)
			{
				if (item != null)
				{
					G_Passive.Add(item as Item_Passive);
				}
			}
			return G_Passive;
		}
	}

	public static List<GDESkillData> ALLSKILLLIST
	{
		get
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in _ALLSKILLLIST)
			{
				if (SaveManager.IsUnlock(item))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static List<GDESkillData> ALLRARESKILLLIST
	{
		get
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in _ALLRARESKILLLIST)
			{
				if (SaveManager.IsUnlock(item) && !item.NoDrop)
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static List<GDESkillData> ALLSKILLLIST_ONLYUNLOCKCHARACTER
	{
		get
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in _ALLSKILLLIST)
			{
				if (SaveManager.IsUnlock(item) && Misc.IsUseableCharacter(item.User))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static List<GDESkillData> ALLRARESKILLLIST_ONLYUNLOCKCHARACTER
	{
		get
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in _ALLRARESKILLLIST)
			{
				if (SaveManager.IsUnlock(item) && Misc.IsUseableCharacter(item.User) && !item.NoDrop)
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static int Gold
	{
		get
		{
			return TSavedata._Gold;
		}
		set
		{
			int gold = TSavedata._Gold;
			TSavedata._Gold = value;
			if (TSavedata._Gold <= 0)
			{
				TSavedata._Gold = 0;
			}
			if (gold != TSavedata._Gold)
			{
				PartyInventory.Ins.GoldAni.Play("GetGold");
			}
		}
	}

	public static int Soul
	{
		get
		{
			return TSavedata._Soul;
		}
		set
		{
			int soul = TSavedata._Soul;
			TSavedata._Soul = value;
			if (TSavedata._Soul <= 0)
			{
				TSavedata._Soul = 0;
			}
			if (soul != TSavedata._Soul)
			{
				PartyInventory.Ins.SoulAni.Play("GetGold");
			}
		}
	}

	public static int AP
	{
		get
		{
			int num = TSavedata._AP;
			foreach (Item_Passive item in Passive)
			{
				num += item.ItemScript.PlusStat.MPR;
			}
			foreach (Buff fieldBuff in TSavedata.FieldBuffs)
			{
				num += fieldBuff.PlusStat.MPR;
			}
			if (BattleSystem.instance != null)
			{
				num += BattleSystem.instance.AllyTeam.LucyChar.GetStat.MPR;
			}
			if (TSavedata.SpRule != null)
			{
				num += TSavedata.SpRule.RuleChange.PlusMana;
			}
			return num + TSavedata.SoulUpgrade.AP;
		}
		set
		{
			TSavedata._AP = value;
		}
	}

	public static int PartySpeed
	{
		get
		{
			int num = TSavedata._PartySpeed;
			foreach (Item_Passive item in Passive)
			{
				num += item.ItemScript.PlusStat.spd;
			}
			foreach (Buff fieldBuff in TSavedata.FieldBuffs)
			{
				num += fieldBuff.PlusStat.spd;
			}
			foreach (Character item2 in TSavedata.Party)
			{
				if (item2.Hp != 0)
				{
					num += item2.get_stat.spd;
				}
			}
			num += TSavedata.LucyInfo.get_stat.spd;
			return num + TSavedata.SoulUpgrade.SPD;
		}
	}

	public static int SkillSlot => 2 + TSavedata.SoulUpgrade.SkillSlot;

	public static int GetDraw
	{
		get
		{
			int num = 0;
			num += 2;
			if (num <= 0)
			{
				num = 0;
			}
			foreach (Item_Passive item in Passive)
			{
				num += item.ItemScript.PlusStat.PlusDraw;
			}
			if (BattleSystem.instance != null)
			{
				foreach (BattleAlly ally in BattleSystem.instance.AllyList)
				{
					num += ally.GetStat.PlusDraw;
				}
				num += BattleSystem.instance.AllyTeam.LucyChar.GetStat.PlusDraw;
			}
			return num;
		}
	}

	public static List<BattleAlly> Battleallys
	{
		get
		{
			if (BattleSystem.instance != null)
			{
				return BattleSystem.instance.AllyList;
			}
			List<BattleAlly> list = new List<BattleAlly>();
			if (BattleAllyObject == null)
			{
				BattleAllyObject = new GameObject("BattleallysObject");
				for (int i = 0; i < 4; i++)
				{
					BattleAllyObject.AddComponent<BattleAlly>();
				}
			}
			for (int j = 0; j < TSavedata.Party.Count; j++)
			{
				BattleAlly battleAlly = BattleAllyObject.GetComponents<BattleAlly>()[j];
				battleAlly.Info = TSavedata.Party[j];
				battleAlly.NullCheck = true;
				battleAlly.MyTeam = TempBattleTeam;
				battleAlly.Skills = Skill.CharToSkills(battleAlly, TempBattleTeam);
				try
				{
					battleAlly.BasicSkill = battleAlly.Info.BasicSkill.CreateSkill(battleAlly, TempBattleTeam);
				}
				catch
				{
					battleAlly.BasicSkill = Skill.TempSkill(battleAlly.Info.BasicSkill.SkillInfo.KeyID, battleAlly, TempBattleTeam);
				}
				list.Add(battleAlly);
			}
			_SaveBattleallys = list;
			return list;
		}
	}

	public static BattleChar BattleLucy
	{
		get
		{
			if (BattleSystem.instance != null)
			{
				return BattleSystem.instance.AllyTeam.LucyChar;
			}
			if (TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) != null)
			{
				return TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC).GetBattleChar;
			}
			return TempBattleTeam.LucyChar;
		}
	}

	public static List<CharEquipInven> CharEquips
	{
		get
		{
			List<CharEquipInven> list = new List<CharEquipInven>();
			if (CharEquipObject == null)
			{
				CharEquipObject = new GameObject("CharEquipObject");
				CharEquipObject.SetActive(value: false);
				for (int i = 0; i < 4; i++)
				{
					UnityEngine.Object.Instantiate(Resources.Load("Prefebs/CharEquipPreset"), CharEquipObject.transform);
				}
			}
			for (int j = 0; j < TSavedata.Party.Count; j++)
			{
				CharEquipInven charEquipInven = CharEquipObject.GetComponentsInChildren<CharEquipInven>()[j];
				charEquipInven.Nomanager = true;
				charEquipInven.CreateInven(TSavedata.Party[j].Equip);
				charEquipInven.Info = TSavedata.Party[j];
				list.Add(charEquipInven);
			}
			return list;
		}
	}

	public static BattleTeam TempBattleTeam
	{
		get
		{
			if (G_TempBattleTeam == null)
			{
				G_TempBattleTeam = new BattleTeam();
			}
			G_TempBattleTeam.init(_SaveBattleallys.Cast<BattleChar>().ToList(), Field: true);
			return G_TempBattleTeam;
		}
	}

	public static BattleAlly BattleDummy => TempBattleTeam.DummyCharAlly;

	public static bool GetIsCampKey(string StageKey)
	{
		if (StageKey == GDEItemKeys.Stage_Stage2_Camp || StageKey == GDEItemKeys.Stage_Stage3_Camp || StageKey == GDEItemKeys.Stage_Stage4_Camp || StageKey == GDEItemKeys.Stage_Stage_Camp)
		{
			return true;
		}
		return false;
	}

	public static List<GDESkillData> GetMySkills(string CharID, bool Rare)
	{
		new List<Skill>();
		List<GDESkillData> list = new List<GDESkillData>();
		if (Rare)
		{
			foreach (GDESkillData item in ALLRARESKILLLIST)
			{
				if (item.User == CharID)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			foreach (GDESkillData item2 in ALLSKILLLIST)
			{
				if (item2.User == CharID)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static List<GDESkillData> GetCharacterSkillNoOverLap(Character MyChar, bool Rare, List<Skill> Except = null)
	{
		List<GDESkillData> mySkills = GetMySkills(MyChar.KeyData, Rare);
		return RemoveOverlapSkill(MyChar, mySkills, Except);
	}

	public static List<GDESkillData> RemoveOverlapSkill(Character MyChar, List<GDESkillData> SkillList, List<Skill> Except = null)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		list.AddRange(Character.DataToSkill(MyChar.SkillDatas));
		list.Add(MyChar.BasicSkill.SkillInfo);
		int num = 2;
		if (TSavedata.SpRule != null)
		{
			num = TSavedata.SpRule.RuleChange.OverlapSkillLimit;
		}
		if (TSavedata.bMist != null)
		{
			num = TSavedata.bMist.RuleChange.OverlapSkillLimit;
		}
		for (int i = 0; i < SkillList.Count; i++)
		{
			int num2 = 0;
			if (Except != null)
			{
				foreach (Skill item in Except)
				{
					if (item != null && SkillList[i] != null && (SkillList[i].KeyID == item.MySkill.KeyID || SkillList[i].KeyID == item.MySkill.Key))
					{
						num2 = num;
						break;
					}
				}
			}
			if (num2 < num)
			{
				foreach (GDESkillData item2 in list)
				{
					if (item2 == null || SkillList[i] == null || (!(SkillList[i].KeyID == item2.KeyID) && !(SkillList[i].KeyID == item2.Key)))
					{
						continue;
					}
					if (SkillList[i].Rare)
					{
						num2 = num;
						continue;
					}
					num2++;
					if (num2 < num)
					{
						continue;
					}
					break;
				}
			}
			if (num != 0 && num2 >= num)
			{
				SkillList.Remove(SkillList[i]);
				i--;
			}
		}
		return SkillList;
	}

	public static string GetActiveRandom()
	{
		List<ItemBase> list = new List<ItemBase>();
		foreach (ItemBase item in ALLITEMLIST)
		{
			if (item is Item_Active && !item.GetOff && !item.GetLock && !item.GetNoDrop && !(item as Item_Active).Data.Special)
			{
				list.Add(item);
			}
		}
		int num = 0;
		string itemkey;
		List<string> list2;
		while (true)
		{
			itemkey = list.Random(RandomClassKey.Active).itemkey;
			bool flag = false;
			list2 = null;
			list2 = TSavedata.ActiveList;
			if (list2 != null)
			{
				foreach (string item2 in list2)
				{
					if (item2 == itemkey)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				break;
			}
			num++;
			if (num >= 100)
			{
				list2.Clear();
			}
		}
		list2?.Add(itemkey);
		return itemkey;
	}

	public static string GetEquipRandom(int Class, bool Duplicatepossible, List<string> Exept)
	{
		if (Class == -1)
		{
			return "";
		}
		List<ItemBase> list = new List<ItemBase>();
		foreach (ItemBase item in ALLITEMLIST)
		{
			if (item.GetisEquip && !item.GetOff && !item.GetLock && !item.GetNoDrop && (item as Item_Equip).ItemClassNum == Class)
			{
				list.Add(item);
			}
		}
		int num = 0;
		string itemkey;
		List<string> list2;
		while (true)
		{
			itemkey = list.Random(RandomClassKey.Equip(Class)).itemkey;
			bool flag = false;
			GDEItem_EquipData gDEItem_EquipData = new GDEItem_EquipData(itemkey);
			list2 = null;
			if (!Duplicatepossible)
			{
				if (ItemClassToNum(gDEItem_EquipData.Itemclass.Key) == 3)
				{
					list2 = TSavedata.EquipList_Unique;
				}
				if (ItemClassToNum(gDEItem_EquipData.Itemclass.Key) == 4)
				{
					list2 = TSavedata.EquipList_Legendary;
				}
			}
			List<string> list3 = new List<string>();
			if (Exept != null)
			{
				list3.AddRange(Exept);
			}
			if (list2 != null)
			{
				list3.AddRange(list2);
			}
			if (list3.Contains(itemkey))
			{
				flag = true;
			}
			if (!flag)
			{
				break;
			}
			num++;
			if (num >= 100)
			{
				list2.Clear();
			}
		}
		list2?.Add(itemkey);
		return itemkey;
	}

	public static string GetEquipRandom(int Class)
	{
		return GetEquipRandom(Class, Duplicatepossible: false, null);
	}

	public static List<ItemBase> GetEquip_NoOverlap(int ItemClass, int Num, bool Duplicatepossible, List<string> Exept = null)
	{
		List<string> list = new List<string>();
		List<ItemBase> list2 = new List<ItemBase>();
		if (Exept != null)
		{
			list.AddRange(Exept);
		}
		if (!CharacterSkinData.SteamDLCCheck(2780000u))
		{
			list.AddRange(CharacterSkinData.SwimDLCItemKeyList);
		}
		if (!CharacterSkinData.SteamDLCCheck(3193720u))
		{
			list.AddRange(CharacterSkinData.CasinoDLCItemKeyList);
		}
		for (int i = 0; i < Num; i++)
		{
			string equipRandom = GetEquipRandom(ItemClass, Duplicatepossible, list);
			list.Add(equipRandom);
			list2.Add(ItemBase.GetItem(equipRandom));
		}
		return list2;
	}

	public static string GetConsumeRandom(int Class)
	{
		if (Class == -1)
		{
			return "";
		}
		List<ItemBase> list = new List<ItemBase>();
		foreach (ItemBase item in ALLITEMLIST)
		{
			if (item.Consume && !item.GetOff && !item.GetLock && item.ItemClassNum == Class)
			{
				list.Add(item);
			}
		}
		return list.Random(RandomClassKey.Consume).itemkey;
	}

	public static ItemBase GetPassiveRandom()
	{
		return GetPassiveRandom(Duplicatepossible: false, null, combateffectonly: false, LockDrop: false);
	}

	public static ItemBase GetPassiveRandom(bool Duplicatepossible, List<string> Exept, bool combateffectonly, bool LockDrop)
	{
		List<ItemBase> list = new List<ItemBase>();
		foreach (ItemBase item in ALLITEMLIST)
		{
			if (item is Item_Passive)
			{
				bool flag = false;
				Item_Passive item_Passive = item as Item_Passive;
				if (TSavedata.StageNum >= 5 && item_Passive.MyData.LastAreaNoDrop)
				{
					flag = true;
				}
				if (combateffectonly && (item_Passive.MyData.LastAreaNoDrop || item_Passive.MyData.Unchangeable || item_Passive.MyData.LastBattleNoDrop))
				{
					flag = true;
				}
				if (!LockDrop && item.GetLock)
				{
					flag = true;
				}
				if (TSavedata.SpRule != null && TSavedata.SpRule.RuleChange.NoUnChangeablePassive && item_Passive.MyData.Unchangeable)
				{
					flag = true;
				}
				if (!flag && !item.GetOff && !item.GetNoDrop)
				{
					list.Add(item);
				}
			}
		}
		int num = 0;
		ItemBase itemBase;
		string itemkey;
		List<string> list2;
		while (true)
		{
			itemBase = list.Random(RandomClassKey.Passive);
			itemkey = itemBase.itemkey;
			bool flag2 = false;
			new GDEItem_PassiveData(itemkey);
			list2 = null;
			if (!Duplicatepossible)
			{
				list2 = TSavedata.PassiveList;
			}
			List<string> list3 = new List<string>();
			if (Exept != null)
			{
				list3.AddRange(Exept);
			}
			if (!CharacterSkinData.SteamDLCCheck(2780000u))
			{
				list3.AddRange(CharacterSkinData.SwimDLCItemKeyList);
			}
			if (!CharacterSkinData.SteamDLCCheck(3193720u))
			{
				list3.AddRange(CharacterSkinData.CasinoDLCItemKeyList);
			}
			if (list2 != null)
			{
				list3.AddRange(list2);
			}
			foreach (string item2 in list3)
			{
				if (item2 == itemkey)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				break;
			}
			num++;
			if (num >= 100)
			{
				list2.Clear();
			}
		}
		list2?.Add(itemkey);
		return itemBase.Clone();
	}

	public static List<ItemBase> GetPassive_NoOverlap(int Num, List<string> Exept = null, bool Duplicatepossible = false, bool combateffectonly = false, bool LockDrop = false)
	{
		List<string> list = new List<string>();
		List<ItemBase> list2 = new List<ItemBase>();
		if (Exept != null)
		{
			list.AddRange(Exept);
		}
		for (int i = 0; i < Num; i++)
		{
			ItemBase passiveRandom = GetPassiveRandom(Duplicatepossible, list, combateffectonly, LockDrop);
			list.Add(passiveRandom.itemkey);
			list2.Add(passiveRandom);
		}
		return list2;
	}

	public static void UIStateChange(bool Story, bool Azar)
	{
		if (Story)
		{
			FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
			UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		}
		if (Azar)
		{
			FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		}
	}

	public static int ItemClassToNum(string key)
	{
		if (key == GDEItemKeys.ItemClass_Common)
		{
			return 0;
		}
		if (key == GDEItemKeys.ItemClass_UnCommon)
		{
			return 1;
		}
		if (key == GDEItemKeys.ItemClass_Rare)
		{
			return 2;
		}
		if (key == GDEItemKeys.ItemClass_Unique)
		{
			return 3;
		}
		if (key == GDEItemKeys.ItemClass_Legendary)
		{
			return 4;
		}
		return 99;
	}

	public static string NumToItemClass(int Num)
	{
		return Num switch
		{
			0 => GDEItemKeys.ItemClass_Common, 
			1 => GDEItemKeys.ItemClass_UnCommon, 
			2 => GDEItemKeys.ItemClass_Rare, 
			3 => GDEItemKeys.ItemClass_Unique, 
			4 => GDEItemKeys.ItemClass_Legendary, 
			_ => "", 
		};
	}

	public static BattleAlly TempBattleChar(GDECharacterData CData)
	{
		Character character = new Character();
		character.Set_AllyData(CData);
		character.Hp = character.get_stat.maxhp;
		return new BattleAlly
		{
			Info = character,
			NullCheck = true,
			MyTeam = TempBattleTeam
		};
	}

	public static Buff FieldBuffAdd(string key)
	{
		Buff buff = Buff.DataToBuff(new GDEBuffData(key), null, null);
		buff.Init();
		TSavedata.LucyBuffs.Add(buff);
		return buff;
	}

	public static void FieldBuffAdd(Buff buff)
	{
		buff.Init();
		TSavedata.FieldBuffs.Add(buff);
	}

	public static void GameEndInit(bool SaveDelete = true)
	{
		Action completionCallback = delegate
		{
			MasterAudio.StopBus("BattleBGM");
		};
		Action completionCallback2 = delegate
		{
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("BGM");
		};
		MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 1f, completionCallback2, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("BGM", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("Ambi", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
		TSavedata.DeletedFile = SaveDelete;
		SaveManager.savemanager.Save();
		if (BattleSystem.instance != null)
		{
			SceneManager.UnloadSceneAsync("Battle");
		}
		if (SaveDelete)
		{
			SceneManager.LoadScene("Field");
		}
		AddressableLoadManager.UnloadAllAddressableData();
	}

	public static void init()
	{
		if (!_DatabaseInit)
		{
			DataBaseInit();
			_DatabaseInit = true;
		}
		EnemyCastView = false;
		if (TSavedata == null)
		{
			TSavedata = new TempSaveData();
		}
		TSavedata.LucyInfo = new Character();
		TSavedata.LucyInfo.LucyInit();
		TSavedata.Party = new List<Character>();
		TSavedata.Inventory = new List<ItemBase>();
		TSavedata.ActiveInventory = new List<ItemBase>();
		TSavedata.PassiveList = new List<string>();
		TSavedata.ActiveList = new List<string>();
		TSavedata.EquipList_Legendary = new List<string>();
		TSavedata.LucySkillList_Legendary = new List<string>();
		TSavedata.EquipList_Unique = new List<string>();
		TSavedata.Passive_Itembase = new List<ItemBase>();
		TSavedata.DonAliveChars = new List<string>();
		TSavedata.SoulUpgrade = default(PartySoulUpgrade);
		TSavedata.FieldBuffs = new List<Buff>();
		TSavedata.LucySkills = new List<string>();
		TSavedata.CampDialogueKeys = new List<string>();
		TSavedata.RandomEvent_ChooseEvents = new List<string>();
		TSavedata.RandomEvent_ChooseEvents_Rare = new List<string>();
		TSavedata.IlyaPassive = new List<string>();
		TSavedata.PartyPlusStat = new Stat();
		TSavedata.CharacterUsedkey = new List<string>();
		TSavedata.StageBattleNum = 0;
		TSavedata.CantStoryAndAchievethisrun = false;
		TSavedata.StageGetedBattleSoul = 0;
		TSavedata.StorePassiveBuyNum = 0;
		TSavedata.GeneratorNum = 0;
		TSavedata.StageArkPartOn = false;
		TSavedata.HighTierReward = new List<string>();
		TSavedata.HiddenChestReward = new List<int>();
		TSavedata.Stage6Reward = new List<int>();
		TSavedata.EnemyQueueList = new List<string>();
		TSavedata.NowStageMapKey = "";
		TSavedata.UseNecklaceOn = false;
		TSavedata.LastBossTry = 0;
		TSavedata.MasterBossTry = 0;
		TSavedata.TimeTick = 0L;
		TSavedata.CustomValues = new List<CustomValue>();
		TSavedata.randomSave = new RandomSave();
		TSavedata.GoRedWild = false;
		TSavedata.Data_MasterMapStore = new SpecialStoreSave();
		TSavedata.Data_SpecialStoreSave = new SpecialStoreSave();
		CautionBuffs = new List<string>();
		WorkinprogressSkill = new GDESkillData(GDEItemKeys.Skill_ES_DefultAttack);
		if (BattleLucy != null)
		{
			BattleLucy.Buffs = new List<Buff>();
			BattleLucy.Info.Buffs_Field = new List<Buff>();
		}
		if (Gold >= 1)
		{
			SaveManager.NowData.SaveMoney += (int)((float)TSavedata._Gold * 0.8f);
		}
		Gold = 0;
		Soul = 0;
		AP = 3;
		TSavedata.StageNum = 0;
		TSavedata.IsReplay = false;
		TSavedata._ReplayType = ReplayType.None;
		MaxInventory = 18;
		BattleQueue = "";
		BattlePreset = "";
		BattleReward = "";
		BattleMap = "";
		TSavedata.GameStarted = false;
		GameStarted = false;
		SpalcialRule = "";
		TSavedata._PartySpeed = 0;
		TSavedata.item_StraightFlushPer = 0;
		TSavedata.Item_FoxOrb = 0;
		TSavedata.CampAnvilPlus = false;
		TSavedata.ArkPassivePlus = 0;
		TSavedata.MaxinventoryNumPlus = 0;
		TSavedata.PhoenixKick = 0;
		TSavedata.SilverStein_4_Rare = 0;
		TSavedata.Phoenix6 = false;
		TSavedata.SwordSanctuary = false;
		TSavedata.TheInquisition = false;
		TSavedata.SunMoonStarQuest = 0;
		RunPlayTime.Reset();
		RunPlayTime.Start();
		TSavedata.IdentifyItems = new List<string>();
		TSavedata.GameClear = false;
		ScrollImages = new List<ScrollSprite>();
		TSavedata.BossClear = false;
		TSavedata.LerynPassive = false;
		TSavedata.ArkKeyOn = false;
		TSavedata.bMist = null;
		TSavedata.NowBossQueueKeys = new List<string>();
		TSavedata.CanOpenCharStat = true;
		TSavedata.IsGetDLCTicket = false;
		TSavedata.IsGetDLCTicket_Casino = false;
		if (PartyInventory.Ins != null)
		{
			PartyInventory.Ins.SpruleTooltip.TooltipString = "";
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out dataKeys);
		GDEImageDatasData gDEImageDatasData = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_Scrolls);
		List<Sprite> list = new List<Sprite>();
		foreach (string item in gDEImageDatasData.Sprites_Path)
		{
			list.Add(AddressableLoadManager.LoadAsyncCompletion<Sprite>(item, AddressableLoadManager.ManageType.None));
		}
		list = Misc.Shuffle(list);
		for (int i = 0; i < dataKeys.Count; i++)
		{
			ScrollImages.Add(new ScrollSprite(dataKeys[i], list[i]));
		}
		for (int j = 0; j < MaxInventory; j++)
		{
			TSavedata.Inventory.Add(null);
		}
		for (int k = 0; k < 4; k++)
		{
			TSavedata.Passive_Itembase.Add(null);
		}
		if (TSavedata.ActiveInventory.Count == 0)
		{
			TSavedata.ActiveInventory.Add(null);
		}
		if (PartyInventory.Ins != null)
		{
			PartyInventory.Ins.UpdateInvenUI();
		}
		else
		{
			PartyInventory.Init();
		}
		SaveManager.AudioInit();
		ArkUnlockUpdate();
	}

	public static string GetHighTierReward()
	{
		List<string> list = new List<string>();
		list.Add(GDEItemKeys.Item_Consume_GoldenApple);
		list.Add(GDEItemKeys.Item_Consume_SkillBookLucy);
		list.Add(GDEItemKeys.Item_Consume_Celestial);
		list.Add(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare);
		foreach (string item in TSavedata.HighTierReward)
		{
			list.Remove(item);
		}
		if (list.Count == 0)
		{
			list.AddRange(TSavedata.HighTierReward);
			TSavedata.HighTierReward.Clear();
		}
		string text = list.Random(RandomClassKey.HighTierReward);
		TSavedata.HighTierReward.Add(text);
		return text;
	}

	public static void DataBaseInit()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Skill, out dataKeys);
		_ALLSKILLLIST = new List<GDESkillData>();
		_ALLRARESKILLLIST = new List<GDESkillData>();
		foreach (string item in dataKeys)
		{
			if (!(item != ""))
			{
				continue;
			}
			GDESkillData gDESkillData = new GDESkillData(item);
			if (gDESkillData.NoDrop)
			{
				continue;
			}
			gDESkillData.KeyID = gDESkillData.Key;
			bool flag = (CharacterSkinData.SteamDLCCheck(2780000u) || !CharacterSkinData.SwimDLCSkillKeyList.Contains(gDESkillData.KeyID)) && (CharacterSkinData.SteamDLCCheck(3193720u) || !CharacterSkinData.CasinoDLCSkillKeyList.Contains(gDESkillData.KeyID));
			if (gDESkillData.Rare)
			{
				if (flag)
				{
					_ALLRARESKILLLIST.Add(gDESkillData);
				}
			}
			else if (item != GDEItemKeys.Skill_S_Lucy_25 && flag)
			{
				_ALLSKILLLIST.Add(gDESkillData);
			}
		}
		List<string> dataKeys2 = new List<string>();
		List<string> dataKeys3 = new List<string>();
		List<string> dataKeys4 = new List<string>();
		List<string> dataKeys5 = new List<string>();
		List<string> dataKeys6 = new List<string>();
		List<string> list = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Equip, out dataKeys2);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Active, out dataKeys3);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Consume, out dataKeys4);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Passive, out dataKeys5);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys6);
		list.AddRange(dataKeys2);
		list.AddRange(dataKeys3);
		list.AddRange(dataKeys4);
		list.AddRange(dataKeys5);
		list.AddRange(dataKeys6);
		ALLITEMLIST = new List<ItemBase>();
		foreach (string item2 in list)
		{
			ItemBase itemBase = null;
			try
			{
				itemBase = ItemBase.GetItem(item2);
			}
			catch
			{
			}
			if (itemBase != null && (CharacterSkinData.SteamDLCCheck(2780000u) || !CharacterSkinData.SwimDLCItemKeyList.Contains(itemBase.itemkey)) && (CharacterSkinData.SteamDLCCheck(3193720u) || !CharacterSkinData.CasinoDLCItemKeyList.Contains(itemBase.itemkey)))
			{
				ALLITEMLIST.Add(itemBase);
			}
		}
	}

	public static string LucyRandomSkill()
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in ALLSKILLLIST)
		{
			if ((!CharacterSkinData.SwimDLCSkillKeyList.Contains(item.KeyID) || CharacterSkinData.SteamDLCCheck(2780000u)) && (!CharacterSkinData.CasinoDLCSkillKeyList.Contains(item.KeyID) || CharacterSkinData.SteamDLCCheck(3193720u)) && item.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item.User == "Lucy" && item.Key != GDEItemKeys.Skill_S_Lucy_25)
			{
				list.Add(item);
			}
		}
		int num = 0;
		GDESkillData Temp;
		while (true)
		{
			num++;
			if (num >= 100)
			{
				TSavedata.LucySkillList_Legendary.Clear();
			}
			Temp = list.Random(RandomClassKey.LucyRare);
			if ((!Temp.Lock || SaveManager.IsUnlock(Temp.Key)) && !Temp.NoDrop && TSavedata.LucySkillList_Legendary.Find((string a) => a == Temp.Key) == null)
			{
				break;
			}
		}
		TSavedata.LucySkillList_Legendary.Add(Temp.Key);
		return Temp.Key;
	}

	public static List<Skill> GetLucySkill(bool isDrawSkill = false)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item in ALLSKILLLIST)
		{
			if ((CharacterSkinData.SwimDLCSkillKeyList.Contains(item.KeyID) && !CharacterSkinData.SteamDLCCheck(2780000u)) || (CharacterSkinData.CasinoDLCSkillKeyList.Contains(item.KeyID) && !CharacterSkinData.SteamDLCCheck(3193720u)))
			{
				continue;
			}
			if (isDrawSkill)
			{
				if (item.User.Contains("LucyDraw") && SaveManager.IsUnlock(item))
				{
					list2.Add(item);
				}
			}
			else if (item.User == "Lucy" && SaveManager.IsUnlock(item))
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		foreach (GDESkillData item2 in list2)
		{
			list.Add(Skill.TempSkill(item2.Key, TempBattleTeam.DummyChar, TempBattleTeam).CloneSkill());
		}
		return list;
	}

	public static string PublicRandomSkill()
	{
		GDESkillData gDESkillData;
		do
		{
			gDESkillData = ALLSKILLLIST.Random(RandomClassKey.PublicSkill);
		}
		while ((gDESkillData.Lock && !SaveManager.IsUnlock(gDESkillData.Key)) || gDESkillData.NoDrop || !(gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill));
		return gDESkillData.Key;
	}

	public static List<string> UnlockCheck(List<string> keys)
	{
		int i;
		for (i = 0; i < keys.Count; i++)
		{
			if (SaveManager.NowData.unlockList.UnlockItems.Find((string str) => str == keys[i]) != null)
			{
				keys.RemoveAt(i);
				i--;
			}
		}
		return keys;
	}

	public static void AddEquipUnlock()
	{
		List<ItemBase> list = new List<ItemBase>();
		list = new List<ItemBase>();
		foreach (ItemBase j in ALLITEMLIST)
		{
			if (!j.GetOff && j.GetLock && j.GetisEquip && !j.GetSpecialUnlock && SaveManager.NowData.unlockList.EquipKey.Find((string a) => a == j.itemkey) == null)
			{
				list.Add(j);
			}
		}
		if (list.Count != 0)
		{
			ItemBase itemBase = list.Random();
			SaveManager.NowData.unlockList.EquipKey.Add(itemBase.itemkey);
			list.Remove(itemBase);
		}
	}

	public static void AddPassiveUnlock()
	{
		List<ItemBase> list = new List<ItemBase>();
		list = new List<ItemBase>();
		foreach (ItemBase j in ALLITEMLIST)
		{
			if (j is Item_Passive && !j.GetOff && j.GetLock && !j.GetSpecialUnlock && SaveManager.NowData.unlockList.PassiveKey.Find((string a) => a == j.itemkey) == null)
			{
				list.Add(j);
			}
		}
		if (list.Count != 0)
		{
			ItemBase itemBase = list.Random();
			SaveManager.NowData.unlockList.PassiveKey.Add(itemBase.itemkey);
			list.Remove(itemBase);
		}
	}

	public static void AddLucySKillUnlock()
	{
		List<GDESkillData> list = new List<GDESkillData>();
		list = new List<GDESkillData>();
		foreach (GDESkillData j in _ALLSKILLLIST)
		{
			if (j.Category.Key == GDEItemKeys.SkillCategory_LucySkill && Skill.GetLock(j.KeyID) && !j.SpecialUnlock && j.User == "Lucy" && SaveManager.NowData.unlockList.LucySkillKey.Find((string a) => a == j.KeyID) == null)
			{
				list.Add(new GDESkillData(j.KeyID));
			}
		}
		for (int num = 0; num < 1; num++)
		{
			if (list.Count != 0)
			{
				GDESkillData gDESkillData = list.Random();
				SaveManager.NowData.unlockList.LucySkillKey.Add(gDESkillData.Key);
				list.Remove(gDESkillData);
			}
		}
	}

	public static void AddPublicSkillUnlock()
	{
		List<GDESkillData> list = new List<GDESkillData>();
		list = new List<GDESkillData>();
		foreach (GDESkillData j in _ALLSKILLLIST)
		{
			if (j.Category.Key == GDEItemKeys.SkillCategory_PublicSkill && Skill.GetLock(j.KeyID) && !j.SpecialUnlock && SaveManager.NowData.unlockList.PublicSkillKey.Find((string a) => a == j.KeyID) == null)
			{
				list.Add(new GDESkillData(j.KeyID));
			}
			else if (j.Category.Key == GDEItemKeys.SkillCategory_LucySkill && Skill.GetLock(j.KeyID) && !j.SpecialUnlock && SaveManager.NowData.unlockList.PublicSkillKey.Find((string a) => a == j.KeyID) == null && (j.User == "LucyDraw3" || j.User == "LucyDraw"))
			{
				list.Add(new GDESkillData(j.KeyID));
			}
		}
		for (int num = 0; num < 2; num++)
		{
			if (list.Count != 0)
			{
				GDESkillData gDESkillData = list.Random();
				SaveManager.NowData.unlockList.PublicSkillKey.Add(gDESkillData.Key);
				list.Remove(gDESkillData);
			}
		}
	}

	public static void ArkUnlockUpdate()
	{
		SaveManager.NowData.unlockList.EquipKey = UnlockCheck(SaveManager.NowData.unlockList.EquipKey);
		SaveManager.NowData.unlockList.PassiveKey = UnlockCheck(SaveManager.NowData.unlockList.PassiveKey);
		SaveManager.NowData.unlockList.LucySkillKey = UnlockCheck(SaveManager.NowData.unlockList.LucySkillKey);
		SaveManager.NowData.unlockList.PublicSkillKey = UnlockCheck(SaveManager.NowData.unlockList.PublicSkillKey);
		if (SaveManager.NowData.unlockList.LucySkillKey.Count == 0 && SaveManager.NowData.unlockList.PublicSkillKey.Count == 0)
		{
			AddLucySKillUnlock();
			AddPublicSkillUnlock();
			if (0 + SaveManager.NowData.unlockList.LucySkillKey.Count + SaveManager.NowData.unlockList.PublicSkillKey.Count < 4)
			{
				for (int i = 0; i < 2; i++)
				{
					AddLucySKillUnlock();
				}
			}
			if (0 + SaveManager.NowData.unlockList.LucySkillKey.Count + SaveManager.NowData.unlockList.PublicSkillKey.Count < 4)
			{
				for (int j = 0; j < 2; j++)
				{
					AddPublicSkillUnlock();
				}
			}
		}
		if (SaveManager.NowData.unlockList.EquipKey.Count == 0 && SaveManager.NowData.unlockList.PassiveKey.Count == 0)
		{
			for (int k = 0; k < 2; k++)
			{
				AddEquipUnlock();
			}
			AddPassiveUnlock();
			if (0 + SaveManager.NowData.unlockList.PassiveKey.Count + SaveManager.NowData.unlockList.EquipKey.Count < 4)
			{
				for (int l = 0; l < 2; l++)
				{
					AddEquipUnlock();
				}
			}
			if (0 + SaveManager.NowData.unlockList.PassiveKey.Count + SaveManager.NowData.unlockList.EquipKey.Count < 4)
			{
				for (int m = 0; m < 2; m++)
				{
					AddPassiveUnlock();
				}
			}
		}
		SaveManager.savemanager.Save();
	}

	public static int FindItem(string Key)
	{
		for (int i = 0; i < TSavedata.Inventory.Count; i++)
		{
			if (TSavedata.Inventory[i] != null && TSavedata.Inventory[i].itemkey == Key)
			{
				return i;
			}
		}
		return -1;
	}

	public static List<Skill_Extended> GetEnforce(bool Weak, Skill SelectSkill = null)
	{
		List<Skill_Extended> list = new List<Skill_Extended>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SkillExtended, out dataKeys);
		if (Weak)
		{
			foreach (string item in dataKeys)
			{
				GDESkillExtendedData gDESkillExtendedData = new GDESkillExtendedData(item);
				if (gDESkillExtendedData.Drop && gDESkillExtendedData.Debuff)
				{
					list.Add(Skill_Extended.DataToExtended(gDESkillExtendedData));
				}
			}
		}
		else
		{
			foreach (string item2 in dataKeys)
			{
				GDESkillExtendedData Temp = new GDESkillExtendedData(item2);
				if (Temp.Drop && !Temp.Debuff && (Temp.NeedCharacter == "" || TSavedata.Party.Find((Character a) => a.KeyData == Temp.NeedCharacter) != null))
				{
					list.Add(Skill_Extended.DataToExtended(Temp));
				}
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			bool flag = false;
			if (SelectSkill == null)
			{
				foreach (BattleAlly battleally in Battleallys)
				{
					foreach (Skill skill in battleally.Skills)
					{
						if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && list[num].CanSkillEnforce(skill) && list[num].CanSkillEnforceChar(skill))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			else if (!SelectSkill.Enforce && !SelectSkill.Enforce_CantUse && !SelectSkill.Enforce_Weak && SelectSkill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && list[num].CanSkillEnforce(SelectSkill) && list[num].CanSkillEnforceChar(SelectSkill))
			{
				flag = true;
			}
			if (!flag)
			{
				list.RemoveAt(num);
				num--;
			}
		}
		return list;
	}

	public static List<Skill_Extended> GetBattleEnforce(Skill skill)
	{
		List<Skill_Extended> list = new List<Skill_Extended>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SkillExtended, out dataKeys);
		foreach (string item in dataKeys)
		{
			GDESkillExtendedData Temp = new GDESkillExtendedData(item);
			if (Temp.Drop && !Temp.Debuff && (Temp.NeedCharacter == "" || BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == Temp.NeedCharacter) != null) && Temp.Key != GDEItemKeys.SkillExtended_SkillEn_BattleStartDraw)
			{
				list.Add(Skill_Extended.DataToExtended(Temp));
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			bool flag = false;
			if (skill == null)
			{
				foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
				{
					foreach (Skill skill2 in aliveChar.Skills)
					{
						if (!skill2.Enforce && !skill2.Enforce_CantUse && !skill2.Enforce_Weak && list[num].CanSkillEnforce(skill2) && list[num].CanSkillEnforceChar(skill2))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			else if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && list[num].CanSkillEnforce(skill) && list[num].CanSkillEnforceChar(skill))
			{
				flag = true;
			}
			if (!flag)
			{
				list.RemoveAt(num);
				num--;
			}
		}
		return list;
	}

	public static bool SpRuleCheck(Type type)
	{
		if (TSavedata.SpRule == null)
		{
			return false;
		}
		if (type.Equals(TSavedata.SpRule.GetType()))
		{
			return true;
		}
		return false;
	}
}
