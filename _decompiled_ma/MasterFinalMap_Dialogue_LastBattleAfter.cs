using System;
using System.Collections;
using System.Linq;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MasterFinalMap_Dialogue_LastBattleAfter : MonoBehaviour
{
	public int StoryNum;

	public Dialogue Story1;

	public Dialogue Story2;

	public Dialogue Story3;

	public Dialogue Story4_0;

	public Dialogue Story4;

	public Dialogue PartyDialogue;

	public Animator BattleMapCutScene;

	public GameObject SceneObject;

	public GameObject FakeEndingObject;

	public GameObject CutSceneMain;

	public GameObject CutSceneInst;

	private bool isCloseEyeCutsceneOn;

	private void Start()
	{
		FieldSystem.instance.Playercontrol.gameObject.SetActive(value: false);
		if (StoryNum == 0)
		{
			Story1.Activate();
			UIManager.inst.CallSkipNotice(2f);
		}
		else if (StoryNum == 99)
		{
			SceneObject.SetActive(value: false);
			Story4.gameObject.SetActive(value: true);
			Story4.Activate();
			UIManager.inst.CallSkipNotice(2f);
		}
		else if (StoryNum == 101)
		{
			SceneObject.SetActive(value: false);
			NomalEdStart();
		}
		else if (StoryNum == 102)
		{
			SceneObject.SetActive(value: false);
			TrueEndingStart();
		}
		else
		{
			SceneObject.SetActive(value: false);
			Story2.Activate();
			UIManager.inst.CallSkipNotice(2f);
		}
	}

	private void Update()
	{
	}

	public void MasterBattle1()
	{
		PlayData.IsSkip = false;
		SceneObject.SetActive(value: false);
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.ReturnToReplayUI();
			return;
		}
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1), GDEItemKeys.BattleMaps_BattleMap_LastBattle, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		FieldSystem.instance.OffOnBattle.Remove(FieldSystem.instance.OffOnBattle.First((GameObject v) => v.name == "Player"));
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfterDialogue;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	public void BattleAfterDialogue()
	{
		if (!FieldSystem.instance.OffOnBattle.Any((GameObject v) => v.name == "Player"))
		{
			FieldSystem.instance.OffOnBattle.Add(FieldSystem.instance.Playercontrol.gameObject);
		}
		bool flag = false;
		if (!PlayData.TSavedata.IsReplay)
		{
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (!item.GetBattleChar.IsDead)
				{
					flag = true;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			SaveManager.NowData.storydata.WinMasterBattle = true;
			FieldSystem.instance.Player.SetActive(value: false);
			UIManager.FieldUIOff();
			Story2Active();
			PlayData.TSavedata.NowStageMapKey = "MasterMap_LastBattleAfter1";
		}
		else
		{
			LoseBattle();
		}
	}

	public void LoseBattle()
	{
		UIManager.inst.StartCoroutine(Co_LoseBattle());
	}

	private IEnumerator Co_LoseBattle()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		Action completionCallback = delegate
		{
			MasterAudio.StopBus("BattleBGM");
			MasterAudio.StopBus("StoryBGM");
		};
		Action completionCallback2 = delegate
		{
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("StoryBGM");
		};
		MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("BGM", 0f, 1f, completionCallback2, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("Ambi", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
		if (PlayData.TSavedata.MasterBossTry <= 2 && !SaveManager.NowData.GameOptions.CasualMode)
		{
			int num = PlayData.TSavedata.MasterBossTry;
			UIManager.DestroyAllUI();
			FieldSystem.instance.ClearMap();
			yield return new WaitForSeconds(1f);
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSaveLoadFile();
			SaveManager.savemanager.OneSaveLoad();
			PlayData.TSavedata.IsLoaded = true;
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (item.Incapacitated)
				{
					item.Incapacitated = false;
				}
				item.HealHP(item.get_stat.maxhp);
			}
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_FightingChanceUI, AddressableLoadManager.ManageType.Stage).GetComponent<FightingChanceUI>().Init(num);
			yield return new WaitForSeconds(4f);
			PlayData.TSavedata.NowStageMapKey = "MasterMap2";
			FieldSystem.LoadOneSaveMap();
			PlayData.TSavedata.IsLoaded = false;
			num++;
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
			PlayData.TSavedata.MasterBossTry = num;
			RandomManager.NewBattleRandom(num);
		}
		else
		{
			yield return SceneManager.UnloadSceneAsync("Field");
			LoopScript.GameoverInit();
			PlayData.GameStarted = false;
			if (!SaveManager.NowData.GameOptions.CasualMode)
			{
				SaveManager.savemanager.Save();
				SaveManager.DeleteOneSave();
				PlayData.TSavedata = new TempSaveData();
				SaveManager.savemanager.TempSave = new TempSaveData();
			}
			SceneManager.LoadScene("Main");
			UIManager.FieldUIOff();
			yield return new WaitForSeconds(1f);
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		}
	}

	public void Story2Active()
	{
		SceneObject.SetActive(value: false);
		Story2.Activate();
		UIManager.inst.CallSkipNotice(2f);
	}

	public void Story3Active()
	{
		Story3.Activate();
		UIManager.inst.CallSkipNotice(2f);
	}

	public void PartyDialogueActive()
	{
		UIManager.inst.StartCoroutine(Co_PartyDialogueActive());
	}

	private IEnumerator Co_PartyDialogueActive()
	{
		bool dialogueEnd = true;
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			dialogueEnd = false;
			if (PlayData.TSavedata.Party[i].GetData.Dialogue_LastStory.IsEmpty())
			{
				dialogueEnd = true;
				continue;
			}
			Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(PlayData.TSavedata.Party[i].GetData.Key);
			if (charData.FriendshipLV < 3 || !charData.IsCrimsonDialogue)
			{
				dialogueEnd = true;
				continue;
			}
			PartyDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(PlayData.TSavedata.Party[i].GetData.Dialogue_LastStory, AddressableLoadManager.ManageType.Stage);
			PartyDialogue.DialogueEnd.RemoveAllListeners();
			PartyDialogue.DialogueEnd.AddListener(delegate
			{
				dialogueEnd = true;
			});
			PartyDialogue.Activate();
			yield return new WaitUntil(() => dialogueEnd);
		}
		Story4_0Active();
	}

	public void TrueEndingStart()
	{
		FieldSystem.instance.GoMonoMap1();
		if (!PlayData.TSavedata.IsReplay)
		{
			SaveManager.NowData.storydata.IsEnterTrueEndPoint = true;
		}
	}

	public void Story4_0Active()
	{
		Story4_0.Activate();
		UIManager.inst.CallSkipNotice(2f);
	}

	public void Story4Active()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.ReturnToReplayUI();
			return;
		}
		Story4.gameObject.SetActive(value: true);
		Story4.Activate();
		PlayData.IsSkip = false;
	}

	public void SetName(int num)
	{
		Story4.ParameterStr = PlayData.TSavedata.Party[num].GetData.name;
	}

	public void AnimationStart()
	{
		SceneObject.SetActive(value: true);
	}

	public void FakeEndingStart()
	{
		UnityEngine.Object.Instantiate(FakeEndingObject, UIManager.inst.FadeUp.transform);
	}

	public void NomalEdStart()
	{
		if (!PlayData.TSavedata.IsReplay && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[35]);
		}
		AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_BadEnd.prefab", AddressableLoadManager.ManageType.Stage);
		UnityEngine.Object.DestroyObject(base.gameObject);
	}

	public void CloseEyeCutsceneOn()
	{
		if (!isCloseEyeCutsceneOn)
		{
			CutSceneInst = UnityEngine.Object.Instantiate(CutSceneMain, UIManager.inst.FadeUp.transform);
			CutSceneInst.transform.SetAsFirstSibling();
			CutSceneInst.GetComponent<MovingCutScene>().StartCut(1f);
			isCloseEyeCutsceneOn = true;
			UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeUp.transform);
		}
	}

	public void CloseEyeFadeOut()
	{
		StartCoroutine(CutSceneInst.GetComponent<MovingCutScene>().EndIenum(5f, BlackOut: false));
	}

	public void OnDestroy()
	{
		if (CutSceneInst != null)
		{
			UnityEngine.Object.Destroy(CutSceneInst.gameObject);
		}
	}
}
