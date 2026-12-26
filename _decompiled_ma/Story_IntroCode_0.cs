using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class Story_IntroCode_0 : MonoBehaviour
{
	public PlayerController Player;

	public CutSceneMain DochiCutscene;

	public Material NomalLucy;

	private void Start()
	{
		UIManager.inst.StartCoroutine(StartIntro());
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F))
		{
			FieldSystem.instance.Playercontrol.ToGray();
		}
	}

	public void LucyGray()
	{
	}

	public void LucyColorBack()
	{
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
	}

	public IEnumerator StartIntro()
	{
		StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForFixedUpdate();
		FieldSystem.instance.Playercontrol.ToGray();
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.IntroString1());
		PlayData.TSavedata.Party.Clear();
		FieldSystem.instance.Playercontrol.Light.LightOn = false;
		FieldSystem.instance.NowMap.PlayerLightOn = false;
		PartyInventory.Ins.gameObject.SetActive(value: false);
		FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		FieldSystem.instance.Playercontrol.Light.LightColor = new Color(1f, 1f, 1f, 0.5f);
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "die";
		FieldSystem.instance.Playercontrol.DonUpdate = true;
		Player = FieldSystem.instance.Playercontrol;
		FieldSystem.instance.MainCamera.transform.position = new Vector3(Player.transform.localPosition.x, 17.2f, -5f);
		yield return new WaitForSeconds(1f);
		UIManager.inst.LetterBoxOn = true;
		FieldSystem.instance.MainCamSmooth.smoothtime = 3f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 1f;
		FieldSystem.instance.MapCamUpdateStop = true;
		FieldSystem.instance.CamStop = true;
		yield return new WaitForSecondsRealtime(3f);
		MasterAudio.PlaySound("IntroAmbi");
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(Player.transform.localPosition.x, 17.2f, -5f));
		do
		{
			yield return new WaitForSecondsRealtime(0.5f);
		}
		while (LoopScript.NowOn);
		StartCoroutine(UIManager.inst.FadeBlack_In(0.15f));
		GetComponent<PlayerStop>().Blur = true;
		yield return new WaitForSeconds(4.5f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 3f;
		yield return null;
		GetComponent<PlayerStop>().enabled = false;
		GetComponent<PlayerStop>().Blur = false;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = false;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "get up";
		yield return new WaitForSeconds(0.66f);
		DochiCutscene.enabled = true;
		yield return new WaitForSeconds(3.66f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = true;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		FieldSystem.instance.Playercontrol.Light.Radius = 10f;
		yield return new WaitForSeconds(0.3f);
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		UIManager.inst.LetterBoxOn = false;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.MapCamUpdateStop = false;
		FieldSystem.instance.CamStop = false;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.DonUpdate = false;
		TutorialSystem.TutorialFlag(0);
		yield return new WaitForSeconds(0.5f);
		if (PlayData.TSavedata.IsReplay)
		{
			UIManager.inst.CallSkipNotice();
		}
		yield return null;
	}

	public void NextMap()
	{
		UIManager.inst.StartCoroutine(_NextMap());
	}

	public IEnumerator _NextMap()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage_Intro_1);
		FieldSystem.instance.FastCam();
		yield return StartCoroutine(UIManager.inst.FadeBlack_In());
	}

	public void Tutorial2()
	{
		TutorialSystem.TutorialFlag(1);
	}
}
