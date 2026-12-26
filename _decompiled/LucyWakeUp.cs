using System.Collections;
using UnityEngine;

public class LucyWakeUp : MonoBehaviour
{
	public Dialogue MainDialogue;

	private void Start()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		UIManager.FieldUIOff();
		StartCoroutine(Co_TextOut());
	}

	private IEnumerator Co_TextOut()
	{
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.Co_FirstDeath());
		MainDialogue.Activate();
		yield return UIManager.inst.FadeBlack_Out(99f);
		UIManager.inst.CallSkipNotice(1.5f);
		if (!PlayData.TSavedata.IsReplay)
		{
			MainDialogue.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
				SaveManager.NowData.storydata.LucyWakeUp = true;
				FieldSystem.GoLucyStartRoom();
				Object.Destroy(base.gameObject);
			});
		}
		else
		{
			MainDialogue.DialogueEnd.AddListener(delegate
			{
				FieldSystem.instance.ReturnToReplayUI();
				Object.Destroy(base.gameObject);
			});
		}
	}
}
