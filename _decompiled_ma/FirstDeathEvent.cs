using System.Collections;
using UnityEngine;

public class FirstDeathEvent : MonoBehaviour
{
	private void Start()
	{
		PlayData.TSavedata._ReplayType = ReplayType.FirstDie_Ark;
	}

	public void End()
	{
		UIManager.inst.FadeBlack_Out(99f);
		PlayData.TSavedata._ReplayType = ReplayType.None;
		FieldSystem.instance.CamStop = false;
		FieldSystem.instance.StartCoroutine(Co_End());
	}

	public void CallNotice()
	{
		UIManager.inst.CallSkipNotice(1f);
	}

	private IEnumerator Co_End()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			SaveManager.NowData.TutorialEnd = true;
			SaveManager.NowData.Try1Ark = false;
			PlayData.StoryPart = false;
			PlayData.TSavedata.Party.Clear();
			SaveManager.savemanager.Save();
			PlayData.GameStarted = false;
			yield return new WaitForSeconds(1f);
			FieldSystem.GoLucyStartRoom();
		}
		else
		{
			SaveManager.NowData.Try1Ark = false;
			PlayData.StoryPart = false;
			PlayData.TSavedata.Party.Clear();
			SaveManager.savemanager.Save();
			PlayData.GameStarted = false;
			yield return new WaitForSeconds(1f);
			FieldSystem.instance.ReturnToReplayUI();
		}
	}
}
