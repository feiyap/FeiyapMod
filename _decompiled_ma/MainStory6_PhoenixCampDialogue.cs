using DarkTonic.MasterAudio;
using UnityEngine;

public class MainStory6_PhoenixCampDialogue : MonoBehaviour
{
	public void PlusPhoenixCampDialogue()
	{
		PlayData.TSavedata.MainStory6PhoenixLevelup = true;
		UIManager.inst.CallSkipNotice(0.5f);
	}

	public void UIOff()
	{
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		UIManager.FieldUIOff();
		PlusPhoenixCampDialogue();
	}

	public void UIOn()
	{
		MasterAudio.PlaySound("CampAmbi");
		UIManager.FieldUIOn();
	}
}
