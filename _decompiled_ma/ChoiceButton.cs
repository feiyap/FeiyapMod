using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;

public class ChoiceButton : MonoBehaviour
{
	public TextMeshProUGUI text;

	[HideInInspector]
	public Dialogue currentDialogue;

	[HideInInspector]
	public ConversationOption option;

	public Animator MyAni;

	public int MyNum;

	public bool AlreadyEnter;

	public bool EndFlag;

	public Color NomalColor;

	public void Start()
	{
	}

	public void CallOption()
	{
		if (option != null)
		{
			MasterAudio.PlaySound("SE_ClickButton");
			base.transform.parent.GetComponent<Animator>().Play("Choice butten_exit");
			MyAni.SetBool("On", value: true);
			currentDialogue.CallOption(option);
			EndFlag = true;
			UIManager.inst.TextDialogue.TextStart = false;
			UIManager.inst.TextDialogue.ChoiceStart = false;
		}
	}

	public void Disable()
	{
		text.color = Color.gray;
		option = null;
	}

	public void Down()
	{
		if (!EndFlag)
		{
			MyAni.Play("Choice butten mouse click");
		}
	}

	public void Enter()
	{
		if (UIManager.inst.TextDialogue.IsUseing)
		{
			for (int i = 0; i < UIManager.inst.TextDialogue.OptionButtons.Count; i++)
			{
				if (i != MyNum)
				{
					UIManager.inst.TextDialogue.OptionButtons[i].Exit();
				}
			}
		}
		if (!EndFlag)
		{
			MyAni.SetBool("On", value: true);
		}
	}

	public void MouseEnter()
	{
		if (!EndFlag)
		{
			UIManager.inst.TextDialogue.OptionKeySelect(MyNum);
		}
	}

	public void Exit()
	{
		if (!EndFlag)
		{
			MyAni.SetBool("On", value: false);
		}
	}
}
