using System;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class GraphicOption : OptionGen
{
	private bool ChangeTargetIndex = true;

	private PadLayout layout;

	private List<RectTransform> ButtonTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (ToggleOption option in Options)
			{
				if (option.gameObject.activeSelf && option.GetComponent<CanvasGroup>().interactable)
				{
					list.Add(option.GetComponent<RectTransform>());
				}
			}
			if (ApplyButton.GetComponent<CanvasGroup>().interactable)
			{
				list.Add(ApplyButton.GetComponent<RectTransform>());
			}
			if (BackButton.GetComponent<CanvasGroup>().interactable)
			{
				list.Add(BackButton.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private void OnEnable()
	{
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(GraphicOption),
				TargetType = typeof(ToggleOption),
				CanChangeLayout = false,
				UseBox = false,
				OnlyMoveVertical = true
			};
		}
		GamepadManager.SetTargetIndex(0);
	}

	private void OnDisable()
	{
		GamepadManager.Remove(layout);
	}

	public override void Update()
	{
		base.Update();
		if ((!GamepadManager.IsPad && !GamepadManager.IsLayoutMode) || layout == null)
		{
			return;
		}
		if (GamepadManager.GetTargetIndex() < Options.Count)
		{
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
			{
				Options[GamepadManager.GetTargetIndex()].Back();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				Options[GamepadManager.GetTargetIndex()].Next();
			}
		}
		layout.Targets = ButtonTrs;
		if (GamepadManager.Get() != layout)
		{
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY) && ApplyButton.GetComponent<CanvasGroup>().interactable)
		{
			ChangeTargetIndex = false;
			Apply();
		}
	}

	public override void Apply()
	{
		SaveManager.NowSaveSlot.ScreenMode = Options[0].NowState;
		SaveManager.NowSaveSlot.Resolution = Options[1].NowState;
		SaveManager.NowSaveSlot.VSync = Convert.ToBoolean(Options[2].NowState);
		SaveManager.NowSaveSlot.DepthofField = Convert.ToBoolean(Options[3].NowState);
		SaveManager.NowSaveSlot.Antialiasing = Convert.ToBoolean(Options[4].NowState);
		SaveManager.NowSaveSlot.TextureQuality = Options[5].NowState;
		SaveManager.NowSaveSlot.Shadow = Convert.ToBoolean(Options[6].NowState);
		SaveManager.NowSaveSlot.LowSpecMode = Convert.ToBoolean(Options[7].NowState);
		SaveManager.NowSaveSlot.ColorBlindness = Convert.ToBoolean(Options[8].NowState);
		SaveManager.NowSaveSlot.SaveGraphicData();
		SaveManager.savemanager.Save();
		base.Apply();
		if (GamepadManager.IsPad)
		{
			ChangeTargetIndex = true;
			GamepadManager.SetTargetIndex(layout.Targets.Count - 1);
			GamepadManager.inst.MoveAfterAct(GamepadManager.GetTargetIndex(), SizeChange: false);
		}
	}

	public override void Open()
	{
		base.Open();
		List<string> list = new List<string>();
		list.Add(ScriptLocalization.UI_Option.Bool_Off);
		list.Add(ScriptLocalization.UI_Option.Bool_On);
		List<string> list2 = new List<string>();
		list2.Add(ScriptLocalization.UI_Option_Graphic.ScreenMode_0);
		list2.Add(ScriptLocalization.UI_Option_Graphic.ScreenMode_1);
		list2.Add(ScriptLocalization.UI_Option_Graphic.ScreenMode_2);
		List<string> list3 = new List<string>();
		foreach (Resolution resolution in SaveManager.ResolutionList)
		{
			list3.Add(resolution.ToString());
		}
		List<string> list4 = new List<string>();
		list4.Add(ScriptLocalization.UI_Option_Graphic.High);
		list4.Add(ScriptLocalization.UI_Option_Graphic.Medium);
		List<string> list5 = new List<string>();
		list5.Add(ScriptLocalization.UI_Option.Bool_On);
		list5.Add(ScriptLocalization.UI_Option.Bool_Off);
		Options[0].Init(ScriptLocalization.UI_Option_Graphic.Screen, ScriptLocalization.UI_Option_Graphic.ScreenDesc, list2, SaveManager.NowSaveSlot.ScreenMode, this);
		Options[1].Init(ScriptLocalization.UI_Option_Graphic.Resoultion, ScriptLocalization.UI_Option_Graphic.ResoultionDesc, list3, SaveManager.NowSaveSlot.Resolution, this);
		Options[2].Init(ScriptLocalization.UI_Option_Graphic.Vsync, ScriptLocalization.UI_Option_Graphic.VsyncDesc, list, SaveManager.NowSaveSlot.VSync ? 1 : 0, this);
		Options[3].Init(ScriptLocalization.UI_Option_Graphic.DepthofField, ScriptLocalization.UI_Option_Graphic.DepthofFieldDesc, list5, SaveManager.NowSaveSlot.DepthofField ? 1 : 0, this);
		Options[4].Init(ScriptLocalization.UI_Option_Graphic.Antialiasing, ScriptLocalization.UI_Option_Graphic.AntialiasingDesc, list5, SaveManager.NowSaveSlot.Antialiasing ? 1 : 0, this);
		Options[5].Init(ScriptLocalization.UI_Option_Graphic.TextureQuality, ScriptLocalization.UI_Option_Graphic.TextureQualityDesc, list4, SaveManager.NowSaveSlot.TextureQuality, this);
		Options[6].Init(ScriptLocalization.UI_Option_Graphic.Shadow, ScriptLocalization.UI_Option_Graphic.ShadowDesc, list5, SaveManager.NowSaveSlot.Shadow ? 1 : 0, this);
		Options[7].Init(ScriptLocalization.UI_Option_Graphic.LowSpecMode, ScriptLocalization.UI_Option_Graphic.LowSpecModeDesc, list, SaveManager.NowSaveSlot.LowSpecMode ? 1 : 0, this);
		Options[8].Init(ScriptLocalization.UI_Option_Gameplay.ColorBlindness, ScriptLocalization.UI_Option_Gameplay.ColorBlindnessDesc, list, SaveManager.NowSaveSlot.ColorBlindness ? 1 : 0, this);
	}
}
