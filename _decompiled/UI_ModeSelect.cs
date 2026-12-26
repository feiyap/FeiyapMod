using System.Collections.Generic;
using System.IO;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.UI;

public class UI_ModeSelect : UI
{
	public Animator HopeAni;

	public Animator NomalAni;

	public Animator MainAni;

	public List<UI_ModeSelect_ButtonAni> Buttons = new List<UI_ModeSelect_ButtonAni>();

	private int index;

	private PadLayout layout;

	public ArkCode MainArk;

	private bool isFileExist;

	private new void Start()
	{
		if (layout == null)
		{
			GamepadManager.ListClear();
			layout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 2,
				TargetType = typeof(Image),
				LayoutType = typeof(UI_ModeSelect),
				UseBox = false,
				CanChangeLayout = false
			};
			foreach (UI_ModeSelect_ButtonAni button in Buttons)
			{
				layout.Targets.Add(button.GetComponent<RectTransform>());
			}
			GamepadManager.Add(layout);
		}
		if (GamepadManager.IsPad)
		{
			Buttons[0].OnPointerEnter();
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
		isFileExist = File.Exists(SaveManager.savemanager.DataPath2_Steam);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		GamepadManager.LayoutStop = false;
	}

	public void HopeSelect()
	{
		SaveManager.NowData.GameOptions.CasualMode = true;
		if (isFileExist)
		{
			EPlayMode nowPlayMode = PlayData.TSavedata.NowPlayMode;
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
			PlayData.init();
			PlayData.TSavedata.NowPlayMode = nowPlayMode;
		}
		if (layout != null)
		{
			GamepadManager.Remove(layout);
			GamepadManager.LayoutStop = true;
		}
		MasterAudio.PlaySound("SE_ClickButton");
		MainAni.Play("ModeSelectExit");
	}

	public void NomalSelect()
	{
		if (layout != null)
		{
			GamepadManager.Remove(layout);
			GamepadManager.LayoutStop = true;
		}
		SaveManager.NowData.GameOptions.CasualMode = false;
		MasterAudio.PlaySound("SE_ClickButton");
		MainAni.Play("ModeSelectExit");
	}

	public void PartySelect()
	{
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(2, MainArk);
	}
}
