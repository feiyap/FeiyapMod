using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class TutorialEventsCode : MonoBehaviour
{
	public GameObject AzarEventGObject;

	public GameObject DollEventGObject;

	public GameObject TeleportTrigger;

	public Transform StartPos;

	public Transform NecklessPos;

	public Transform NecklessAfterPos;

	public GameObject Memory0;

	public GameObject Memory1;

	public Dialogue[] Memory0Dials;

	public Story_Zero PrologDial;

	public Sprite LucyNeck;

	public CutSceneMain[] cutscenes;

	public bool JoeyDochiFlag;

	public bool BossBattleFlag;

	public Animator TimeShadeAni;

	public Sprite Emoji_Twist;

	public Sprite Emoji_dot;

	public GameObject StoryHelp;

	private void Start()
	{
		FieldSystem.instance.Player.transform.position = StartPos.position;
	}

	public void GetTimeShade()
	{
		TimeShadeAni.SetBool("Off", value: true);
		StageSystem.instance.CanNextStage = true;
	}

	public void BossBattle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Prologue_Boss), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false, Curse: false, GDEItemKeys.Reward_NoReward);
		StartCoroutine(_BossBattle());
	}

	private IEnumerator _BossBattle()
	{
		yield return new WaitForSecondsRealtime(10f);
		BossBattleFlag = true;
	}

	private void Update()
	{
		if (JoeyDochiFlag && SceneManager.GetActiveScene().name == "Field")
		{
			JoeyDochiFlag = false;
			JoeyDochi2Event();
		}
		if (BossBattleFlag && SceneManager.GetActiveScene().name != "Battle")
		{
			BossBattleFlag = false;
			BossBattleAfter();
		}
	}

	public void BossBattleAfter()
	{
		StartCoroutine(_BossBattleAfter());
	}

	public void JoeyDochi2Event()
	{
		StartCoroutine(_JoeyDochi2Event());
	}

	public IEnumerator _BossBattleAfter()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		cutscenes[3].gameObject.SetActive(value: true);
	}

	public IEnumerator _JoeyDochi2Event()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		cutscenes[2].gameObject.SetActive(value: true);
	}

	public void DollExitEvent()
	{
		FieldSystem.DelayInput(DollExit());
	}

	public void AzarAwakeEvent()
	{
		FieldSystem.DelayInput(AzarAwake());
	}

	public void DollPartyEvent()
	{
	}

	public void Healcol()
	{
		FieldSystem.instance.StartCoroutine(_HealCol());
	}

	public void Blur()
	{
		UIManager.inst.UIcamera.GetComponent<BlurOptimized>().enabled = true;
	}

	public void JoeyDochiBattle()
	{
		FieldSystem.PartyAdd(GDEItemKeys.Character_Joey);
		UIManager.inst.FadeBlack_In(2f);
		PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Lucy_0);
		PlayData.TSavedata.Party[1].BasicSkill = new CharInfoSkillData(GDEItemKeys.Skill_S_Joey_0);
		PlayData.TSavedata.Party[1].SkillDatas.Clear();
		PlayData.TSavedata.Party[1].LV = 2;
		PlayData.TSavedata.Party[1].SkillDatas.Add(new CharInfoSkillData(new GDESkillData(GDEItemKeys.Skill_S_Joey_0)));
		PlayData.TSavedata.Party[1].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Joey_1));
		FieldSystem.instance.PartyWindowInit();
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TutorialEnemy2), GDEItemKeys.BattleMaps_TestMap, NomalBattle: false);
		StartCoroutine(JoeyDochiBattleFlag());
	}

	public IEnumerator JoeyDochiBattleFlag()
	{
		yield return new WaitForSeconds(2f);
		JoeyDochiFlag = true;
	}

	public IEnumerator _HealCol()
	{
		UIManager.inst.LetterBoxOn = true;
		FieldSystem.instance.NowMap.Pos = new Vector3(FieldSystem.instance.NowMap.Pos.x, FieldSystem.instance.NowMap.Pos.y - 1f, FieldSystem.instance.NowMap.Pos.z - 3f);
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(5f, 5f, 330);
		UIManager.inst.UIcameraAni.Play("UI_Glich");
		MasterAudio.PlaySound("NecMem");
		yield return new WaitForSecondsRealtime(0.5f);
		UIManager.InstantiateActive(Memory0);
		yield return new WaitForSecondsRealtime(4f);
		yield return new WaitForSecondsRealtime(0.2f);
		FieldSystem.instance.GetComponent<PlayerStop>().enabled = true;
		FieldSystem.instance.Playercontrol.Spinedata.timeScale = 1f;
		FieldSystem.instance.MapCamUpdateStop = false;
		FieldSystem.instance.NowMap.Pos = new Vector3(FieldSystem.instance.NowMap.Pos.x, FieldSystem.instance.NowMap.Pos.y + 1f, FieldSystem.instance.NowMap.Pos.z + 3f);
		yield return new WaitForSecondsRealtime(0.8f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
		Memory0Dials[0].Activate();
		while (UIManager.GetIsdialogue)
		{
			yield return new WaitForSecondsRealtime(0.2f);
		}
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = false;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "necklace find";
		yield return new WaitForSecondsRealtime(1.5f);
		FieldSystem.instance.Playercontrol.Emoji.On(LucyNeck);
		yield return new WaitForSecondsRealtime(2.5f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = true;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		FieldSystem.instance.Playercontrol.Right = false;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Right = true;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Right = false;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Right = true;
		yield return new WaitForSecondsRealtime(2f);
		FieldSystem.instance.Playercontrol.Emoji.Off();
		yield return new WaitForSecondsRealtime(1f);
		Memory0Dials[1].Activate();
		while (UIManager.GetIsdialogue)
		{
			yield return new WaitForSecondsRealtime(0.2f);
		}
		UIManager.inst.LetterBoxOn = false;
		FieldSystem.instance.GetComponent<PlayerStop>().enabled = false;
		yield return null;
	}

	public void NeckClose()
	{
		MasterAudio.PlaySound("GrassDochi_0");
		FieldSystem.instance.CamStop = true;
		FieldSystem.instance.MapCamUpdateStop = true;
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(NecklessPos.localPosition.x, NecklessPos.localPosition.y - 4.6f, -4.1f));
		FieldSystem.instance.MainCamSmooth.Rotate(new Quaternion(-0.48f, 0f, 0f, 0.99f));
	}

	public void NeckAfter()
	{
		FieldSystem.DelayInput(NeckMove());
	}

	public IEnumerator NeckMove()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Tutorial");
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetComponent<Animator>().Play("Tutorial_Off");
		}
		UIManager.inst.LetterBoxOn = true;
		FieldSystem.instance.GetComponent<PlayerStop>().enabled = true;
		FieldSystem.instance.Playercontrol.DonUpdate = true;
		FieldSystem.instance.Playercontrol.Spinedata.loop = false;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "necklace pick";
		GetComponent<PlayerStop>().enabled = true;
		FieldSystem.instance.Playercontrol.Spinedata.timeScale = 0.4f;
		FieldSystem.instance.MainCamSmooth.smoothtime = 2f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 2f;
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(FieldSystem.instance.MainCamSmooth.SavePos.x, 51.67f, -3f));
		MasterAudio.PlaySound("ClockMem");
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.Playercontrol.Light.smoothtime = 0.5f;
		FieldSystem.instance.NowMap.PlayerLightOn = true;
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(0.8f, 0.8f, 60);
		FieldSystem.instance.Playercontrol.Light.LightOn = true;
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(15f, 15f, 30);
		UIManager.inst.UIcameraAni.Play("UI_Glich");
		yield return new WaitForSecondsRealtime(0.4f);
		FieldSystem.instance.MainCamera.GetComponent<Shake>().Stop();
		FieldSystem.instance.Playercontrol.Spinedata.timeScale = 1f;
		FieldSystem.instance.MainCamera.transform.SetParent(FieldSystem.instance.Player.transform);
		FieldSystem.instance.Player.transform.localPosition = new Vector3(NecklessAfterPos.localPosition.x, NecklessAfterPos.localPosition.y, 0f);
		FieldSystem.instance.Playercontrol.Sortsc.Update();
		FieldSystem.instance.MainCamera.transform.SetParent(null);
		FieldSystem.instance.MainCamSmooth.SavePos = FieldSystem.instance.MainCamera.transform.position;
		UIManager.InstantiateActive(Memory1);
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		FieldSystem.instance.Playercontrol.Spinedata.separatorSlots[0].A = 1f;
		FieldSystem.instance.Playercontrol.Spinedata.separatorSlots[1].A = 1f;
		UIManager.inst.FadeColorAni.enabled = false;
		UIManager.inst.FadeColorAni.GetComponent<Image>().color = Color.black;
		yield return new WaitForSecondsRealtime(2f);
		yield return new WaitForFixedUpdate();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		UIManager.inst.FadeColorAni.enabled = true;
		UIManager.inst.FadeColorAni.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 1f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 3f;
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.Playercontrol.Right = false;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Right = true;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Right = false;
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Emoji.On(FieldSystem.instance.Playercontrol.Interactsprite);
		yield return new WaitForSecondsRealtime(1f);
		StageSystem.instance.LightEnable();
		yield return new WaitForSecondsRealtime(0.5f);
		FieldSystem.instance.Playercontrol.Emoji.Off();
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.CamStop = false;
		FieldSystem.instance.MapCamUpdateStop = false;
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: true);
		FieldSystem.instance.MiniMap.init(StageSystem.instance.Map);
		FieldSystem.instance.LucyM.gameObject.SetActive(value: true);
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		FieldSystem.instance.Playercontrol.Spinedata.loop = true;
		FieldSystem.instance.GetComponent<PlayerStop>().enabled = false;
		FieldSystem.instance.Playercontrol.DonUpdate = false;
		PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace));
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.LetterBoxOn = false;
		GetComponent<PlayerStop>().enabled = false;
		StageSystem.instance.PlayerPos = new Vector2(23f, 13f);
		TutoLightSystem();
		FieldSystem.instance.Playercontrol.SpeedPer = 100;
		FieldSystem.instance.Playercontrol.StopRun = false;
		MasterAudio.PlaySound("CA_Field01_2");
		MasterAudio.PlaySound("CA_Battle01");
		MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 1f);
	}

	public IEnumerator DollExit()
	{
		yield return UIManager.inst.FadeBlack_Out();
		DollEventGObject.SetActive(value: false);
		FieldSystem.instance.PartyWindowInit();
		PartyInventory.Ins.gameObject.SetActive(value: true);
		yield return UIManager.inst.FadeBlack_In();
	}

	public IEnumerator AzarAwake()
	{
		FieldSystem.PartyAdd(GDEItemKeys.Character_Azar);
		PlayData.TSavedata.Party[0].LV = 2;
		PlayData.TSavedata.Party[0].SkillDatas.Clear();
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Azar_13));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Azar_13));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Azar_1));
		FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		yield return UIManager.inst.FadeBlack_Out(2f);
		cutscenes[0].enabled = true;
	}

	public void AzarAwakeAfter()
	{
		FieldSystem.instance.FieldAllyAlign.SetActive(value: true);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: true);
		FieldSystem.instance.PartyWindowInit();
		PartyInventory.Ins.gameObject.SetActive(value: true);
		FieldSystem.instance.Playercontrol.SpeedPer = 100;
	}

	public void TutoLightSystem()
	{
	}

	public void TutoMapM()
	{
		TutorialSystem.TutorialFlag(5);
	}

	public void Dochi2After()
	{
	}

	public void TutoTeleport()
	{
	}
}
