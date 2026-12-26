using System;
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class UI_Enforce : UI
{
	public Transform ButtonAlign;

	public Transform DebugAlign;

	public GameObject EnforceButton;

	public TextMeshProUGUI Title;

	[HideInInspector]
	public CampUI MainCamp;

	public List<Skill_Extended> Extendeds = new List<Skill_Extended>();

	private List<EnforceButton> Buttons = new List<EnforceButton>();

	private int PadIndex = -1;

	public bool Weak;

	[HideInInspector]
	public bool IsSelect;

	[HideInInspector]
	public PadLayout layout;

	public void Init(List<Skill_Extended> ex, Character Char)
	{
		Weak = false;
		for (int i = 0; i < ex.Count; i++)
		{
			EnforceButton component = UnityEngine.Object.Instantiate(EnforceButton, ButtonAlign).GetComponent<EnforceButton>();
			component.MainExtended = ex[i];
			component.MainUI = this;
			component.IsCharOnly = Char;
			Buttons.Add(component);
		}
		LayoutSetting();
	}

	public void Init(bool _Weak, Skill SelectSkill = null, int EnforceNum = 2)
	{
		Weak = _Weak;
		System.Random random = new System.Random(RandomManager.RandomInt(RandomClassKey.GetEnforce(_Weak), 0, int.MaxValue));
		Extendeds = PlayData.GetEnforce(_Weak, SelectSkill).Random(random, EnforceNum);
		for (int i = 0; i < Extendeds.Count; i++)
		{
			EnforceButton component = UnityEngine.Object.Instantiate(EnforceButton, ButtonAlign).GetComponent<EnforceButton>();
			component.MainExtended = Extendeds[i];
			component.MainUI = this;
			if (SelectSkill != null)
			{
				component.IsSkillFirst = SelectSkill;
				Title.text = ScriptLocalization.UI_Enforce.SelectEnforce + "\n" + SelectSkill.MySkill.Name;
			}
			if (_Weak)
			{
				component.Weak = true;
				Title.text = ScriptLocalization.UI_Enforce.SelectWeak;
			}
			Buttons.Add(component);
		}
		LayoutSetting();
	}

	public void Init(List<Skill_Extended> EnforceList)
	{
		for (int i = 0; i < EnforceList.Count; i++)
		{
			EnforceButton component = UnityEngine.Object.Instantiate(EnforceButton, ButtonAlign).GetComponent<EnforceButton>();
			component.MainExtended = EnforceList[i];
			component.MainUI = this;
			Buttons.Add(component);
		}
		LayoutSetting();
	}

	private void LayoutSetting()
	{
		if (layout != null)
		{
			return;
		}
		layout = new PadLayout
		{
			ColumnNum = 100,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(EnforceButton),
			LayoutType = typeof(UI_Enforce),
			UseBox = false,
			CanChangeLayout = false
		};
		foreach (EnforceButton button in Buttons)
		{
			layout.Targets.Add(button.GetComponent<RectTransform>());
		}
		GamepadManager.Add(layout);
	}

	private void Update()
	{
		if (GamepadManager.IsLayoutMode && base.GetThisActive)
		{
			if (!GamepadManager.Find(layout))
			{
				GamepadManager.Add(layout);
			}
			if (GamepadManager.Get() != layout)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
		}
	}

	private void MoveLeft()
	{
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = Buttons.Count - 1;
		}
		foreach (EnforceButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
	}

	private void MoveRight()
	{
		PadIndex++;
		if (PadIndex > Buttons.Count - 1)
		{
			PadIndex = 0;
		}
		foreach (EnforceButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
	}
}
