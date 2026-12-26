using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MasterMap_Dialogue : MonoBehaviour
{
	public GameObject MainStory6_2Obj;

	public GameObject MainStory6_3Obj;

	public GameObject MainStory6_4Obj;

	public GameObject MainStory6_2_LoseBattleObj;

	public Animator DialogueCamAni;

	public int StoryNum;

	public GameObject LBOssSoundPrefab;

	private void Start()
	{
		FieldSystem.instance.MainCamera.farClipPlane = 3500f;
		FieldSystem.instance.MainCamera.gameObject.SetActive(value: false);
		UIManager.FieldUIOff();
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		FieldSystem.instance.MiniMap.MapMode = false;
		FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		FieldSystem.instance.Playercontrol.gameObject.SetActive(value: false);
		SaveManager.NowData.storydata.MasterMapIn = true;
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
			DialogueCamAni.gameObject.SetActive(value: false);
			FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Skybox;
		}
		else
		{
			StartCoroutine(DelaySave());
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
			{
				StoryNum = 3;
			}
			else
			{
				FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Skybox;
				StoryNum = -1;
			}
		}
		if (StoryNum == 0)
		{
			MainStory6_2On();
		}
		else if (StoryNum == 1)
		{
			BattleAfterDialogue();
		}
		else if (StoryNum == 2)
		{
			MainStory6_3End();
		}
		else if (StoryNum == 3)
		{
			OnlyBattle();
		}
		else
		{
			DialogueCamAni.Play("CameraMove_MasterMap");
		}
		FieldSystem.instance.BlockCamera.backgroundColor = new Color(1f, 1f, 1f, 0f);
		FieldSystem.instance.LightCamera.backgroundColor = new Color(1f, 1f, 1f, 0f);
	}

	public IEnumerator DelaySave()
	{
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		SaveManager.savemanager.ProgressOneSave();
	}

	private void Update()
	{
		FieldSystem.instance.Player.SetActive(value: false);
	}

	public void MainStory6_2On()
	{
		MainStory6_2Obj.SetActive(value: true);
		UIManager.inst.CallSkipNotice(9f);
		MainStory6_2Obj.GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
		{
			if (!PlayData.TSavedata.IsReplay)
			{
				DialogueCamSetting();
				PlayData.IsSkip = false;
				StartBattle();
			}
			else
			{
				FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
				FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Color;
				PlayData.IsSkip = false;
				MasterAudio.StopEverything();
				FieldSystem.instance.ReturnToReplayUI();
			}
		});
		MainStory6_2Obj.GetComponent<Dialogue>().Activate();
	}

	private void OnlyBattle()
	{
		StartCoroutine(Co_OnlyBattle());
	}

	public void OnDestroy()
	{
		Object.Destroy(LBOssSoundPrefab);
	}

	private IEnumerator Co_OnlyBattle()
	{
		yield return new WaitForSeconds(2f);
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.FieldUIOn();
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LBossFirst_Queue), GDEItemKeys.BattleMaps_BattleMap_Master, NomalBattle: false, Curse: false, "Noreward");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(Intro)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(loop)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Intro)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Loop)");
		if (SaveManager.NowData.GameOptions.ChangeLastBossBGM)
		{
			MasterAudio.PlaySound("Challenge_Loop");
		}
		else
		{
			MasterAudio.PlaySound("Azar_Boss_Theme_Phase1_(Intro)");
		}
		FieldSystem.BattleAfterDel battleAfterDelegate = OnlyBattleEnd;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	private void OnlyBattleEnd()
	{
		bool win = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.GetBattleChar.IsDead)
			{
				win = true;
			}
		}
		UIManager.inst.StartCoroutine(Co_OnlyBattleEnd(win));
	}

	private IEnumerator Co_OnlyBattleEnd(bool Win)
	{
		if (Win)
		{
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (item.Incapacitated)
				{
					item.Incapacitated = false;
				}
				item.HealHP(item.get_stat.maxhp / 2);
			}
			SaveManager.NowData.storydata.WinAzarBattle = true;
			FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
			UIManager.inst.PartyInven.gameObject.SetActive(value: true);
			UIManager.FieldUIOn();
			FieldSystem.instance.MiniMap.MapMode = false;
			FieldSystem.instance.LucyM.gameObject.SetActive(value: true);
			FieldSystem.instance.Playercontrol.gameObject.SetActive(value: true);
			FieldSystem.instance.GoMasterSDMap2();
			SaveManager.ClearUnlock();
		}
		else
		{
			UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().EndingRestart_LastBossDefeat();
		}
		yield return null;
	}

	public void DialogueCamSetting()
	{
		FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
		DialogueCamAni.gameObject.SetActive(value: false);
	}

	public void StartBattle()
	{
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.FieldUIOn();
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LBossFirst_Queue), GDEItemKeys.BattleMaps_BattleMap_Master, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(Intro)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(loop)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Intro)");
		MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Loop)");
		if (SaveManager.NowData.GameOptions.ChangeLastBossBGM)
		{
			MasterAudio.PlaySound("Challenge_Loop");
		}
		else
		{
			MasterAudio.PlaySound("Azar_Boss_Theme_Phase1_(Intro)");
		}
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfterDialogue;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	public void StoryMapChange()
	{
		FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Color;
		if (!PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.StartCoroutine(FieldSystem.instance.GoMasterFinal3DMap_1());
		}
	}

	private void BattleAfterDialogue()
	{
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
			MasterAudio.StopAllOfSound("LBoss2_Phase2");
			MainStory6_2Obj.gameObject.SetActive(value: false);
			SaveManager.NowData.storydata.WinAzarBattle = true;
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (item2.Incapacitated)
				{
					item2.Incapacitated = false;
				}
				item2.HealHP(item2.get_stat.maxhp / 2);
			}
			UIManager.FieldUIOff();
			UIManager.inst.CallSkipNotice(4f);
			MainStory6_3Obj.gameObject.SetActive(value: true);
			if (!PlayData.TSavedata.IsReplay)
			{
				MainStory6_3Obj.GetComponent<Dialogue>().DialogueEnd.RemoveAllListeners();
				MainStory6_3Obj.GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
				{
					MainStory6_3End();
				});
			}
			else
			{
				MainStory6_3Obj.GetComponent<Dialogue>().DialogueEnd.RemoveAllListeners();
				MainStory6_3Obj.GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
				{
					UIManager.DestroyAllUI();
					FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
					MainStory6_3Obj.SetActive(value: false);
					PlayData.IsSkip = false;
					MasterAudio.StopEverything();
					MasterAudio.StopBus("MasterAmbi");
					FieldSystem.instance.ReturnToReplayUI();
				});
			}
			MainStory6_3Obj.GetComponent<Dialogue>().Activate();
		}
		else
		{
			MainStory6_2_LoseBattleObj.SetActive(value: true);
			MainStory6_2_LoseBattleObj.GetComponent<Dialogue>().Activate();
		}
	}

	public void LoseBattle()
	{
		UIManager.inst.StartCoroutine(Co_LoseBattle());
	}

	private IEnumerator Co_LoseBattle()
	{
		GameObject credit = AddressableLoadManager.Instantiate(UIManager.inst.AR_CreditUI, AddressableLoadManager.ManageType.Battle, UIManager.inst.FadeUp.transform);
		credit.GetComponent<Credits>().speed = 0.6f;
		credit.SetActive(value: true);
		yield return new WaitUntil(() => credit == null);
		if (PlayData.TSavedata.LastBossTry <= 2 && !SaveManager.NowData.GameOptions.CasualMode)
		{
			int num = PlayData.TSavedata.LastBossTry;
			UIManager.DestroyAllUI();
			FieldSystem.instance.ClearMap();
			yield return new WaitForSeconds(1f);
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSaveLoadFile();
			SaveManager.savemanager.OneSaveLoad();
			PlayData.TSavedata.IsLoaded = true;
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_FightingChanceUI, AddressableLoadManager.ManageType.Stage).GetComponent<FightingChanceUI>().Init(num);
			yield return new WaitForSeconds(4f);
			FieldSystem.LoadOneSaveMap();
			PlayData.TSavedata.IsLoaded = false;
			num++;
			FieldSystem.instance.Player.SetActive(value: true);
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
			PlayData.TSavedata.LastBossTry = num;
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

	private void MainStory6_3End()
	{
		PlayData.IsSkip = false;
		MasterAudio.StopBus("MasterAmbi");
		MainStory6_3Obj.SetActive(value: false);
		MainStory6_4Obj.SetActive(value: true);
	}

	public void FreeModeBattleStart()
	{
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.FieldUIOn();
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LBossFirst_Queue), GDEItemKeys.BattleMaps_BattleMap_Master, NomalBattle: false, Curse: false, "Noreward");
	}
}
