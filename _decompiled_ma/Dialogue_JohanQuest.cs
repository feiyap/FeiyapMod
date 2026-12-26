using Dialogical;
using UnityEngine;

public class Dialogue_JohanQuest : MonoBehaviour
{
	public void FinalCutsceneChange()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			DE_CutScene dE_CutScene = new DE_CutScene();
			dE_CutScene.CutSceneSprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/DialogueScene/image/Standing/Background/BG_JohanStoryRecord.png", AddressableLoadManager.ManageType.StoryRecord);
			dE_CutScene.FadeSpeed = 1f;
			UIManager.inst.StartCoroutine(dE_CutScene.EventOn());
		}
	}
}
