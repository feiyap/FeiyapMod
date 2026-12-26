using Dialogical;
using UnityEngine;

public class Johan_Quest : MonoBehaviour
{
	public GameObject TalkMarkObj;

	public void Awake()
	{
		if (SaveManager.NowData.storydata.JohanQuestProgress >= 1)
		{
			GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_Start_After.asset", AddressableLoadManager.ManageType.StoryRecord);
			TalkMarkObj.SetActive(value: false);
		}
	}

	public void IncreaseProgress()
	{
		SaveManager.NowData.storydata.JohanQuestProgress = 1;
	}

	public void ChangeDialogue()
	{
		GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_Start_After.asset", AddressableLoadManager.ManageType.StoryRecord);
		TalkMarkObj.SetActive(value: false);
	}
}
