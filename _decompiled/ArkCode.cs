using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class ArkCode : MonoBehaviour
{
	public GameObject MainArk;

	public GameObject LucyRoom;

	public Transform LucyRoomStartPos;

	private Transform CameraPos;

	private bool RecMode;

	public GameObject LabStartUI;

	public GameObject LabStoreUI;

	public GameObject NPCs;

	public GameObject Try1Arkobject;

	public MapChange ReturnArkChange;

	public MapChange StageStartMap;

	public MapChange MapChangeLucyRoom;

	public CutSceneMain LucyRoomStartAni;

	public Dialogue DemoNotice;

	private LoopScript StartUI;

	public GameObject LucyRoomIn;

	public GameObject LucyRoomEventIn;

	public Dialogue PrologueLucyRoom;

	public GameObject Vending;

	public GameObject Rerin;

	public GameObject ReturnArkCol;

	public GameObject GameStartDoor_Start;

	public GameObject GameStartDoor;

	public GameObject HopemodeinfoUI;

	public GameObject RecordNewAlarmUI;

	private GameObject TempAlarmObj;

	public GameObject Story_7;

	public List<DialogueTree> AzarTalks;

	public Dialogue MiyaTalk1;

	public Dialogue MiyaTalk2;

	[HideInInspector]
	public DialogueTree AzarTalkRandom;

	[HideInInspector]
	public Dialogue MiyaTalk;

	public List<GameObject> UnlockMainNPCList = new List<GameObject>();

	public List<GameObject> UnlockQuestNPCList = new List<GameObject>();

	public Dialogue MonkDialogue;

	public GameObject MonkEventObj;

	public GameObject MonkTalkMarkObj;

	public GameObject AzarTalkEvent1_ark;

	public GameObject AzarTalkEvent2_ark;

	public Dialogue Azar_Dial;

	public Dialogue Phonix_Dial;

	public DialogueTree AzarDial_Stroy2End;

	public DialogueTree AzarDial_Stroy3End;

	public DialogueTree AzarDial_Stroy4End;

	public GameObject AzarNomalNPC;

	public GameObject AzarStory4;

	public DialogueTree PhoenixDial_Story4End;

	public Dialogue MainStory5_3;

	public GameObject MainStory5Obj;

	public GameObject LucyRoomDoorObj;

	public Transform RoomTr;

	public GameObject SelectFreeOrStoryModeObj;

	public GameObject SelectToStoryObj;

	public GameObject SelectToFreeObj;

	public GameObject StoryLucy5LerynDialogueObj;

	public EventObject ReturnDoor;

	public List<GameObject> TalkMarkList = new List<GameObject>();

	public List<SkinSpineChange> SkinSpineList = new List<SkinSpineChange>();

	public GameObject Origin_NarhanObj;

	public GameObject Casino_NarhanObj;

	public GameObject Origin_JohanObj;

	public GameObject Quest_JohanObj;

	public void NewAlramOff()
	{
		if ((bool)GameObject.Find("NewAlarm"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("NewAlarm"));
		}
	}

	private void Start()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9)
		{
			PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
		}
		PlayData.SpalcialRule = "";
		if (PlayData.DreamWakeScene)
		{
			PlayData.DreamWakeScene = false;
			LucyRoomStartAni.GetComponent<Animator>().Play("LucyDreamWakeUp");
		}
		AzarTalkEvent2_ark.SetActive(value: false);
		AzarTalkEvent1_ark.SetActive(value: false);
		MonkEventObj.SetActive(value: false);
		MonkTalkMarkObj.SetActive(value: false);
		if (!PlayData.StoryPart)
		{
			if (SaveManager.NowData.TryNum == 0)
			{
				AzarTalkEvent1_ark.SetActive(value: true);
			}
			else
			{
				_ = SaveManager.NowData.TryNum;
				_ = 1;
			}
		}
		AzarTalkRandom = AzarTalks.Random();
		if (SaveManager.NowData.MiyaTalk)
		{
			MiyaTalk = MiyaTalk2;
		}
		else
		{
			MiyaTalk = MiyaTalk1;
		}
		foreach (GameObject unlockMainNPC in UnlockMainNPCList)
		{
			unlockMainNPC.SetActive(value: false);
		}
		foreach (GameObject unlockQuestNPC in UnlockQuestNPCList)
		{
			unlockQuestNPC.SetActive(value: false);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Phoenix).PlayNum >= 1)
		{
			UnlockMainNPCList[0].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_MissChain).PlayNum >= 1)
		{
			UnlockMainNPCList[1].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Hein).PlayNum >= 1)
		{
			UnlockMainNPCList[2].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Control).PlayNum >= 1)
		{
			UnlockMainNPCList[3].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Priest).PlayNum >= 1)
		{
			UnlockMainNPCList[4].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Sizz).PlayNum >= 1)
		{
			UnlockMainNPCList[5].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_ShadowPriest).PlayNum >= 1)
		{
			UnlockMainNPCList[6].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Trisha).PlayNum >= 1)
		{
			UnlockMainNPCList[7].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Prime).PlayNum >= 1)
		{
			UnlockMainNPCList[8].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_SilverStein).PlayNum >= 1)
		{
			UnlockMainNPCList[9].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Queen).PlayNum >= 1)
		{
			UnlockMainNPCList[10].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Mement).PlayNum >= 1)
		{
			UnlockMainNPCList[11].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red).PlayNum >= 1)
		{
			UnlockMainNPCList[12].SetActive(value: true);
			UnlockMainNPCList[13].SetActive(value: true);
		}
		if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Ilya).PlayNum >= 1)
		{
			UnlockMainNPCList[14].SetActive(value: true);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Count >= 2)
		{
			UnlockQuestNPCList[2].SetActive(value: true);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Count >= 4)
		{
			UnlockQuestNPCList[1].SetActive(value: true);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Count >= 6 && Misc.RandomPer(100, 10) && SaveManager.NowData.TryNum >= 3)
		{
			UnlockQuestNPCList[0].SetActive(value: true);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 4 && CharacterSkinData.SteamDLCCheck(2780000u))
		{
			UnlockQuestNPCList[0].SetActive(value: true);
			if (SaveManager.NowData.storydata.MonkQuestClear)
			{
				List<string> MonkDialogues = new List<string> { "Assets/Dialogical/Dialogues/Ark_MonkAfter_1.asset", "Assets/Dialogical/Dialogues/Ark_MonkAfter_2.asset", "Assets/Dialogical/Dialogues/Ark_MonkAfter_3.asset", "Assets/Dialogical/Dialogues/Ark_MonkAfter_4.asset" };
				MonkDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MonkDialogues.Random(), AddressableLoadManager.ManageType.Stage);
				MonkDialogue.DialogueEnd.AddListener(delegate
				{
					MonkDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MonkDialogues.Random(), AddressableLoadManager.ManageType.Stage);
				});
			}
			else if (SaveManager.NowData.storydata.MonkQuestOn)
			{
				MonkEventObj.SetActive(value: false);
				MonkTalkMarkObj.SetActive(value: false);
				MonkTalkMarkObj.SetActive(value: false);
				MonkDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_0_After.asset", AddressableLoadManager.ManageType.Stage);
			}
			else
			{
				MonkEventObj.SetActive(value: true);
				MonkTalkMarkObj.SetActive(value: true);
				MonkDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_0.asset", AddressableLoadManager.ManageType.Stage);
				MonkDialogue.DialogueEnd.AddListener(delegate
				{
					MonkEventObj.SetActive(value: false);
					if (SaveManager.NowData.storydata.MonkQuestOn)
					{
						MonkTalkMarkObj.SetActive(value: false);
						MonkDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_0_After.asset", AddressableLoadManager.ManageType.Stage);
					}
				});
			}
		}
		bool flag = false;
		if (SaveManager.NowData.storydata.MainStoryProgress >= 4 && CharacterSkinData.SteamDLCCheck(3193720u) && !SaveManager.NowData.storydata.CasinoDLCQuestClear && !SaveManager.NowData.storydata.CasinoDLCQuestOn)
		{
			if (CharacterSkinData.SteamDLCCheck(2780000u) && SaveManager.NowData.storydata.MonkQuestClear)
			{
				flag = true;
			}
			else if (!CharacterSkinData.SteamDLCCheck(2780000u))
			{
				flag = true;
			}
		}
		if (flag)
		{
			CasinoNarhanOn();
		}
		else
		{
			OriginNarhanOn();
		}
		if (SaveManager.IsUnlock(GDEItemKeys.Character_Mement, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			if (SaveManager.NowData.storydata.MainStoryProgress >= 4 && !SaveManager.NowData.storydata.JohanQuestClear)
			{
				Origin_JohanObj.SetActive(value: false);
				Quest_JohanObj.SetActive(value: true);
			}
			else
			{
				Origin_JohanObj.SetActive(value: true);
				Quest_JohanObj.SetActive(value: false);
			}
		}
		if (SaveManager.NowData.GameOptions.CasualMode && SaveManager.savemanager.TempSave != null && SaveManager.savemanager.TempSave.Party.Count != 0)
		{
			SelectFreeOrStoryModeObj.SetActive(value: false);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 7)
		{
			Azar_Dial.tree = AzarDial_Stroy4End;
			Phonix_Dial.tree = PhoenixDial_Story4End;
			if (!SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.SecretReunion_Key))
			{
				StoryLucy5LerynDialogueObj.SetActive(value: true);
			}
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 6)
		{
			if (PlayData.TSavedata.HopeModeLevel == 0)
			{
				AzarNomalNPC.SetActive(value: false);
				AzarStory4.SetActive(value: true);
			}
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress >= 4)
		{
			Azar_Dial.tree = AzarDial_Stroy2End;
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 8)
		{
			AzarNomalNPC.SetActive(value: false);
		}
		CharacterSkinData.ChangeToBasicSkin();
		SkinSpineList.ForEach(delegate(SkinSpineChange v)
		{
			v.Init();
		});
	}

	public void TutorialBattle()
	{
		UIManager.inst.TextDialogue.IsUseing = false;
		FieldSystem.instance.BattleAfterDelegate = TutorialBattleEndAfterDelegate;
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_TutorialBattle1), GDEItemKeys.BattleMaps_TestMap, NomalBattle: false, Curse: false, "", GDEItemKeys.Preset_BattleTutorial1Preset);
	}

	public void TutorialBattleEndAfterDelegate()
	{
		if (!SaveManager.NowData.TutorialEnd)
		{
			StageStartMap.GetComponent<EventObject>().TargetEvent.Invoke();
		}
		else
		{
			UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		}
		ArkBGMPlay();
	}

	public void AzarStorySolo()
	{
		PlayData.SpalcialRule = GDEItemKeys.SpecialRule_Story_AzarSolo;
		CircleCollider2D[] componentsInChildren = AzarStory4.GetComponentsInChildren<CircleCollider2D>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		AzarStory4.GetComponentInChildren<CircleCollider2D>().enabled = false;
	}

	public void VendingUse()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.FriendShipVendingUI, AddressableLoadManager.ManageType.EachStage);
	}

	public void TalkMiya()
	{
		MiyaTalk.Activate();
		SaveManager.NowData.MiyaTalk = true;
	}

	public void TalkAzar()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 3)
		{
			Azar_Dial.Activate();
			return;
		}
		Azar_Dial.tree = AzarTalkRandom;
		Azar_Dial.Activate();
	}

	private void Update()
	{
		if (!StageSystem.instance.enabled)
		{
			FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		}
		if (MainArk == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (!PlayData.GameStarted)
		{
			Rerin.SetActive(value: true);
			PartyInventory.Ins.gameObject.SetActive(value: false);
			FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
			FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
			UIManager.inst.TimeMoney.SetActive(value: true);
		}
		else
		{
			UIManager.inst.TimeMoney.SetActive(value: false);
			Rerin.SetActive(value: false);
		}
		if (RecMode)
		{
			FieldSystem.instance.CamStop = true;
			FieldSystem.instance.MainCamSmooth.smoothtime = 2f;
			if (CameraPos != null)
			{
				FieldSystem.instance.MainCamSmooth.Move(CameraPos.position);
				FieldSystem.instance.MainCamSmooth.Rotate(CameraPos.rotation);
			}
		}
		if (StartUI == null && !UIManager.inst.FadePlayerstop.enabled)
		{
			LucyRoomStartAni.SimplePlay();
		}
		if (SaveManager.NowData.TryNum == 1 && SaveManager.NowData.Try1Ark)
		{
			Try1Arkobject.SetActive(value: true);
			LucyRoomIn.SetActive(value: false);
			LucyRoomEventIn.SetActive(value: true);
		}
		else
		{
			Try1Arkobject.SetActive(value: false);
			LucyRoomIn.SetActive(value: true);
			LucyRoomEventIn.SetActive(value: false);
		}
		if (SaveManager.NowData.TryNum == 0)
		{
			ReturnArkCol.SetActive(value: false);
			GameStartDoor_Start.SetActive(value: true);
			GameStartDoor.SetActive(value: false);
		}
		else
		{
			GameStartDoor_Start.SetActive(value: false);
			GameStartDoor.SetActive(value: true);
		}
		if (PlayData.StoryPart)
		{
			NPCs.SetActive(value: false);
		}
		else
		{
			NPCs.SetActive(value: true);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 6)
		{
			if (PlayData.TSavedata.HopeModeLevel == 0)
			{
				AzarNomalNPC.SetActive(value: false);
				AzarStory4.SetActive(value: true);
			}
			else
			{
				AzarNomalNPC.SetActive(value: true);
				AzarStory4.SetActive(value: false);
			}
		}
	}

	public void LucyRoomEvent()
	{
		StartCoroutine(_LucyRoomEventPrologue());
	}

	public void ArkAzarTalkCameraInit()
	{
		FieldSystem.instance.NowMap.OrthographicSize = 6f;
	}

	public IEnumerator _LucyRoomEventPrologue()
	{
		yield return new WaitForSecondsRealtime(2f);
		PrologueLucyRoom.Activate();
		UIManager.inst.LetterBoxOn = true;
		SaveManager.NowData.Try1Ark = false;
		SaveManager.NowData.TutorialEnd = true;
		PlayData.TSavedata.Party.Clear();
		PlayData.StoryPart = false;
		SaveManager.savemanager.Save();
		PlayData.GameStarted = false;
	}

	public void RoomBadAniPlay()
	{
		LucyRoomStartAni.SimplePlay();
	}

	public void DemoStart()
	{
	}

	public void MoveTutorial()
	{
		if (SaveManager.NowData.TryNum == 1)
		{
			AzarTalkEvent2_ark.SetActive(value: true);
		}
		if (SaveManager.NowData.TutorialEnd && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.WarmDay_Key) && !SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.OldPicture_Key))
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.WarmDay_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OldPicture_Key);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 3 && !SaveManager.IsUnlock(GDEItemKeys.Stage_Stage4, SaveManager.NowData.unlockList.UnlockBoss))
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_4thStage, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.Stage_Stage4);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Find((string a) => a == GDEItemKeys.Character_Phoenix) != null)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.Chiyo_Key);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 3)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OpCeremony_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.MineAccident_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OldDiary_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.News2_Key);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 4)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.NextDay_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.Meeting_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.FrozenWorld_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.LonelyGuardian_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.News3_Key);
			UnlockWindow.UnlockUseKey("BloodyMist", AddressableLoadManager.LoadAsyncCompletion<Sprite>(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_BloodyMist).Sprites_Path[2], AddressableLoadManager.ManageType.Stage), SaveManager.NowData.unlockList.UnlockSpecialRuleKey, ScriptLocalization.System_Mode.BloodyMist, ScriptLocalization.UI_Tooltip.BMist_Unlock);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 6)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.PhoenixAdventure_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.SuspiciousMeeting_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OldDiary2_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.News4_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.CommunityKeys.CommunityPost_Key, Community: true);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 7)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.ReunionAfterCentury_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.CallerPeter_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.AzarClyne_Key);
			UnlockWindow.SpecialRuleUnlock(GDEItemKeys.SpecialRule_SR_LucysAdventure);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.PhoenixAwakening_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.SecurityReport_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.MemoirsOfClyne_Key);
		}
		if (SaveManager.NowData.statistics.NormalEndingClear)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.DiaryDaughter_Key);
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.DiaryPapa_Key);
			if (SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Leryn).FriendshipLV >= 3)
			{
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.AshenOrder_Key);
			}
		}
		if (SaveManager.NowData.statistics.TrueEndingClear)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.ContinuityOfMemory_Key);
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(ScriptRecordLocalization.RecordKeys.ContinuityOfMemory_Key))
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.ObservingHaru_Key);
		}
		if (SaveManager.NowData.unlockList.UnlockItems.Contains("Shiranui_DLCEquip") && !SaveManager.NowData.unlockList.UnlockItems.Contains(GDEItemKeys.Item_Equip_Shiranui_SwimDLC))
		{
			SaveManager.NowData.unlockList.UnlockItems.Add(GDEItemKeys.Item_Equip_Shiranui_SwimDLC);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9)
		{
			TempSaveData tempSaveData = SaveManager.savemanager.TempSaveCheck();
			if (SaveManager.NowData.GameOptions.CasualMode && tempSaveData != null && tempSaveData.Party.Count != 0)
			{
				SelectFreeOrStoryModeObj.SetActive(value: false);
			}
			else
			{
				SelectFreeOrStoryModeObj.SetActive(value: true);
			}
			PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Replica, codeunlock: false);
		}
		else
		{
			SelectFreeOrStoryModeObj.SetActive(value: false);
			PlayData.TSavedata.NowPlayMode = EPlayMode.StoryMode;
		}
		SelectToFreeObj.SetActive(value: false);
		SelectToStoryObj.SetActive(value: false);
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			SelectToStoryObj.SetActive(value: true);
			SelectToFreeObj.SetActive(value: false);
		}
		else if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			SelectToStoryObj.SetActive(value: false);
			SelectToFreeObj.SetActive(value: true);
		}
		if (SaveManager.NowData.unlockList.UnlockRecord.Count >= 5)
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_SilverStein, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_SilverStein, igdifficulty: true, character: true);
		}
		if (SaveManager.NowData.HuzUnlockGold >= 5000)
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Huz, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Queen, igdifficulty: true, character: true);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Count >= 11 && SaveManager.NowData.storydata.MainStoryProgress >= 9)
		{
			UnlockWindow.SpecialRuleUnlock(GDEItemKeys.SpecialRule_SR_QuickStart);
		}
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue);
		Statistics_Character charData2 = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red);
		if (charData2.FriendshipLV != charData.FriendshipLV)
		{
			charData.FriendshipLV = (charData2.FriendshipLV = Mathf.Max(charData2.FriendshipLV, charData.FriendshipLV));
		}
		if (SaveManager.NowData.storydata.MonkQuestClear && !SaveManager.NowData.unlockList.FoundEquip.Contains(GDEItemKeys.Item_Equip_Shiranui_SwimDLC))
		{
			SaveManager.NowData.unlockList.FoundEquip.Add(GDEItemKeys.Item_Equip_Shiranui_SwimDLC);
		}
		PlayData.IsSkip = false;
		if (SaveManager.NowData.storydata.MainStoryProgress == 8 && !SaveManager.NowData.storydata.IsStory5Init)
		{
			MainStory5Obj.SetActive(value: true);
			MainStory5_3.Activate();
		}
		RecordInfo[] array = Resources.LoadAll<RecordInfo>("Records");
		List<string> list = new List<string>();
		RecordInfo[] array2 = array;
		foreach (RecordInfo recordInfo in array2)
		{
			list.Add(recordInfo.name);
		}
		foreach (string item in SaveManager.NowData.unlockList.UnlockRecord)
		{
			if (!SaveManager.NowData.unlockList.NewCheckKey.Contains(item) && list.Contains(item))
			{
				TempAlarmObj = UnityEngine.Object.Instantiate(RecordNewAlarmUI, UIManager.inst.UISlot.transform);
				TempAlarmObj.name = "NewAlarm";
				break;
			}
		}
		if (SaveManager.NowData.TutorialEnd)
		{
			SaveManager.NowData.Try1Ark = false;
			Try1Arkobject.SetActive(value: false);
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(ScriptRecordLocalization.RecordKeys.PotionDevelopmentDiary_Key))
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Leryn, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Leryn, igdifficulty: true, character: true);
		}
		List<string> obj = new List<string>
		{
			ScriptRecordLocalization.RecordKeys.ReunionAfterCentury_Key,
			ScriptRecordLocalization.RecordKeys.PhoenixAwakening_Key,
			ScriptRecordLocalization.RecordKeys.LonelyGuardian_Key,
			ScriptRecordLocalization.RecordKeys.PhoenixAdventure_Key,
			ScriptRecordLocalization.RecordKeys.SuspiciousMeeting_Key
		};
		bool flag = true;
		foreach (string item2 in obj)
		{
			if (!SaveManager.NowData.unlockList.NewCheckKey.Contains(item2))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.BetrayerAlly_Key);
		}
		if (!SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains(GDEItemKeys.SpecialRule_SR_AllRandom) && SaveManager.NowData.OpenChallenge)
		{
			SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Add(GDEItemKeys.SpecialRule_SR_AllRandom);
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SpecialRule, out dataKeys);
		foreach (string item3 in dataKeys)
		{
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(item3);
			if (!SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Normal.Contains(item3) && !SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Expert.Contains(item3))
			{
				continue;
			}
			foreach (string item4 in gDESpecialRuleData.Reward)
			{
				if (!(item4 == "TimeMoney"))
				{
					if (item4.Contains("S_") && !SaveManager.NowData.unlockList.SkillPreView.Contains(item4))
					{
						SaveManager.NowData.unlockList.SkillPreView.Add(item4);
					}
					if (!SaveManager.NowData.unlockList.UnlockItems.Contains(item4))
					{
						SaveManager.NowData.unlockList.UnlockItems.Add(item4);
					}
				}
			}
		}
		List<string> dataKeys2 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys2);
		int num2 = 0;
		int num3 = 0;
		bool flag2 = false;
		foreach (string item5 in dataKeys2)
		{
			if (Misc.IsOriginPlaybleChar(item5))
			{
				Statistics_Character charData3 = SaveManager.NowData.statistics.GetCharData(item5);
				if (charData3.FriendshipLV >= 1)
				{
					flag2 = true;
				}
				if (charData3.FriendshipLV >= 3)
				{
					num2++;
				}
				if (charData3.FriendshipLV >= 4)
				{
					num3++;
				}
			}
		}
		if (flag2 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[32]);
		}
		if (num2 >= 1 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[33]);
		}
		if (num2 >= 5)
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Momori, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Momori, igdifficulty: true, character: true);
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[34]);
			}
		}
		if (num2 >= 20 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[38]);
		}
		if (num3 >= 19 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[39]);
		}
		if (SaveManager.NowData.statistics.GetCharData("Phoenix").FriendshipLV >= 4)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.StoryOfMyLife_Key);
		}
		if (!SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.AfterWorld_Key) && SaveManager.NowData.statistics.TrueEndingClear)
		{
			List<string> dataKeys3 = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys3);
			List<bool> list2 = new List<bool>();
			foreach (string item6 in dataKeys3)
			{
				if (Misc.IsOriginPlaybleChar(item6) && SaveManager.NowData.statistics.GetCharData(item6).FriendshipLV == 4)
				{
					list2.Add(item: true);
				}
			}
			if (list2.Count >= 19)
			{
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.AfterWorld_Key);
			}
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutReset();
		}
		if (CharacterSkinData.SteamDLCCheck(2780000u))
		{
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_Suitecase_SwimDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_IceBox_SwimDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_PhotoCamera_SwimDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_SandCastle_SwimDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_WaterplayTube_SwimDLC, codeunlock: false);
		}
		if (CharacterSkinData.SteamDLCCheck(3193720u))
		{
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_SixSideDice_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_CherryDice_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_LuckySeven_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_WineGlass_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_BlackJack_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_PokerDeck_CasinoDLC, codeunlock: false);
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_MoneyBag_CasinoDLC, codeunlock: false);
		}
		if (SaveManager.NowData.TalkMarkFlag.Count == 0 || SaveManager.NowData.TalkMarkFlag == null)
		{
			SaveManager.NowData.TalkMarkFlag = new List<bool>();
			for (int num4 = 0; num4 < 4; num4++)
			{
				SaveManager.NowData.TalkMarkFlag.Add(item: true);
			}
		}
		if (TempAlarmObj == null)
		{
			SaveManager.NowData.TalkMarkFlag[0] = false;
		}
		else
		{
			SaveManager.NowData.TalkMarkFlag[0] = true;
		}
		SaveManager.NowData.TalkMarkFlag[3] = ArkUpgradeCheck();
		if (SaveManager.NowData.TalkMarkFlag.Count > 0)
		{
			for (int num5 = 0; num5 < SaveManager.NowData.TalkMarkFlag.Count; num5++)
			{
				TalkMarkList[num5].SetActive(SaveManager.NowData.TalkMarkFlag[num5]);
			}
		}
		TalkMarkList[1].SetActive(!SaveManager.NowData.TalkMarkStoryBookFlag);
		if (SaveManager.NowData.statistics.NormalEndingClear && !SaveManager.NowData.storydata.IsNormalEndingAfterNotice)
		{
			UIManager.InstantiateActiveAddressable("Assets/UI/SmallUI/UI_FreeModeNotice.prefab", AddressableLoadManager.ManageType.Stage);
		}
	}

	public void OriginNarhanOn()
	{
		Origin_NarhanObj.SetActive(value: true);
		Casino_NarhanObj.SetActive(value: false);
	}

	public void CasinoNarhanOn()
	{
		Origin_NarhanObj.SetActive(value: false);
		Casino_NarhanObj.SetActive(value: true);
		Casino_NarhanObj.GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
		{
			CasinoDLCQuestOn();
			OriginNarhanOn();
			PlayData.IsSkip = false;
		});
	}

	public void CasinoDLCQuestOn()
	{
		SaveManager.NowData.storydata.CasinoDLCQuestOn = true;
	}

	public void DestroyAlarm()
	{
		if (TempAlarmObj != null)
		{
			UnityEngine.Object.Destroy(TempAlarmObj);
			ToolTipWindow.ToolTipDestroy();
		}
	}

	public void InterTutorial()
	{
		TutorialSystem.TutorialFlag(1);
	}

	public void LucyRoomStart()
	{
		FieldSystem.instance.FogColor = new Color(0f, 0f, 0f, 0.5f);
		FieldSystem.instance.FieldMapDisable();
		FieldSystem.instance.NowMap = LucyRoom.GetComponent<StageMapChange>();
		LucyRoom.SetActive(value: true);
		LucyRoomStartAni.enabled = true;
		UIManager.inst.LetterBoxOn = false;
		StartUI = UIManager.inst.InvenUPUI.GetComponentInChildren<LoopScript>();
		if (StartUI != null)
		{
			UIManager.inst.InvenUPUI.GetComponentInChildren<LoopScript>().MainArkCode = this;
		}
		else
		{
			UIManager.inst.ForceFadeOut();
			StartCoroutine(_LucyRoomStart());
		}
		FieldSystem.instance.FastCam();
		MasterAudio.PlaySound("WindLoop", 0.1f);
	}

	public IEnumerator _LucyRoomStart()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		LoopMap[] array = UnityEngine.Object.FindObjectsOfType<LoopMap>();
		for (int i = 0; i < array.Length; i++)
		{
			UnityEngine.Object.Destroy(array[i].transform.parent.gameObject);
		}
		StartCoroutine(UIManager.inst.FadeBlack_In(0.2f));
	}

	public void Store()
	{
		UIManager.InstantiateActive(LabStartUI).GetComponent<ArkUpgrade>().Init();
	}

	public void ChallengeReset()
	{
		if (PlayData.SpalcialRule != GDEItemKeys.SpecialRule_Story_AzarSolo)
		{
			PlayData.SpalcialRule = null;
			PlayData.TSavedata.SpRule = null;
		}
	}

	public void ArkBGMPlay()
	{
		MasterAudio.PlaySound("Ark_intro", 1f, null, 1f);
		MasterAudio.PlaySound("Ark_ambience_loop");
		MasterAudio.FadeBusToVolume("BGM", 1f, 4f);
		MasterAudio.FadeBusToVolume("StoryBGM", 1f, 4f);
		MasterAudio.FadeOutAllOfSound("bangjoo_side_loop", 4f);
		MasterAudio.FadeOutAllOfSound("bangjoo_side_ambience", 4f);
	}

	public void ArkBGMStop()
	{
		MasterAudio.FadeBusToVolume("BGM", 0f, 4f, StopAction);
		MasterAudio.FadeBusToVolume("StoryBGM", 0f, 4f);
	}

	public void StopAction()
	{
		MasterAudio.StopAllOfSound("Ark_intro");
		MasterAudio.StopAllOfSound("Ark_loop");
		MasterAudio.StopAllOfSound("Ark_ambience_loop");
	}

	public void GoArk()
	{
		MasterAudio.FadeBusToVolume("BGM", 0f, 4f, delegate
		{
			MasterAudio.StopAllOfSound("Ark_intro");
			MasterAudio.StopAllOfSound("Ark_loop");
		});
		MasterAudio.PlaySound("bangjoo_side_loop");
		MasterAudio.FadeOutAllOfSound("Ark_ambience_loop", 4f);
		if (SaveManager.NowData.storydata.MainStoryProgress != 8 || SaveManager.NowData.storydata.IsStory5Init)
		{
			Debug.Log(string.Format("Start go ark, now date: {0}.", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
			FieldSystem.instance.StartCoroutine(_Goark());
		}
	}

	public void Mirror()
	{
	}

	public void ReturnArk()
	{
		ReturnArkChange.GoMapBlack();
	}

	public void LabTutorial()
	{
	}

	public void VendingTutorial()
	{
	}

	public void PartTutorial()
	{
		if (PlayData.GameStarted)
		{
			TutorialSystem.TutorialFlag(17);
		}
	}

	public IEnumerator _Goark()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		string spalcialRule = PlayData.SpalcialRule;
		PlayData.init();
		PlayData.SpalcialRule = spalcialRule;
		SaveManager.savemanager.TempSaveLoad();
		PlayData.TSavedata.DeletedFile = false;
		if (SaveManager.NowData.TutorialEnd && !SaveManager.NowData.ModeSelectView)
		{
			SaveManager.NowData.ModeSelectView = true;
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ModeSelectUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UI_ModeSelect>().MainArk = this;
		}
		else if (SaveManager.NowData.GameOptions.CasualMode && SaveManager.savemanager.TempSave != null && SaveManager.savemanager.TempSave.Party.Count != 0)
		{
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_HopeModeKeepUI, AddressableLoadManager.ManageType.EachStage).GetComponent<HopeModeUI>().Main = this;
		}
		else if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_Story_AzarSolo)
		{
			PlayData.TSavedata.Party.Clear();
			PlayData.TSavedata.LucyInfo = new Character();
			PlayData.TSavedata.LucyInfo.LucyInit();
			PlayData.TSavedata.DonAliveChars.Clear();
			PlayData.TSavedata.LucySkills.Clear();
			PlayData.TSavedata.SpRule = new Story_AzarSolo();
			PlayData.TSavedata.SpRule.Init();
			PlayData.TSavedata.SpRule.GameSetting();
			PlayData.TSavedata.SpRule.Key = PlayData.SpalcialRule;
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			PlayData.TSavedata.SpRule.Name = "<size=28><b>" + gDESpecialRuleData.Name + "</b></size>";
			PlayData.TSavedata.SpRule.Desc = gDESpecialRuleData.Desc;
			PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
		}
		else
		{
			CharacterSkinData.ChangeToBasicSkin();
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.Battle).GetComponent<CharSelectMainUIV2>().Init(2, this);
		}
	}

	private bool ArkUpgradeCheck()
	{
		if (!SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless3, GDEItemKeys.ArkUpgrade_Neckless2, GDEItemKeys.ArkUpgrade_Neckless1, GDEItemKeys.ArkUpgrade_RecruitSlot, GDEItemKeys.ArkUpgrade_StartPublicSkill, GDEItemKeys.ArkUpgrade_LucyDefultSkillUpgrade))
		{
			return true;
		}
		foreach (string item in SaveManager.NowData.unlockList.EquipKey)
		{
			if (!SaveManager.IsUnlock(item))
			{
				return true;
			}
		}
		foreach (string item2 in SaveManager.NowData.unlockList.PassiveKey)
		{
			if (!SaveManager.IsUnlock(item2))
			{
				return true;
			}
		}
		foreach (string item3 in SaveManager.NowData.unlockList.LucySkillKey)
		{
			if (!SaveManager.IsUnlock(item3))
			{
				return true;
			}
		}
		foreach (string item4 in SaveManager.NowData.unlockList.PublicSkillKey)
		{
			if (!SaveManager.IsUnlock(item4))
			{
				return true;
			}
		}
		return false;
	}

	public void FadePlayerStopFalse()
	{
		if (UIManager.inst.FadePlayerstop.enabled)
		{
			UIManager.inst.FadePlayerstop.enabled = false;
		}
	}
}
