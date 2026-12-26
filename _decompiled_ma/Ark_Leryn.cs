using Dialogical;
using UnityEngine;

public class Ark_Leryn : MonoBehaviour
{
	public DialogueTree Before;

	public DialogueTree After;

	public Dialogue Maindial;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void LerynTalk()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 7)
		{
			Maindial.tree = After;
		}
		Maindial.Activate();
	}
}
