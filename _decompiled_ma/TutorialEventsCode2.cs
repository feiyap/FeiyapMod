using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class TutorialEventsCode2 : MonoBehaviour
{
	public GameObject Cam;

	public Dialogue MainDialogue;

	public GameObject Memory1;

	private void Start()
	{
		FieldSystem.instance.Playercontrol.Spinedata.skeletonDataAsset = FieldSystem.instance.LucySpineData;
		FieldSystem.instance.Player.SetActive(value: false);
		FieldSystem.instance.CamStop = true;
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(1.85f, 9.12f, -8.24f));
		FieldSystem.instance.MainCamSmooth.Rotate(Quaternion.identity);
		FieldSystem.instance.MainCamera.GetComponent<VignetteAndChromaticAberration>().enabled = false;
		StartCoroutine(Co_TextOut());
	}

	private IEnumerator Co_TextOut()
	{
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.Co_FirstDeath());
		StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		MainDialogue.Activate();
		PlayData.TSavedata._ReplayType = ReplayType.FirstDie_Lucy;
		UIManager.inst.CallSkipNotice(1f);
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
		MasterAudio.PlaySound("ClockMem");
		UIManager.inst.UIcameraAni.Play("UI_Glich");
		yield return new WaitForSecondsRealtime(0.4f);
		UIManager.InstantiateActive(Memory1);
		yield return new WaitForSecondsRealtime(1f);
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
		FieldSystem.instance.CamStop = false;
		FieldSystem.instance.MapCamUpdateStop = false;
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		MasterAudio.PlaySound("CA_Field01_2");
		MasterAudio.PlaySound("CA_Battle01");
		MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 1f);
	}

	public void End()
	{
		FieldSystem.instance.StartCoroutine(Co_End());
	}

	private IEnumerator Co_End()
	{
		FieldSystem.instance.ClearMap();
		yield return new WaitForSeconds(0.5f);
		PlayData.StoryPart = true;
		FieldSystem.instance.ReturnArkButton();
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Player.SetActive(value: true);
		FieldSystem.instance.CamStop = false;
		FieldSystem.instance.MainCamera.GetComponent<VignetteAndChromaticAberration>().enabled = true;
		SaveManager.NowData.TutorialEnd = true;
		Object.Destroy(base.gameObject);
	}
}
