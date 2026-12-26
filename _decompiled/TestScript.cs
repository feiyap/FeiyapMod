using UnityEngine;

public class TestScript : MonoBehaviour
{
	public Dialogue Test;

	public bool isHide = true;

	public void Hide()
	{
		Dialogue.conversationOptionIsHide = isHide;
	}
}
