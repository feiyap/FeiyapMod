using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class LucyStory5AzarTalk : MonoBehaviour
{
	public GameObject LoopMapObject;

	public void End()
	{
		FieldSystem.instance.StartCoroutine(Co_End());
	}

	private IEnumerator Co_End()
	{
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.GetComponent<StageSystem>().enabled = false;
		yield return new WaitForSeconds(0.5f);
		if (PlayData.TSavedata.IsReplay)
		{
			MasterAudio.StopEverything();
			FieldSystem.instance.ReturnToReplayUI();
		}
		else
		{
			SaveManager.NowData.storydata.MainStoryProgress = 8;
			yield return new WaitForSeconds(0.5f);
			UIManager.FieldUIOff();
			yield return UIManager.inst.FadeBlack_In(99f);
			Object.Instantiate(LoopMapObject).GetComponentInChildren<LoopMap>().LoopUI = UIManager.inst.GameOverUI.GetComponent<LoopScript>().TimeAni;
		}
		FieldSystem.instance.Player.SetActive(value: true);
	}
}
