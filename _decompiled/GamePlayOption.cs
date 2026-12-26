using System;
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class GamePlayOption : OptionGen
{
	public GameObject Cautionwindow;

	private PadLayout layout;

	private bool ChangeTargetIndex = true;

	public bool isApply;

	public MainOptionMenu Main;

	public List<TMP_FontAsset> FontList;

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

	public void Awake()
	{
	}

	private void OnEnable()
	{
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(GamePlayOption),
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
		if (Options[0].BeforeState != Options[0].NowState)
		{
			SaveManager.NowSaveSlot.SaveLanguage = Options[0].NowState;
			SaveManager.LangSetOnly();
			Open();
			ForceApply = true;
			isApply = true;
		}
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
		SaveManager.NowSaveSlot.SaveLanguage = Options[0].NowState;
		SaveManager.NowData.GameOptions.Description_Details = Convert.ToBoolean(Options[1].NowState);
		SaveManager.NowData.GameOptions.BattleAllyMute = Convert.ToBoolean(Options[2].NowState);
		SaveManager.NowData.GameOptions.DeleteGlasses = Convert.ToBoolean(Options[3].NowState);
		SaveManager.NowData.GameOptions.DefultSkillDelete = Convert.ToBoolean(Options[4].NowState);
		SaveManager.NowData.GameOptions.ViewSkillNum = Convert.ToBoolean(Options[5].NowState);
		SaveManager.NowData.GameOptions.FastMode = Convert.ToBoolean(Options[6].NowState);
		SaveManager.NowData.GameOptions.FastBattle = Convert.ToBoolean(Options[7].NowState);
		SaveManager.NowData.GameOptions.DLCBossIllustChange = Convert.ToBoolean(Options[8].NowState);
		SaveManager.NowSaveSlot.GamepadOn = Convert.ToBoolean(Options[9].NowState);
		SaveManager.NowData.GameOptions.AutoBloodMistUIOn = Convert.ToBoolean(Options[10].NowState);
		if (UIManager.inst == null)
		{
			FontLoad();
		}
		SaveManager.NowSaveSlot.SaveGamePlayData();
		SaveManager.savemanager.Save();
		base.Apply();
		if (GamepadManager.IsPad && ChangeTargetIndex)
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
		list2.Add(ScriptLocalization.UI_Option.Bool_On);
		list2.Add(ScriptLocalization.UI_Option.Bool_Off);
		List<string> list3 = new List<string>();
		list3.Add(ScriptLocalization.UI.SelectParty_Difficulty_Nomal);
		list3.Add(ScriptLocalization.UI_Option_Gameplay.Fast);
		List<string> list4 = new List<string>();
		list4.Add("한국어");
		list4.Add("English");
		list4.Add("Japanese");
		list4.Add("Chinese");
		list4.Add("Chinese Traditional");
		Options[0].Init("Language", ScriptLocalization.UI_Option_Gameplay.LangDesc, list4, SaveManager.NowSaveSlot.SaveLanguage, this);
		Options[1].Init(ScriptLocalization.UI_Option_Gameplay.SkillDetail, ScriptLocalization.UI_Option_Gameplay.SkillDetailDesc, list, SaveManager.NowData.GameOptions.Description_Details ? 1 : 0, this);
		Options[2].Init(ScriptLocalization.UI_Option_Gameplay.BattleAllyTalk, ScriptLocalization.UI_Option_Gameplay.BattleAllyTalkDesc, list, SaveManager.NowData.GameOptions.BattleAllyMute ? 1 : 0, this);
		Options[3].Init(ScriptLocalization.UI_Option_Gameplay.DeleteGlasses, ScriptLocalization.UI_Option_Gameplay.DeleteGlassesDesc, list, SaveManager.NowData.GameOptions.DeleteGlasses ? 1 : 0, this);
		Options[4].Init(ScriptLocalization.UI_Option_Gameplay.SkillAutoRemove, ScriptLocalization.UI_Option_Gameplay.SkillAutoRemoveDesc, list2, SaveManager.NowData.GameOptions.DefultSkillDelete ? 1 : 0, this);
		Options[5].Init(ScriptLocalization.UI_Option_Gameplay.ViewSkillNum, ScriptLocalization.UI_Option_Gameplay.ViewSkillNumDesc, list, SaveManager.NowData.GameOptions.ViewSkillNum ? 1 : 0, this);
		Options[6].Init(ScriptLocalization.UI_Option_Gameplay.FastMode, ScriptLocalization.UI_Option_Gameplay.FastModeDesc, list, SaveManager.NowData.GameOptions.FastMode ? 1 : 0, this);
		Options[7].Init(ScriptLocalization.UI_Option_Gameplay.BattleSpeed, ScriptLocalization.UI_Option_Gameplay.BattleSpeedDesc, list3, SaveManager.NowData.GameOptions.FastBattle ? 1 : 0, this);
		Options[8].Init(ScriptLocalization.UI_Option_Gameplay.DLCBossIllust, ScriptLocalization.UI_Option_Gameplay.DLCBossIllustDesc, list, SaveManager.NowData.GameOptions.DLCBossIllustChange ? 1 : 0, this);
		Options[9].Init(ScriptLocalization.UI_Option_Gameplay.GamepadOn, ScriptLocalization.UI_Option_Gameplay.GamepadOnDesc, list, SaveManager.NowSaveSlot.GamepadOn ? 1 : 0, this);
		Options[10].Init(ScriptLocalization.UI_Option_Gameplay.AutoBloodMist, ScriptLocalization.UI_Option_Gameplay.AutoBloodMistDesc, list, SaveManager.NowData.GameOptions.AutoBloodMistUIOn ? 1 : 0, this);
	}

	public void GameSaveDelete()
	{
		PauseCautionWindow.ApplyDel del = savedeletedel;
		Misc.UIInst(Cautionwindow, base.transform).GetComponent<PauseCautionWindow>().init(ScriptLocalization.UI_Option_Gameplay.SaveDeleteCheck, del);
	}

	public void savedeletedel()
	{
		SaveManager.savemanager.SaveDelete();
		Application.Quit();
	}

	public void RestartCheck()
	{
		if (isApply)
		{
			Main.OpenRestartWindow();
		}
	}

	private void FontLoad()
	{
		TMP_Settings.fallbackFontAssets.Clear();
		if (SaveManager.NowSaveSlot.SaveLanguage == 4)
		{
			TMP_Settings.fallbackFontAssets.Add(FontList[0]);
		}
		TMP_Settings.fallbackFontAssets.Add(FontList[SaveManager.NowSaveSlot.SaveLanguage]);
		foreach (TMP_FontAsset font in FontList)
		{
			if (!TMP_Settings.fallbackFontAssets.Contains(font))
			{
				TMP_Settings.fallbackFontAssets.Add(font);
			}
		}
	}
}
