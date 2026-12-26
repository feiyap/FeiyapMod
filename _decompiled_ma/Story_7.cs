using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Story_7 : MonoBehaviour
{
	public GameObject Memory1;

	public GameObject ClockT;

	public CutSceneMain Story_8;

	public ArkCode MainArk;

	private GameObject _ClockT;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Clock()
	{
		UIManager.inst.TextDialogue.Pause();
		StartCoroutine(_Clock());
	}

	public IEnumerator _Clock()
	{
		UIManager.inst.UIcameraAni.Play("UI_Glich");
		yield return new WaitForSecondsRealtime(0.4f);
		UIManager.InstantiateActive(Memory1);
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.FadeColorAni.enabled = false;
		UIManager.inst.FadeColorAni.GetComponent<Image>().color = Color.black;
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.FadeColorAni.enabled = true;
		yield return new WaitForFixedUpdate();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		UIManager.inst.FadeColorAni.GetComponent<Image>().color = Color.black;
		yield return StartCoroutine(UIManager.inst.FadeBlack_In());
		yield return new WaitForSecondsRealtime(1f);
		Story_8.PlayDialogue();
	}

	public void SceneEnd()
	{
		FieldSystem.instance.StartCoroutine(_SceneEnd());
	}

	public IEnumerator _SceneEnd()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.7f));
		Object.Destroy(_ClockT);
		Story_8.CutSceneEnd();
		PlayData.IsSkip = false;
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.ReturnToReplayUI();
		}
		else
		{
			MainArk.LucyRoomEvent();
		}
	}

	public void ClockScene()
	{
		StartCoroutine(_ClockScene());
	}

	public IEnumerator _ClockScene()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		_ClockT = Object.Instantiate(ClockT);
		yield return new WaitForSecondsRealtime(2f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In());
	}
}
