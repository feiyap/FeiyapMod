using UnityEngine;

public class StoryModeNotice : MonoBehaviour
{
	public void OnEnable()
	{
		if (SaveManager.NowData.storydata.IsStoryModeobjNotice)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void NoticeSet()
	{
		SaveManager.NowData.storydata.IsStoryModeobjNotice = true;
	}
}
