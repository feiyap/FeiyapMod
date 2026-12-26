using UnityEngine;

public class CasinoNarhanEvent : MonoBehaviour
{
	private void Start()
	{
		if (PlayData.TSavedata.StageNum != 2 || !SaveManager.NowData.storydata.CasinoDLCQuestOn || SaveManager.NowData.storydata.CasinoDLCQuestClear || PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		if (SaveManager.NowData.storydata.MonkQuestOn && !SaveManager.NowData.storydata.MonkQuestClear)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
		{
			PlayData.IsSkip = false;
		});
		base.gameObject.SetActive(value: true);
	}

	public void GetTicket()
	{
		PlayData.TSavedata.CasinoDLCTicketGet = true;
	}
}
