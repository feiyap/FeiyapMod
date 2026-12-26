using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Story_IntroCode2 : MonoBehaviour
{
	public Camera Spacle;

	public PlayerStop stop;

	public GameObject IntroMapChange;

	public Sprite LucySprite;

	private void Start()
	{
		Spacle.transform.SetParent(Camera.main.transform);
		Spacle.transform.localPosition = Vector3.zero;
		Spacle.transform.localRotation = Quaternion.identity;
		StartCoroutine(Intro2MapEnter());
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		Object.Destroy(Spacle);
	}

	public void Last()
	{
		StartCoroutine(LastScene());
	}

	public IEnumerator LastScene()
	{
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.IntroString2(LucySprite));
		yield return new WaitForSecondsRealtime(3f);
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
		SaveManager.NowData.IntrolEnd = true;
		PlayData.IsSkip = false;
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.ReturnToReplayUI();
			SaveManager.savemanager.Save();
		}
		else
		{
			FieldSystem.instance.LucyRoomInit();
		}
	}

	public IEnumerator Intro2MapEnter()
	{
		MasterAudio.FadeOutAllOfSound("Memory Lane", 3f);
		yield return new WaitForSecondsRealtime(3f);
		MasterAudio.PlaySound("Intro_Noise");
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
		GameObject Temp = Object.Instantiate(IntroMapChange, FieldSystem.instance.MainUICanvas.transform);
		yield return new WaitForSecondsRealtime(9f);
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(10f));
		stop.enabled = false;
		MasterAudio.StopAllOfSound("Intro_Noise");
		MasterAudio.PlaySound("Intro_Ambi");
		UIManager.inst.UIcameraAni.Play("UIDefult");
		Object.Destroy(Temp);
	}
}
