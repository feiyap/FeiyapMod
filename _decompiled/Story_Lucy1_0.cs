using System.Collections;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class Story_Lucy1_0 : MonoBehaviour
{
	public PlayerController Player;

	public Material GrayLucy;

	public Material NomalLucy;

	public Dialogue StartDialogue;

	public GameObject LucyLoop;

	public GameObject CampObject;

	private void Start()
	{
		PlayData.StoryPart = true;
		SaveManager.NowData.ViewLoop = true;
		MasterAudio.StopEverything();
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeUp.transform);
		StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		StartCoroutine(Delay());
	}

	public IEnumerator Delay()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		StartDialogue.Activate();
	}

	private void Update()
	{
	}

	public void LucyGray()
	{
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Add(NomalLucy, GrayLucy);
	}

	public void LucyColorBack()
	{
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
	}

	public void StartScene()
	{
		FieldSystem.instance.StartCoroutine(StartIntro());
	}

	public IEnumerator StartIntro()
	{
		yield return new WaitForSeconds(2f);
		MasterAudio.PlaySound("AnalogTape");
		UIManager.inst.UIcameraAni.Play("UI_VHS");
		UI Temploop = UIManager.InstantiateActive(LucyLoop).GetComponent<UI>();
		PlayData.TSavedata.Party.Clear();
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Add(NomalLucy, GrayLucy);
		FieldSystem.instance.Playercontrol.StopRun = true;
		FieldSystem.instance.Playercontrol.Light.LightOn = false;
		FieldSystem.instance.Playercontrol.Right = true;
		FieldSystem.instance.NowMap.PlayerLightOn = false;
		PartyInventory.Ins.gameObject.SetActive(value: false);
		FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		FieldSystem.instance.Playercontrol.DonUpdate = true;
		Player = FieldSystem.instance.Playercontrol;
		yield return new WaitForSeconds(1f);
		UIManager.inst.LetterBoxOn = true;
		FieldSystem.instance.MainCamSmooth.smoothtime = 3f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 1f;
		FieldSystem.instance.MapCamUpdateStop = true;
		FieldSystem.instance.CamStop = true;
		UIManager.inst.LetterBoxOn = false;
		yield return new WaitForSecondsRealtime(3f);
		FieldSystem.instance.MapCamUpdateStop = false;
		FieldSystem.instance.CamStop = false;
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(Player.transform.localPosition.x, 17.2f, -5f));
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 3f;
		do
		{
			yield return new WaitForSecondsRealtime(0.5f);
		}
		while (LoopScript.NowOn);
		GetComponent<PlayerStop>().Blur = true;
		GetComponent<PlayerStop>().enabled = false;
		GetComponent<PlayerStop>().Blur = false;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		DOTween.To(() => Temploop.GetComponent<CanvasGroup>().alpha, delegate(float x)
		{
			Temploop.GetComponent<CanvasGroup>().alpha = x;
		}, 0f, 2f);
		yield return new WaitForSecondsRealtime(2f);
		Temploop.Delete();
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.DonUpdate = false;
		yield return new WaitForSeconds(0.5f);
		UIManager.inst.CallSkipNotice();
		yield return null;
	}

	public void NextMap()
	{
		UIManager.inst.StartCoroutine(_NextMap());
	}

	public IEnumerator _NextMap()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.ClearMap();
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage_LucyStory1_2);
		AddressableLoadManager.Instantiate("Assets/Map/IntroPrefab/Story_LucyStory_1_1.prefab", AddressableLoadManager.ManageType.Stage, default(Vector3), default(Quaternion), FieldSystem.instance.FieldMap.transform);
		FieldSystem.instance.FastCam();
		FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In());
	}
}
