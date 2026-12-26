using UnityEngine;

public class DialogueAgain : MonoBehaviour
{
	public Dialogue MainDialogue;

	public Dialogue EndDialogue;

	private bool flag;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Active()
	{
		if (!flag)
		{
			MainDialogue.Activate();
			flag = true;
		}
		else
		{
			EndDialogue.Activate();
		}
	}

	public void ResetFlag()
	{
		flag = false;
	}

	public void FlagOn()
	{
		flag = true;
	}

	public bool GetFlag()
	{
		return flag;
	}
}
