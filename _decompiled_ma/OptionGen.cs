using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class OptionGen : MonoBehaviour
{
	public List<ToggleOption> Options = new List<ToggleOption>();

	public TextMeshProUGUI Desc;

	public OptionButton ApplyButton;

	public OptionButton BackButton;

	public bool ForceApply;

	public virtual void Update()
	{
		bool interactable = false;
		foreach (ToggleOption option in Options)
		{
			if (option.BeforeState != option.NowState)
			{
				interactable = true;
				break;
			}
		}
		ApplyButton.Interactable = interactable;
		if (ForceApply)
		{
			ApplyButton.Interactable = true;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			BackButton.GetComponent<EventTrigger>().OnPointerClick(null);
		}
	}

	public virtual void Apply()
	{
		foreach (ToggleOption option in Options)
		{
			option.BeforeState = option.NowState;
		}
		ForceApply = false;
		SaveManager.savemanager.OptionApply(Graphicset: true, LangSet: true);
	}

	public virtual void Back()
	{
	}

	public virtual void Open()
	{
		Desc.text = "";
		ApplyButton.Interactable = false;
	}
}
