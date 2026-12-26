using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loopScript : MonoBehaviour
{
	public GameObject chosenEffect;

	public float loopTimeLimit = 2f;

	private void Start()
	{
		PlayEffect();
	}

	public void PlayEffect()
	{
		StartCoroutine("EffectLoop");
	}

	private IEnumerator EffectLoop()
	{
		GameObject effectPlayer = UnityEngine.Object.Instantiate(chosenEffect, base.transform.position, base.transform.rotation);
		yield return new WaitForSeconds(loopTimeLimit);
		UnityEngine.Object.Destroy(effectPlayer);
		PlayEffect();
	}
}
public class LoopScript : UI
{
	public TextMeshProUGUI NumText;

	public TextMeshProUGUI GameoverMessage;

	public TextMeshProUGUI GameoverMainText;

	public DateTime Time;

	public Animator TimeAni;

	public TextMeshProUGUI loopnum;

	public TextMeshProUGUI loopnumplus;

	public TextMeshProUGUI NowUseText;

	private bool End = true;

	public ArkCode MainArkCode;

	public GameObject LoopMapObject;

	public bool Restart;

	public static bool NowOn;

	private bool IsDream1;

	public string MaxText;

	public int TextIndex;

	public GameObject DreamMapObject;

	private bool bStart;

	public Animator ClearAni;

	public TextMeshProUGUI ClearTime;

	public bool ClearTemp;

	public CanvasGroup ClearCanvas;

	public bool FirstEnding;

	public bool GameClearRestart;

	public bool StoryLoop2;

	public GameObject Endlessob;

	public GameObject GameOverDescObj;

	public bool LastBossClear;

	private void Awake()
	{
		PlayData.TSavedata.TimeTick += PlayData.RunPlayTime.ElapsedTicks;
		PlayData.RunPlayTime.Reset();
		PlayData.RunPlayTime.Start();
	}

	private new void Start()
	{
		UIManager.FieldUIOff();
	}

	public static void GameoverInit()
	{
		if (PlayData.TSavedata.StageNum <= 1)
		{
			SaveManager.NowData.FountainOblivion = false;
		}
		if (PlayData.TSavedata.StageNum <= 0)
		{
			SaveManager.NowData.VendingRefill = false;
		}
		SaveManager.TryNumPlus();
		if (SaveManager.NowData.GameOptions.CasualMode && !PlayData.StoryPart)
		{
			PlayData.TSavedata.HopeModeLevel++;
			if (PlayData.TSavedata.HopeModeLevel >= 3)
			{
				PlayData.TSavedata.HopeModeLevel = 3;
			}
			for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
			{
				PlayData.TSavedata.Party[i].ForceGetStat();
				PlayData.TSavedata.Party[i].Incapacitated = false;
				PlayData.TSavedata.Party[i].HealHP(999);
			}
			for (int j = 0; j < PlayData.TSavedata.Inventory.Count; j++)
			{
				if (PlayData.TSavedata.Inventory[j] != null && PlayData.TSavedata.Inventory[j] is Item_Active)
				{
					(PlayData.TSavedata.Inventory[j] as Item_Active).ChargeNow = (PlayData.TSavedata.Inventory[j] as Item_Active).ChargeMax;
				}
			}
			SaveManager.savemanager.ProgressOneSave();
		}
		SaveManager.savemanager.Save();
	}

	public void Init()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		GameoverInit();
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8)
		{
			GameoverMessage.gameObject.SetActive(value: false);
		}
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		NowOn = true;
		MasterAudio.PlaySound("Gameover");
	}

	public IEnumerator Glitch()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(UnityEngine.Random.Range(2, 3));
			UIManager.inst.UIcameraAni.enabled = false;
			UIManager.inst.UIcamera.GetComponent<GlitchCameraShader>().enabled = true;
			MasterAudio.PlaySound("Noise 2");
			ClearCanvas.alpha = 0f;
			yield return new WaitForSecondsRealtime(UnityEngine.Random.Range(0.1f, 0.8f));
			UIManager.inst.UIcameraAni.enabled = true;
			UIManager.inst.UIcamera.GetComponent<GlitchCameraShader>().enabled = false;
			MasterAudio.StopAllOfSound("Noise 2");
			ClearCanvas.alpha = 1f;
		}
	}

	public void QuickRestart()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		SaveManager.TryNumPlus();
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		SaveManager.savemanager.TempSave.QuickRestart = true;
		SaveManager.savemanager.Save();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		TimeAni.Play("LoopNomal");
		Restart = true;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		MasterAudio.PlaySound("Gameover");
	}

	public void FirstEndingRestart()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		FieldSystem.instance.BattleAfterDelegate = null;
		SaveManager.TryNumPlus();
		if (SaveManager.NowData.storydata.MainStoryProgress == 0 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			SaveManager.NowData.storydata.MainStoryProgress = 1;
		}
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		SaveManager.savemanager.Save();
		SaveManager.DeleteOneSave();
		SaveManager.savemanager.TempSave = new TempSaveData();
		PlayData.TSavedata = new TempSaveData();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		TimeAni.Play("LoopNomal");
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
	}

	public void EndingRestart_Nomal()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		SaveManager.TryNumPlus();
		FieldSystem.instance.BattleAfterDelegate = null;
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		SaveManager.savemanager.Save();
		SaveManager.DeleteOneSave();
		PlayData.TSavedata = new TempSaveData();
		SaveManager.savemanager.TempSave = new TempSaveData();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		GameoverMainText.text = "GAME CLEAR";
		GameoverMessage.gameObject.SetActive(value: false);
		TimeAni.Play("ClearLoopNone");
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
	}

	public void EndingRestart_FirstKingDown()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		SaveManager.TryNumPlus();
		FieldSystem.instance.BattleAfterDelegate = null;
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		SaveManager.savemanager.Save();
		SaveManager.DeleteOneSave();
		PlayData.TSavedata = new TempSaveData();
		SaveManager.savemanager.TempSave = new TempSaveData();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		TimeAni.Play("ClearLoopNone");
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		PlayData.FieldNoLucyRoomInit = true;
		StoryLoop2 = true;
	}

	public void EndingRestart_LastBossClear()
	{
		UnityEngine.Object.Destroy(GameOverDescObj);
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		SaveManager.TryNumPlus();
		FieldSystem.instance.BattleAfterDelegate = null;
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		GameoverMainText.text = "GAME CLEAR";
		GameoverMessage.gameObject.SetActive(value: false);
		TimeAni.Play("Gameover");
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
	}

	public void EndingRestart_LastBossDefeat()
	{
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(PlayData.TSavedata.TimeTick);
		SaveManager.TryNumPlus();
		FieldSystem.instance.BattleAfterDelegate = null;
		loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
		loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		NumText.text = "End Time\n" + $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
		GameoverMessage.gameObject.SetActive(value: false);
		TimeAni.Play("Gameover");
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
	}

	public void LoopStory()
	{
	}

	private void FixedUpdate()
	{
		if (!bStart && FieldSystem.instance != null)
		{
			FieldSystem.instance.MainCamera.gameObject.SetActive(value: false);
		}
		if (!End)
		{
			loopnum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum - 1).ToString();
			loopnumplus.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
			UnityEngine.Object.Instantiate(LoopMapObject).GetComponentInChildren<LoopMap>().LoopUI = TimeAni;
			TimeAni.Play("LoopAlpha");
			End = true;
		}
	}

	public void Timerstart()
	{
		if (ClearTemp)
		{
			return;
		}
		if (LastBossClear)
		{
			GameoverEnd_LastBoss();
			return;
		}
		List<string> list = new List<string>();
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_0);
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_1);
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_2);
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_3);
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_4);
		list.Add(ScriptLocalization.UI_Gameover.GameoverText_5);
		MaxText = list.Random();
		if (!SaveManager.NowData.TutorialEnd)
		{
			MaxText = list[0];
		}
		StartCoroutine(_TextOut());
	}

	public IEnumerator _TextOut()
	{
		do
		{
			yield return new WaitForFixedUpdate();
		}
		while (!(SceneManager.GetActiveScene().name != "Battle"));
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		float Next = UnityEngine.Time.time;
		float Delaytime = 0.08f;
		while (MaxText != NowUseText.text && TextIndex != -1)
		{
			if (UnityEngine.Time.time >= Next)
			{
				Next = ((SaveManager.NowSaveSlot.SaveLanguage != 1) ? (Next + Delaytime) : (Next + Delaytime / 1.5f));
				while (!(UnityEngine.Time.time >= Next))
				{
					yield return waitForFixedUpdate;
				}
				if (MaxText.Length < TextIndex + 1 || TextIndex == -1)
				{
					break;
				}
				NowUseText.text = NowUseText.text.Insert(TextIndex, MaxText[TextIndex].ToString());
				TextIndex++;
				if (SaveManager.NowData.storydata.MainStoryProgress < 8)
				{
					MasterAudio.PlaySound("UnknownText");
				}
			}
			else
			{
				yield return waitForFixedUpdate;
			}
		}
		yield return new WaitForSecondsRealtime(1f);
		GameoverEnd();
	}

	public void GameoverEnd()
	{
		End = false;
		StopAllCoroutines();
		PlayData.UIStateChange(Story: true, Azar: true);
		if (SaveManager.NowData.TryNum >= 4 && !SaveManager.NowData.ViewDream1)
		{
			FieldSystem.instance.ClearMap();
			GameObject gameObject = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Map_Dream1).Gameobject_Path, AddressableLoadManager.ManageType.None);
			gameObject.SetActive(value: false);
			DreamMapObject = gameObject;
			IsDream1 = true;
			FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		}
	}

	public void GameoverEnd_LastBoss()
	{
		UIManager.inst.StartCoroutine(Co_GameOverEnd_LastBoss());
	}

	private IEnumerator Co_GameOverEnd_LastBoss()
	{
		StopAllCoroutines();
		PlayData.UIStateChange(Story: true, Azar: true);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(0.15f));
		yield return new WaitForSeconds(2f);
		base.gameObject.SetActive(value: false);
	}

	public void BedStart()
	{
		SaveManager.savemanager.Save();
		NowOn = false;
		bStart = true;
		FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
		if (!Restart && MainArkCode != null)
		{
			MainArkCode.LucyRoomStartAni.SimplePlay();
		}
		if (IsDream1)
		{
			DreamMapObject.SetActive(value: true);
			DreamMapObject.GetComponent<MapChange>().GoMap(Nosound: true);
			FieldSystem.instance.NowMap.MapSound();
		}
		else if (!SaveManager.NowData.TutorialEnd && SaveManager.NowData.TryNum >= 1)
		{
			FieldSystem.instance.GoAzarOpningMap();
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 1)
		{
			FieldSystem.instance.MainCamera.gameObject.SetActive(value: false);
			SaveManager.NowData.storydata.MainStoryProgress = 2;
			UIManager.InstantiateActive(Endlessob);
		}
	}
}
