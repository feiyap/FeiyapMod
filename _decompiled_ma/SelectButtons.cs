using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectButtons : UI
{
	public List<SelectButton_Btn> Buttons = new List<SelectButton_Btn>();

	public GameObject ButtonPrefab;

	public bool ClickNoCancel;

	private PadLayout ButtonLayout;

	private int PadIndex;

	public void Update()
	{
		if (!ClickNoCancel && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) && (EventSystem.current.currentSelectedGameObject == null || EventSystem.current.currentSelectedGameObject.tag != "SelectButton"))
		{
			SelfDestroy();
		}
		foreach (SelectButton_Btn button in Buttons)
		{
			if (button.mybtn.interactable)
			{
				button.Text.color = Color.white;
			}
			else
			{
				button.Text.color = Color.gray;
			}
		}
	}

	public void Init(List<ButtonData> buttons)
	{
		ChildClear.Clear(base.transform);
		Buttons.Clear();
		foreach (ButtonData button in buttons)
		{
			SelectButton_Btn component = Object.Instantiate(ButtonPrefab, base.transform).GetComponent<SelectButton_Btn>();
			if (button.call != null)
			{
				component.mybtn.onClick.AddListener(button.call);
			}
			if (!button.NoDelete)
			{
				component.mybtn.onClick.AddListener(delegate
				{
					Delete();
				});
			}
			if (button.ToolTipstring != null)
			{
				component.gameObject.AddComponent<SimpleTooltip>();
				component.GetComponent<SimpleTooltip>().enabled = true;
				component.GetComponent<SimpleTooltip>().TooltipString = button.ToolTipstring;
			}
			component.Text.text = button.Text;
			component.mybtn.interactable = button.interact;
			if (!button.interact)
			{
				component.Text.color = Color.gray;
			}
			Buttons.Add(component);
		}
		Misc.ScreenDetect(GetComponent<RectTransform>());
		if (!GamepadManager.IsPad || ButtonLayout != null)
		{
			return;
		}
		ButtonLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			CanChangeLayout = false,
			UseBox = false,
			TargetType = typeof(SelectButton_Btn),
			LayoutType = typeof(SelectButtons)
		};
		foreach (SelectButton_Btn button2 in Buttons)
		{
			if (button2.mybtn.interactable)
			{
				ButtonLayout.Targets.Add(button2.GetComponent<RectTransform>());
			}
		}
		PadIndex = GamepadManager.GetTargetIndex();
		GamepadManager.Add(ButtonLayout);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(ButtonLayout, IndexChange: true);
	}

	public override void Delete()
	{
		GetComponent<Animator>().Play("SelectButtonOff");
		GamepadManager.SetTargetIndex(PadIndex);
		if (ButtonLayout != null)
		{
			GamepadManager.Remove(ButtonLayout);
		}
	}
}
