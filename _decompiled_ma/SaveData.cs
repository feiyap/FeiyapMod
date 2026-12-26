using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
	public int TimeMoney;

	public int LoopNum;

	public int TryNum;

	public bool TutorialEnd;

	public bool ViewDream1;

	public bool ViewLoop;

	public bool ViewReti;

	public bool IsArchiveEnter;

	public string SaveedKey;

	public bool Try1Ark;

	public List<string> LerrynShop;

	public List<bool> TutorialFlags = new List<bool>();

	public int Journals;

	public bool MiyaTalk;

	public Option GameOptions;

	public UnlockList unlockList;

	public int GameVersion = 3;

	public int Stage1ClearNum;

	public int PharosKill;

	public int WitchKill;

	public List<string> ClearChar;

	public List<string> SavedPreviousItems = new List<string>();

	public List<string> DLCTicketItems = new List<string>();

	public List<FriendShipItem> FriendShipItems = new List<FriendShipItem>();

	public List<bool> TalkMarkFlag = new List<bool>();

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

	public void SaveInit()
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
		unlockList.FoundConsumable = new List<string>();
		unlockList.FoundEquip = new List<string>();
		unlockList.FoundMonster = new List<string>();
		unlockList.FoundPassive = new List<string>();
		unlockList.FoundActive = new List<string>();
		unlockList.UnlockDictsKey = new List<string>();
		unlockList.NewCheckKey = new List<string>();
		TimeMoney = 0;
		LoopNum = 499;
		GameOptions.Language = 1;
		GameOptions.SoundMainVolume = 90;
		GameOptions.SoundBGMVolume = 70;
		GameOptions.SoundEffectVolume = 100;
		GameOptions.resolution = Screen.resolutions.Length - 1;
		GameOptions.PlayerMainKey = new List<int>();
		GameOptions.PlayerSubKey = new List<int>();
		TutorialEnd = false;
		Debug.Log("Save Inited");
		for (int i = 0; i < 30; i++)
		{
			TutorialFlags.Add(item: false);
		}
		SaveManager.savemanager.Save();
		if (Application.systemLanguage == SystemLanguage.Korean)
		{
			GameOptions.Language = 0;
			SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
		}
		else if (Application.systemLanguage == SystemLanguage.Japanese)
		{
			GameOptions.Language = 2;
			SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.Chinese)
		{
			GameOptions.Language = 3;
			SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseTraditional)
		{
			GameOptions.Language = 4;
			SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
		}
		else
		{
			GameOptions.Language = 1;
			SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: true);
		}
	}
}
