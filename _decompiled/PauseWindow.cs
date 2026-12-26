using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.ModEditor;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class PauseWindow : UI
{
	public List<OptionButton> Buttons;

	public GameObject Cautionwindow;

	private GameObject cw;

	public Transform Align;

	public GameObject RemainObj;

	public TextMeshProUGUI TMP_RemainText;

	public List<Image> ChanceImages = new List<Image>();

	public List<OptionButton> EnabledButtons = new List<OptionButton>();

	private int PadIndex = -1;

	private List<KeyCode> SaveKey = new List<KeyCode>();

	public static bool IsOn;

	private bool IsSkip;

	private bool UpdateOnce;

	private PadLayout layout;

	private List<RectTransform> ButtonTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < Align.childCount; i++)
			{
				if (Align.GetChild(i).gameObject.activeSelf && Align.GetChild(i).GetComponent<CanvasGroup>().interactable)
				{
					list.Add(Align.GetChild(i).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public override void Start()
	{
		base.Start();
		Buttons[1].Interactable = false;
		Buttons[2].Interactable = false;
		Buttons[5].Interactable = false;
		IsOn = true;
		SaveKey.Clear();
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(OptionButton),
				LayoutType = typeof(PauseWindow),
				UseBox = false,
				CanChangeLayout = false
			};
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
				GamepadManager.Add(layout, change: true);
			}
		}
		bool num = !SaveManager.NowData.GameOptions.CasualMode && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode;
		bool flag = PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is Story_AzarSolo && PlayData.TSavedata.NowStageMapKey != "Stage_Crimson_2";
		bool flag2 = PlayData.TSavedata.NowStageMapKey == "MasterMap";
		bool flag3 = PlayData.TSavedata.NowStageMapKey == "MasterMap2";
		if (num && (flag || flag2 || flag3))
		{
			RemainObj.SetActive(value: true);
			int num2 = 0;
			if (flag)
			{
				num2 = Mathf.Abs(3 - PlayData.TSavedata.AzarSoloTry);
			}
			else if (flag2)
			{
				num2 = Mathf.Abs(3 - PlayData.TSavedata.LastBossTry);
			}
			else if (flag3)
			{
				num2 = Mathf.Abs(3 - PlayData.TSavedata.MasterBossTry);
			}
			TMP_RemainText.text = string.Format(ScriptLocalization.UI_Pause.Chance, num2);
			for (int i = 0; i < ChanceImages.Count; i++)
			{
				if (i < num2)
				{
					AddressableLoadManager.LoadAsyncAction("Assets/UI/Pause/Image/Chance_on.png", AddressableLoadManager.ManageType.Stage, ChanceImages[i]);
				}
			}
		}
		else
		{
			RemainObj.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (PlayData.GameStarted)
		{
			Buttons[2].Interactable = true;
		}
		if (SaveManager.NowData.TutorialEnd && PlayData.GameStarted && SaveManager.NowData.TryNum >= 2 && !SaveManager.NowData.GameOptions.CasualMode && PlayData.TSavedata.SpRule == null)
		{
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && BattleSystem.instance != null && BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_LBossFirst_Queue)
			{
				Buttons[1].Interactable = false;
				Buttons[2].Interactable = false;
			}
			else if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && BattleSystem.instance != null && BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1)
			{
				Buttons[1].Interactable = false;
				Buttons[2].Interactable = false;
			}
			else
			{
				Buttons[1].Interactable = true;
			}
		}
		if (PlayData.TSavedata.SpRule != null && SaveManager.savemanager._DebugMode)
		{
			Buttons[1].Interactable = true;
		}
		if (UIManager.inst != null && UIManager.GetIsdialogue)
		{
			Buttons[1].Interactable = false;
			Buttons[2].Interactable = false;
		}
		if (UnityEngine.Object.FindObjectOfType<CutScene_NomalEndingFast>() != null)
		{
			Buttons[6].Interactable = false;
		}
		if (PlayData.IsSkip)
		{
			Buttons[2].gameObject.SetActive(value: false);
			Buttons[7].gameObject.SetActive(value: true);
			Buttons[7].Interactable = true;
			Buttons[7].GetComponentInChildren<TextMeshProUGUI>().text = ScriptLocalization.UI_Pause.SkipStory;
		}
		else
		{
			Buttons[7].gameObject.SetActive(value: false);
			Buttons[7].Interactable = false;
		}
		if (SaveManager.NowData.IntrolEnd && SaveManager.NowData.TutorialEnd && !UIManager.GetIsdialogue)
		{
			Buttons[5].Interactable = true;
		}
		else
		{
			Buttons[5].Interactable = false;
		}
		if (!SaveManager.savemanager._DebugMode)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				SaveKey.Add(KeyCode.UpArrow);
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				SaveKey.Add(KeyCode.DownArrow);
			}
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				SaveKey.Add(KeyCode.LeftArrow);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				SaveKey.Add(KeyCode.RightArrow);
			}
			if (SaveKey.Count >= 10 && SaveKey[0] == KeyCode.UpArrow && SaveKey[1] == KeyCode.UpArrow && SaveKey[2] == KeyCode.UpArrow && SaveKey[3] == KeyCode.DownArrow && SaveKey[4] == KeyCode.DownArrow && SaveKey[5] == KeyCode.DownArrow && SaveKey[6] == KeyCode.LeftArrow && SaveKey[7] == KeyCode.UpArrow && SaveKey[8] == KeyCode.RightArrow && SaveKey[9] == KeyCode.DownArrow)
			{
				SaveManager.savemanager._DebugMode = true;
				UnityEngine.Object.Instantiate(Resources.Load("DebugMode"));
			}
		}
		if (layout != null)
		{
			layout.Targets = ButtonTrs;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			if (cw == null && GamepadManager.Get() != layout && !UIManager.MainOptionOut)
			{
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
		}
	}

	public void Continue()
	{
		Delete();
	}

	public void Restart()
	{
		PauseCautionWindow.ApplyDel del = Restartdel;
		cw = Misc.UIInst(Cautionwindow, base.transform);
		cw.GetComponent<PauseCautionWindow>().init(ScriptLocalization.UI_Pause.QuickRestart_Msg, del);
	}

	private void Restartdel()
	{
		SelfDestroy();
		MasterAudio.StopEverything();
		DataCollectMgr.GameEnd(Win: false);
		if (PlayData.TSavedata.StageNum <= 1)
		{
			SaveManager.NowData.FountainOblivion = false;
		}
		if (PlayData.TSavedata.StageNum <= 0)
		{
			SaveManager.NowData.VendingRefill = false;
		}
		UIManager.inst.StartCoroutine(RestartCo());
	}

	public void CharSelect()
	{
		PauseCautionWindow.ApplyDel del = CharSelectdel;
		cw = Misc.UIInst(Cautionwindow, base.transform);
		cw.GetComponent<PauseCautionWindow>().init(ScriptLocalization.UI_Pause.QuickRestart_Msg, del);
	}

	private void CharSelectdel()
	{
		UIManager.DestroyAllUI();
		MasterAudio.StopEverything();
		if (PlayData.StoryPart && PlayData.NowStoryPart != NowSkipStoryPart.NONE)
		{
			UIManager.inst.ForceFadeOut();
			if (DialogueSceneMain.Inst != null)
			{
				SceneManager.UnloadSceneAsync(DialogueSceneMain.LastDialogueSceneName);
			}
			SceneManager.UnloadSceneAsync("Field");
			if (BattleSystem.instance != null)
			{
				SceneManager.UnloadSceneAsync("Battle");
			}
			if (PlayData.NowStoryPart == NowSkipStoryPart.DISK0_0)
			{
				DE_3DMapChangeScene dE_3DMapChangeScene = new DE_3DMapChangeScene();
				dE_3DMapChangeScene.MapString = "AzarRoom";
				UIManager.inst.StartCoroutine(dE_3DMapChangeScene.EventOn());
			}
			else if (PlayData.NowStoryPart == NowSkipStoryPart.DISK0_1)
			{
				PlayData.NowStoryPart = NowSkipStoryPart.NONE;
				UIManager.inst.StartCoroutine(ReturnArk(LoopScene: false));
			}
		}
		else
		{
			DataCollectMgr.GameEnd(Win: false);
			UIManager.inst.StartCoroutine(ReturnArk());
		}
		Delete();
	}

	public void OpenGameOption()
	{
		UIManager.OpenOption();
	}

	public void ReturnToMain()
	{
		if (PlayData.GameStarted)
		{
			PauseCautionWindow.ApplyDel del = ReturnToMainDel;
			cw = Misc.UIInst(Cautionwindow, base.transform);
			cw.GetComponent<PauseCautionWindow>().init(ScriptLocalization.UI_Pause.ReturnMain_Msg, del);
		}
		else
		{
			ReturnToMainDel();
		}
	}

	public static void ReturnToMainDel()
	{
		MasterAudio.StopEverything();
		UIManager.DestroyAllUI();
		UIManager.inst.TimeMoney.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		SaveManager.QuitSave();
		if (PlayData.StoryPart)
		{
			SaveManager.NowData.TutorialEnd = true;
			PlayData.StoryPart = false;
		}
		PlayData.GameEndInit(SaveDelete: false);
		if (DialogueSceneMain.Inst != null)
		{
			SceneManager.UnloadSceneAsync(DialogueSceneMain.LastDialogueSceneName);
		}
		if (SceneManager.GetSceneByName("ModEditorScene").isLoaded)
		{
			ModEditorV2.instance?.UnloadBattle();
		}
		else
		{
			SceneManager.LoadScene("Main");
		}
		SaveManager.savemanager.Load();
	}

	public void QuitGame()
	{
		if (PlayData.GameStarted)
		{
			PauseCautionWindow.ApplyDel del = QuitGameDel;
			cw = Misc.UIInst(Cautionwindow, base.transform);
			cw.GetComponent<PauseCautionWindow>().init(ScriptLocalization.UI_Pause.Quit_Msg, del);
		}
		else
		{
			QuitGameDel();
		}
	}

	public static void QuitGameDel()
	{
		SaveManager.savemanager.Save();
		Application.Quit();
	}

	public override void Delete()
	{
		base.Delete();
		GamepadManager.Remove(layout);
		GamepadManager.IsLayoutMode = false;
		IsOn = false;
		GamepadManager.PauseOn = false;
		MasterAudio.UnmuteBus("BattleBGM");
		MasterAudio.UnmuteBus("BGM");
		MasterAudio.UnmuteBus("FieldBGM");
	}

	public override void SelfDestroy()
	{
		GamepadManager.Remove(layout);
		GamepadManager.IsLayoutMode = false;
		IsOn = false;
		GamepadManager.PauseOn = false;
		MasterAudio.UnmuteBus("BattleBGM");
		MasterAudio.UnmuteBus("BGM");
		MasterAudio.UnmuteBus("FieldBGM");
		base.SelfDestroy();
	}

	public static IEnumerator RestartCo()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeSquare_Out());
		UIManager.DestroyAllUI();
		PlayData.GameEndInit();
		yield return new WaitForSeconds(0.1f);
		StartPartySelect startPartySelect = new StartPartySelect();
		startPartySelect.SelectNum = 2;
		startPartySelect.Apply(QuickRestart: true);
		FieldSystem.instance.StageStart();
		UIManager.DestroyAllUI();
		UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().QuickRestart();
		PlayData.TSavedata.DeletedFile = false;
	}

	public static IEnumerator ReturnArk(bool LoopScene = true, bool Pause = true)
	{
		UIManager.DestroyAllUI();
		if (LoopScene)
		{
			UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().Init();
		}
		if (PlayData.StoryPart)
		{
			SaveManager.NowData.TutorialEnd = true;
			PlayData.StoryPart = false;
		}
		PlayData.GameEndInit();
		if (Pause && PlayData.GameStarted && SaveManager.NowData.GameOptions.CasualMode)
		{
			SaveManager.savemanager.ProgressOneSave();
			PlayData.TSavedata = new TempSaveData();
		}
		if (DialogueSceneMain.Inst != null)
		{
			SceneManager.UnloadSceneAsync(DialogueSceneMain.LastDialogueSceneName);
		}
		yield return null;
	}

	public void ESC()
	{
		if (IsSkip)
		{
			return;
		}
		if ((bool)cw)
		{
			cw.GetComponent<PauseCautionWindow>().Cancel();
			return;
		}
		GamepadManager.Remove(layout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = false;
		}
		IsOn = false;
		SelfDestroy();
	}

	public void OpenCollection()
	{
		UIManager.CollectionsUIOpen();
		Delete();
	}

	public void StorySkip()
	{
		GetComponent<CanvasGroup>().interactable = false;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		PlayData.IsSkip = false;
		if (UIManager.inst.FadeUp.GetComponentInChildren<SkipNotice>() != null)
		{
			UnityEngine.Object.Destroy(UIManager.inst.FadeUp.GetComponentInChildren<SkipNotice>().gameObject);
		}
		FieldSystem.instance.Playercontrol.SpeedPer = 100;
		FieldSystem.instance.CamStop = false;
		MasterAudio.StopEverything();
		SaveManager.AudioInit();
		StopAllCoroutines();
		StartCoroutine(FieldSystem.instance.EffectDelaysCo());
		Resources.UnloadUnusedAssets();
		GC.Collect();
		UIManager.inst.StartCoroutine(Co_StorySkip());
	}

	private IEnumerator Co_StorySkip()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			switch (PlayData.TSavedata._ReplayType)
			{
			case ReplayType.Intro:
				IsSkip = true;
				SaveManager.NowData.IntrolEnd = true;
				FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
				SaveManager.savemanager.Save();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.FirstDie_Azar:
				IsSkip = true;
				PlayData.TSavedata.Party.Clear();
				UIManager.DestroyAllUI();
				SaveManager.NowData.Try1Ark = true;
				PlayData.StoryPart = false;
				FieldSystem.instance.ReturnToReplayUI();
				yield return new WaitForSeconds(1.5f);
				UIManager.inst.LetterBoxOn = false;
				yield return new WaitForSeconds(1f);
				FieldSystem.instance.Playercontrol.RoguelikePartSpine();
				break;
			case ReplayType.FirstDie_Lucy:
				IsSkip = true;
				UnityEngine.Object.Destroy(UnityEngine.Object.FindObjectOfType<TutorialEventsCode2>().gameObject);
				UIManager.DestroyAllUI();
				UIManager.inst.LetterBoxOn = false;
				FieldSystem.instance.Playercontrol.RoguelikePartSpine();
				FieldSystem.instance.MainCamera.GetComponent<VignetteAndChromaticAberration>().enabled = true;
				FieldSystem.instance.CamStop = false;
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.FirstDie_Ark:
				IsSkip = true;
				UIManager.DestroyAllUI();
				SaveManager.NowData.Try1Ark = false;
				PlayData.TSavedata.Party.Clear();
				PlayData.StoryPart = false;
				PlayData.GameStarted = false;
				SaveManager.savemanager.Save();
				yield return new WaitForSeconds(1f);
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.SecondDie:
				IsSkip = true;
				PlayData.StoryPart = false;
				FieldSystem.instance.Playercontrol.RoguelikePartSpine();
				UIManager.inst.LetterBoxOn = false;
				SaveManager.NowData.Try1Ark = false;
				PlayData.TSavedata.Party.Clear();
				ChildClear.Clear(UIManager.inst.FadeUp.transform);
				UIManager.DestroyAllUI();
				SaveManager.savemanager.Save();
				yield return new WaitForSeconds(1f);
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.Dream:
				IsSkip = true;
				SaveManager.NowData.ViewDream1 = true;
				PlayData.DreamWakeScene = true;
				UIManager.inst.ForceFadeIn();
				UnityEngine.Object.FindObjectOfType<Dream1Triggers>().EndScene();
				SaveManager.savemanager.Save();
				break;
			case ReplayType.LucyStory1:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				if (BattleSystem.instance != null)
				{
					yield return new WaitForSeconds(1f);
					SceneManager.UnloadSceneAsync("Battle");
					foreach (GameObject item in FieldSystem.instance.OffOnBattle)
					{
						item.SetActive(value: true);
					}
					FieldSystem.instance.FieldMap.SetActive(value: true);
				}
				PlayData.StoryPart = false;
				UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(0.5f);
				FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
				FieldSystem.instance.ReturnToReplayUI();
				FieldSystem.instance.GetComponent<PlayerStop>().enabled = false;
				break;
			case ReplayType.FirstKingClear:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1.5f);
				break;
			case ReplayType.AzarPhoenixDialogue:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				yield return new WaitForSeconds(0.5f);
				UIManager.DestroyAllUI();
				PlayData.StoryPart = false;
				SaveManager.savemanager.MainDialogue.tree = null;
				break;
			case ReplayType.SecondKingClear:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1.5f);
				break;
			case ReplayType.AzarCrimsonArchive:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				yield return new WaitForSeconds(0.5f);
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1f);
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.EP5_KingDown:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1.5f);
				break;
			case ReplayType.EP5_AzarBattleAfter:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1.5f);
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.EP5_PhoenixAwakeLucy:
				IsSkip = true;
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(1.5f);
				break;
			case ReplayType.EP6_BeforeAzarMeet:
				IsSkip = true;
				UIManager.DestroyAllUI();
				break;
			case ReplayType.EP6_AzarBattleBefore:
				IsSkip = true;
				UIManager.DestroyAllUI();
				break;
			case ReplayType.EP6_AzarBattleAfter:
				IsSkip = true;
				UIManager.DestroyAllUI();
				break;
			case ReplayType.EP6_MasterDialogue:
				FieldSystem.instance.ClearMap();
				IsSkip = true;
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.EP6_LastBattleAfter1:
				FieldSystem.instance.ClearMap();
				IsSkip = true;
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.EP6_LastBattleAfter2:
				FieldSystem.instance.ClearMap();
				IsSkip = true;
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.NormalEnding:
				FieldSystem.instance.ClearMap();
				if (UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>() != null)
				{
					UnityEngine.Object.Destroy(UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>().gameObject);
				}
				IsSkip = true;
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.TrueEnding_1:
				FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
				IsSkip = true;
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.TrueEnding_2:
				IsSkip = true;
				if (UnityEngine.Object.FindObjectOfType<Cutscene_Future>() != null)
				{
					UnityEngine.Object.FindObjectOfType<Cutscene_Future>().GoMainMenu();
					break;
				}
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.SwimDLC:
				IsSkip = true;
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.CasinoDLC:
				IsSkip = true;
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			case ReplayType.JohanQuest:
				IsSkip = true;
				PlayData.TSavedata.IsJohanQuest = false;
				FieldSystem.instance.ClearMap();
				UIManager.DestroyAllUI();
				FieldSystem.instance.ReturnToReplayUI();
				break;
			}
			PlayData.TSavedata._ReplayType = ReplayType.None;
			if (FieldSystem.instance != null)
			{
				IEnumerator enumerator2 = FieldSystem.instance.EffectDelaysCo();
				if (enumerator2 != null)
				{
					FieldSystem.instance.StopCoroutine(enumerator2);
				}
				FieldSystem.instance.EffectDelays.Clear();
				FieldSystem.instance.StartCoroutine(FieldSystem.instance.EffectDelaysCo());
			}
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			SelfDestroy();
			yield break;
		}
		if (!SaveManager.NowData.IntrolEnd)
		{
			IsSkip = true;
			SaveManager.NowData.IntrolEnd = true;
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.LucyRoomInit();
			SaveManager.savemanager.Save();
			SelfDestroy();
			yield break;
		}
		if (UnityEngine.Object.FindObjectOfType<AzarOpningCameraSetting>() != null)
		{
			IsSkip = true;
			PlayData.TSavedata.Party.Clear();
			SaveManager.NowData.TutorialEnd = true;
			SaveManager.NowData.Try1Ark = false;
			PlayData.StoryPart = false;
			FieldSystem.instance.Playercontrol.RoguelikePartSpine();
			UIManager.inst.StartCoroutine(ReturnArk(LoopScene: false));
			SelfDestroy();
			yield break;
		}
		if (UnityEngine.Object.FindObjectOfType<TutorialEventsCode2>() != null)
		{
			IsSkip = true;
			StageSystem.instance.CanNextStage = false;
			SaveManager.NowData.TutorialEnd = true;
			SaveManager.NowData.Try1Ark = false;
			FieldSystem.instance.Player.SetActive(value: true);
			FieldSystem.instance.CamStop = false;
			FieldSystem.instance.MainCamera.GetComponent<VignetteAndChromaticAberration>().enabled = true;
			UIManager.inst.StartCoroutine(ReturnArk(LoopScene: false));
			SelfDestroy();
			yield break;
		}
		if (UnityEngine.Object.FindObjectOfType<FirstDeathEvent>() != null)
		{
			IsSkip = true;
			UIManager.DestroyAllUI();
			DataCollectMgr.GameEnd(Win: false);
			SaveManager.NowData.TutorialEnd = true;
			SaveManager.NowData.Try1Ark = false;
			PlayData.TSavedata.Party.Clear();
			PlayData.StoryPart = false;
			PlayData.GameStarted = false;
			SaveManager.savemanager.Save();
			UIManager.inst.StartCoroutine(ReturnArk(LoopScene: false));
			yield return new WaitForSeconds(1f);
			SelfDestroy();
			yield break;
		}
		if (!SaveManager.NowData.ViewLoop && UnityEngine.Object.FindObjectOfType<SecondDeath>() != null)
		{
			IsSkip = true;
			PlayData.StoryPart = false;
			FieldSystem.instance.Playercontrol.RoguelikePartSpine();
			UIManager.inst.LetterBoxOn = false;
			SaveManager.NowData.ViewLoop = true;
			SaveManager.NowData.Try1Ark = false;
			PlayData.TSavedata.Party.Clear();
			ChildClear.Clear(UIManager.inst.FadeUp.transform);
			UIManager.DestroyAllUI();
			UnityEngine.Object.Destroy(UnityEngine.Object.FindObjectOfType<SecondDeath>().transform.gameObject);
			SaveManager.savemanager.Save();
			yield return new WaitForSeconds(1f);
			UIManager.inst.StartCoroutine(ReturnArk(LoopScene: false));
			SelfDestroy();
			yield break;
		}
		if (!SaveManager.NowData.ViewDream1 && UnityEngine.Object.FindObjectOfType<Dream1Triggers>() != null)
		{
			IsSkip = true;
			SaveManager.NowData.ViewDream1 = true;
			PlayData.DreamWakeScene = true;
			FieldSystem.instance.Playercontrol.SpeedPer = 100;
			UnityEngine.Object.FindObjectOfType<Dream1Triggers>().EndScene();
			SaveManager.savemanager.Save();
			SelfDestroy();
			yield break;
		}
		if (PlayData.TSavedata.IsShiranuiStory)
		{
			IsSkip = true;
			UIManager.DestroyAllUI();
			yield break;
		}
		if (PlayData.TSavedata.IsCasinoStory)
		{
			IsSkip = true;
			PlayData.TSavedata.IsCasinoStory = false;
			UIManager.DestroyAllUI();
			yield break;
		}
		if (PlayData.TSavedata.TheInquisition)
		{
			IsSkip = true;
			UIManager.DestroyAllUI();
			MasterAudio.PlaySound("CA_Field03");
			MasterAudio.PlaySound("CA_Battle03");
			yield break;
		}
		switch (SaveManager.NowData.storydata.MainStoryProgress)
		{
		case 2:
			IsSkip = true;
			SaveManager.NowData.storydata.MainStoryProgress = 3;
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			if (BattleSystem.instance != null)
			{
				SceneManager.UnloadSceneAsync("Battle");
			}
			UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
			SceneManager.LoadScene("Field");
			yield return new WaitForSecondsRealtime(1f);
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.LucyRoomInit();
			FieldSystem.instance.GetComponent<PlayerStop>().enabled = false;
			PlayData.StoryPart = false;
			UIManager.DestroyAllUI();
			break;
		case 3:
			IsSkip = true;
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out(2f));
			UIManager.DestroyAllUI();
			yield return FieldSystem.instance.StartCoroutine(FieldSystem.instance.GoClockTower());
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(2f));
			break;
		case 4:
			IsSkip = true;
			UIManager.DestroyAllUI();
			SaveManager.NowData.storydata.MainStoryProgress = 5;
			FieldSystem.GoLucyStartRoom();
			break;
		case 5:
			IsSkip = true;
			SaveManager.NowData.storydata.MainStoryProgress = 6;
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out(2f));
			UIManager.DestroyAllUI();
			yield return FieldSystem.instance.StartCoroutine(FieldSystem.instance.GoClockTower());
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(2f));
			break;
		case 6:
			IsSkip = true;
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			yield return new WaitForSeconds(0.5f);
			yield return StartCoroutine(UnityEngine.Object.FindObjectOfType<Story4Script>().StoryEndLoop());
			yield return new WaitForSeconds(0.5f);
			break;
		case 7:
			IsSkip = true;
			if (UnityEngine.Object.FindObjectOfType<LucyStory5AzarTalk>() != null)
			{
				UnityEngine.Object.FindObjectOfType<LucyStory5AzarTalk>().End();
				UIManager.DestroyAllUI();
				yield return new WaitForSeconds(0.5f);
				yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
				yield break;
			}
			UIManager.DestroyAllUI();
			break;
		case 8:
			IsSkip = true;
			MasterAudio.StopEverything();
			UIManager.DestroyAllUI();
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			if (UnityEngine.Object.FindObjectOfType<MasterMapFinal_Dialogue>() != null)
			{
				UnityEngine.Object.FindObjectOfType<MasterMapFinal_Dialogue>().GoSDMap();
			}
			if (UnityEngine.Object.FindObjectOfType<CutScene_NomalEndingFast>() != null)
			{
				UnityEngine.Object.FindObjectOfType<CutScene_NomalEndingFast>().CraditEnd();
			}
			else if (UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>() != null)
			{
				UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>().CraditOn();
			}
			else if (UnityEngine.Object.FindObjectOfType<MonoMapBefore>() != null)
			{
				UnityEngine.Object.FindObjectOfType<MonoMapBefore>().MoveNext();
			}
			else if (UnityEngine.Object.FindObjectOfType<Cutscene_Future>() != null)
			{
				UnityEngine.Object.FindObjectOfType<Cutscene_Future>().GoMainMenu();
			}
			break;
		case 9:
			IsSkip = true;
			MasterAudio.StopEverything();
			UIManager.DestroyAllUI();
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
			{
				if (UnityEngine.Object.FindObjectOfType<CutScene_NomalEndingFast>() != null)
				{
					UnityEngine.Object.FindObjectOfType<CutScene_NomalEndingFast>().CraditEnd();
				}
				else if (UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>() != null)
				{
					UnityEngine.Object.FindObjectOfType<BadEndDialogueScript>().CraditOn();
				}
				else if (UnityEngine.Object.FindObjectOfType<MonoMapBefore>() != null)
				{
					UnityEngine.Object.FindObjectOfType<MonoMapBefore>().MoveNext();
				}
				else if (UnityEngine.Object.FindObjectOfType<Cutscene_Future>() != null)
				{
					UnityEngine.Object.FindObjectOfType<Cutscene_Future>().GoMainMenu();
				}
			}
			break;
		}
		if (FieldSystem.instance != null)
		{
			IEnumerator enumerator3 = FieldSystem.instance.EffectDelaysCo();
			if (enumerator3 != null)
			{
				FieldSystem.instance.StopCoroutine(enumerator3);
			}
			FieldSystem.instance.EffectDelays.Clear();
			FieldSystem.instance.StartCoroutine(FieldSystem.instance.EffectDelaysCo());
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = false;
		}
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		if (this != null)
		{
			SelfDestroy();
		}
	}

	private IEnumerator Co_DestroyUI()
	{
		yield return new WaitForSeconds(0.1f);
		UIManager.DestroyAllUI();
	}

	private IEnumerator Co_LucyStory1Skip()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			if (BattleSystem.instance != null)
			{
				yield return new WaitForSeconds(1f);
				SceneManager.UnloadSceneAsync("Battle");
				foreach (GameObject item in FieldSystem.instance.OffOnBattle)
				{
					item.SetActive(value: true);
				}
				FieldSystem.instance.FieldMap.SetActive(value: true);
			}
			UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
			yield return new WaitForSeconds(0.5f);
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.ReturnToReplayUI();
			SelfDestroy();
		}
		else
		{
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			if (BattleSystem.instance != null)
			{
				SceneManager.UnloadSceneAsync("Battle");
			}
			UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
			SceneManager.LoadScene("Field");
			yield return new WaitForSecondsRealtime(1f);
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.LucyRoomInit();
			UIManager.DestroyAllUI();
		}
	}
}
