using System.Collections;
using UnityEngine;

public class SecondDeath : MonoBehaviour
{
	public GameObject Main;

	private void Start()
	{
		UIManager.inst.CallSkipNotice(2f);
	}

	public void End()
	{
		FieldSystem.instance.StartCoroutine(Co_End());
	}

	private IEnumerator Co_End()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			SaveManager.NowData.ViewLoop = true;
			SaveManager.NowData.Try1Ark = false;
			PlayData.StoryPart = false;
			PlayData.TSavedata.Party.Clear();
			SaveManager.savemanager.Save();
			PlayData.GameStarted = false;
			yield return new WaitForSeconds(1f);
			ChildClear.Clear(UIManager.inst.InvenUPUI.transform);
			if (Main != null)
			{
				Object.Destroy(Main);
			}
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
			ChildClear.Clear(UIManager.inst.InvenUPUI.transform);
			if (Main != null)
			{
				Object.Destroy(Main);
			}
			FieldSystem.instance.ReturnToReplayUI();
		}
	}
}
