using System.Collections;
using UnityEngine;

public class LucyWakeUp_MasterMap : MonoBehaviour
{
	public Dialogue MainDialogue;

	public GameObject MasterSun;

	public GameObject LoopMapObject;

	public GameObject ToBeContinueObj;

	private void Start()
	{
		MasterSun.SetActive(value: false);
		StartCoroutine(Co_TextOut());
	}

	private IEnumerator Co_TextOut()
	{
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.Co_FirstDeath());
		StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice(1.5f);
		if (!PlayData.TSavedata.IsReplay)
		{
			MainDialogue.DialogueEnd.AddListener(delegate
			{
				StartCoroutine(Co_EndDialogue());
			});
			yield break;
		}
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
			FieldSystem.instance.ReturnToReplayUI();
			Object.Destroy(base.gameObject);
		});
	}

	private IEnumerator Co_EndDialogue()
	{
		SaveManager.NowData.storydata.MainStoryProgress = 9;
		SaveManager.ClearUnlock();
		PlayData.TSavedata.IsResult = false;
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		Object.Instantiate(LoopMapObject).GetComponentInChildren<LoopMap>().LoopUI = UIManager.inst.GameOverUI.GetComponent<LoopScript>().TimeAni;
		yield return new WaitForSeconds(1f);
	}
}
