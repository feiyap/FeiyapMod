using System;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class SoundOption : OptionGen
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
				LayoutType = typeof(SoundOption),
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
		SaveManager.NowSaveSlot.SoundMainVolume = Options[0].NowState * 10;
		SaveManager.NowSaveSlot.SoundBGMVolume = Options[1].NowState * 10;
		SaveManager.NowSaveSlot.SoundEffectVolume = Options[2].NowState * 10;
		SaveManager.NowSaveSlot.ChangeLastBossBGM = Convert.ToBoolean(Options[3].NowState);
		SaveManager.NowSaveSlot.SaveSoundData();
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
		for (int i = 0; i < 11; i++)
		{
			list2.Add((i * 10).ToString());
		}
		Options[0].Init(ScriptLocalization.UI_Option_Sound.Volume, ScriptLocalization.UI_Option_Sound.VolumeDesc, list2, SaveManager.NowData.GameOptions.SoundMainVolume / 10, this);
		Options[1].Init(ScriptLocalization.UI_Option_Sound.Music, ScriptLocalization.UI_Option_Sound.MusicDesc, list2, SaveManager.NowData.GameOptions.SoundBGMVolume / 10, this);
		Options[2].Init(ScriptLocalization.UI_Option_Sound.SoundEffect, ScriptLocalization.UI_Option_Sound.SoundEffectDesc, list2, SaveManager.NowData.GameOptions.SoundEffectVolume / 10, this);
		Options[3].Init(ScriptLocalization.UI_Option_Sound.ChangeBGM, ScriptLocalization.UI_Option_Sound.ChangeBGMDesc, list, SaveManager.NowData.GameOptions.ChangeLastBossBGM ? 1 : 0, this);
	}
}
