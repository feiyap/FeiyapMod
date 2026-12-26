using UnityEngine;

public class StoryModeSelect : MonoBehaviour
{
	public GameObject ToStory;

	public GameObject ToFree;

	public GameObject Talkmark;

	public void SetFreeMode()
	{
		PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
		ToStory.SetActive(value: true);
		base.gameObject.SetActive(value: false);
	}

	public void SetStoryMode()
	{
		PlayData.TSavedata.NowPlayMode = EPlayMode.StoryMode;
		ToFree.SetActive(value: true);
		base.gameObject.SetActive(value: false);
		SaveManager.NowData.TalkMarkStoryBookFlag = true;
		Talkmark.SetActive(value: false);
	}
}
