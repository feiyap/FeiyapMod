using System;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

[Serializable]
public class NewSaveData
{
	public int TimeMoney;

	public int LoopNum;

	public int TryNum;

	public bool IntrolEnd;

	public bool TutorialEnd;

	public bool ViewDream1;

	public bool ViewLoop;

	public bool ViewReti;

	public int KingFlag;

	public bool IsArchiveEnter;

	public bool HiddenHatchFound;

	public bool CrimsonEnter;

	public bool OpenChallenge;

	public string SaveTime;

	public int SaveMoney;

	public bool CheckLoopMap;

	public string SaveedKey;

	public bool Try1Ark;

	public List<bool> TutorialFlags = new List<bool>();

	public int Journals;

	public bool MiyaTalk;

	public Option GameOptions;

	public UnlockList unlockList;

	public int GameVersion;

	public int Stage1ClearNum;

	public int PharosKill;

	public int WitchKill;

	public int JokerKill;

	public int TheLightKill;

	public int LianUnlockNum;

	public bool LianTutorialBook;

	public bool StoreQuestClear;

	public int DorchiKill;

	public bool FountainOblivion;

	public Statistics statistics = new Statistics();

	public StoryData storydata = new StoryData();

	public string LucySkin;

	public string _lucyBasicSkillKey = GDEItemKeys.Skill_S_Lucy_0;

	public int HuzUnlockGold;

	public int Quest_Dorchi;

	public bool ModeSelectView;

	public List<string> SavedPreviousItems = new List<string>();

	public List<FriendShipItem> FriendShipItems = new List<FriendShipItem>();

	public List<string> DLCTicketItems = new List<string>();

	public List<SkinData> EnableSkins = new List<SkinData>();

	public bool VendingRefill;

	public List<string> VendingItems = new List<string>();

	public List<string> VendingBuyItems = new List<string>();

	public List<bool> TalkMarkFlag = new List<bool>();

	public bool TalkMarkStoryBookFlag;

	public bool RecordTimelineOn
	{
		get
		{
			if (SaveManager.NowData.storydata.MainStoryProgress >= 4)
			{
				return true;
			}
			return false;
		}
	}

	public void SaveInit(Option Setoption = default(Option))
	{
		unlockList = default(UnlockList);
		unlockList.EquipKey = new List<string>();
		unlockList.PassiveKey = new List<string>();
		unlockList.LucySkillKey = new List<string>();
		unlockList.PublicSkillKey = new List<string>();
		unlockList.UnlockItems = new List<string>();
		unlockList.UnlockBoss = new List<string>();
		unlockList.SkillPreView = new List<string>();
		unlockList.UnlockCharacter = new List<string>();
		unlockList.UnlockRecord = new List<string>();
		unlockList.FoundConsumable = new List<string>();
		unlockList.FoundEquip = new List<string>();
		unlockList.FoundMonster = new List<string>();
		unlockList.FoundPassive = new List<string>();
		unlockList.FoundActive = new List<string>();
		unlockList.UnlockDictsKey = new List<string>();
		unlockList.NewCheckKey = new List<string>();
		unlockList.UnlockSpecialRuleKey = new List<string>();
		unlockList.ClearCheck_SpecialRule_Normal = new List<string>();
		unlockList.ClearCheck_SpecialRule_Expert = new List<string>();
		TimeMoney = 0;
		LoopNum = 499;
		GameVersion = 13;
		if (Setoption.resolution != 0)
		{
			GameOptions = Setoption;
		}
		else if (SaveManager.NowSaveSlot != null)
		{
			SaveManager.NowSaveSlot.SaveOptionData();
		}
		else
		{
			GameOptions.SoundMainVolume = 90;
			GameOptions.SoundBGMVolume = 70;
			GameOptions.SoundEffectVolume = 100;
			GameOptions.resolution = Screen.resolutions.Length - 1;
		}
		GameOptions.PlayerMainKey = new List<int>();
		GameOptions.PlayerSubKey = new List<int>();
		LucySkin = "skin_1";
		TutorialEnd = false;
		Debug.Log("Save Inited");
		for (int i = 0; i < 30; i++)
		{
			TutorialFlags.Add(item: false);
		}
		for (int j = 0; j < 4; j++)
		{
			TalkMarkFlag.Add(item: true);
		}
		SaveManager.savemanager.Save();
		if (Application.systemLanguage == SystemLanguage.Korean)
		{
			GameOptions.Language = 0;
		}
		else if (Application.systemLanguage == SystemLanguage.Japanese)
		{
			GameOptions.Language = 2;
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.Chinese)
		{
			GameOptions.Language = 3;
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseTraditional)
		{
			GameOptions.Language = 4;
		}
		else
		{
			GameOptions.Language = 1;
		}
		int saveLanguage = SaveManager.NowSaveSlot.SaveLanguage;
		SaveManager.NowSaveSlot.SaveInit();
		SaveManager.NowSaveSlot.LoadOptionData();
		SaveManager.NowSaveSlot.SaveLanguage = saveLanguage;
		SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
	}

	public void OldDataInput(SaveData oldsave)
	{
		TimeMoney = oldsave.TimeMoney;
		LoopNum = oldsave.LoopNum;
		TryNum = oldsave.TryNum;
		TutorialEnd = oldsave.TutorialEnd;
		ViewDream1 = oldsave.ViewDream1;
		ViewLoop = oldsave.ViewLoop;
		ViewReti = oldsave.ViewReti;
		SaveedKey = oldsave.SaveedKey;
		Try1Ark = oldsave.Try1Ark;
		TutorialFlags = oldsave.TutorialFlags;
		Journals = oldsave.Journals;
		MiyaTalk = oldsave.MiyaTalk;
		GameOptions = oldsave.GameOptions;
		unlockList = oldsave.unlockList;
		GameVersion = oldsave.GameVersion;
		Stage1ClearNum = oldsave.Stage1ClearNum;
		PharosKill = oldsave.PharosKill;
		WitchKill = oldsave.WitchKill;
		SavedPreviousItems = oldsave.SavedPreviousItems;
		FriendShipItems = oldsave.FriendShipItems;
		TalkMarkFlag = oldsave.TalkMarkFlag;
		DLCTicketItems = oldsave.DLCTicketItems;
	}
}
