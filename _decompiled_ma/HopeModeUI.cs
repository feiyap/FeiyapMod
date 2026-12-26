using System.Collections.Generic;
using System.IO;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HopeModeUI : UI
{
	public KeepPlaying_CharInfo CharInfoPrefab;

	public Transform CharAlign;

	public TextMeshProUGUI GoldText;

	public Image StageIcon;

	public TextMeshProUGUI StageText;

	public List<Sprite> StageIcons;

	public Image HopeIcon;

	public TextMeshProUGUI HopeText;

	public List<Sprite> HopeIcons;

	public GameObject EndHopeObj;

	public ArkCode Main;

	public List<RectTransform> MainBtns = new List<RectTransform>();

	public List<RectTransform> SubBtns = new List<RectTransform>();

	private PadLayout MainLayout;

	private PadLayout SubLayout;

	private new void Start()
	{
		Init();
	}

	private void Init()
	{
		TempSaveData tempSave = SaveManager.savemanager.TempSave;
		foreach (Character item in tempSave.Party)
		{
			GameObject gameObject = Object.Instantiate(CharInfoPrefab, CharAlign.transform).gameObject;
			string text = item.KeyData;
			if (item.KeyData == "Priest")
			{
				text = "Pressel";
			}
			if (item.KeyData == "Prime")
			{
				text = "IronHeart";
			}
			if (item.KeyData == "ShadowPriest")
			{
				text = "Charon";
			}
			if (item.KeyData == "Mement")
			{
				text = "Johan";
			}
			string text2 = "CharImagePrefebs/Face/Face_";
			text2 = ((!CharacterSkinData.SkinCheck(item.KeyData)) ? (text2 + text) : (text2 + CharacterSkinData.GetEnableSkinData(item.KeyData).skinKey));
			AddressableLoadManager.Instantiate(text2, AddressableLoadManager.ManageType.Stage, gameObject.GetComponent<KeepPlaying_CharInfo>().FacePos);
			if (item.LV >= 6)
			{
				gameObject.GetComponent<KeepPlaying_CharInfo>().LevelText.text = "Lv.MAX";
			}
			else
			{
				gameObject.GetComponent<KeepPlaying_CharInfo>().LevelText.text = "Lv. " + item.LV;
			}
		}
		GoldText.text = tempSave._Gold + " G";
		LayoutSetting();
		switch (tempSave.StageNum)
		{
		case 0:
			StageIcon.sprite = StageIcons[0];
			StageText.text = ScriptLocalization.UI_Field_StageName._1 + " 1";
			break;
		case 1:
			StageIcon.sprite = StageIcons[0];
			StageText.text = ScriptLocalization.UI_Field_StageName._1 + " 2";
			break;
		case 2:
			StageIcon.sprite = StageIcons[1];
			StageText.text = ScriptLocalization.UI_Field_StageName._2 + " 1";
			break;
		case 3:
			StageIcon.sprite = StageIcons[1];
			StageText.text = ScriptLocalization.UI_Field_StageName._2 + " 2";
			break;
		case 4:
			StageIcon.sprite = StageIcons[2];
			StageText.text = ScriptLocalization.UI_Field_StageName._3;
			break;
		case 5:
			StageIcon.sprite = StageIcons[3];
			StageText.text = ScriptLocalization.UI_Collections_MonsterInfo.Stage4;
			break;
		}
		if (tempSave.NowStageMapKey == "Stage_Crimson")
		{
			StageIcon.sprite = StageIcons[4];
			StageText.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson;
		}
		if (tempSave.NowStageMapKey == "MasterMap")
		{
			StageIcon.sprite = StageIcons[5];
			StageText.text = "???";
		}
		if (tempSave.NowStageMapKey == "MasterMap2")
		{
			StageIcon.sprite = StageIcons[6];
			StageText.text = "???";
		}
		int num = Mathf.Max(SaveManager.savemanager.TempSave.HopeModeLevel, 1);
		if (num >= HopeIcons.Count)
		{
			num = HopeIcons.Count;
		}
		HopeIcon.sprite = HopeIcons[num - 1];
		HopeText.text = ScriptLocalization.UI_HopeMode.HopeLevel + " " + num;
	}

	private void LayoutSetting()
	{
		if (MainLayout == null)
		{
			GamepadManager.ListClear();
			MainLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 2,
				LayoutType = typeof(HopeModeUI),
				TargetType = typeof(ButtonHighliteV2),
				CanChangeLayout = false,
				UseBox = false,
				Targets = MainBtns
			};
			SubLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 2,
				LayoutType = typeof(HopeModeUI),
				TargetType = typeof(ButtonHighliteV2),
				CanChangeLayout = false,
				UseBox = false,
				Targets = SubBtns
			};
			GamepadManager.Add(MainLayout);
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(MainLayout, IndexChange: true);
			GamepadManager.inst.MoveAfterAct(0, SizeChange: false);
		}
	}

	public void KeepPlay()
	{
		SelfDestroy();
		GamepadManager.ListClear();
		GamepadManager.IsLayoutMode = false;
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_HopeModeInfoUI, AddressableLoadManager.ManageType.EachStage);
	}

	public void EndHope()
	{
		if (!EndHopeObj.activeInHierarchy)
		{
			EndHopeObj.SetActive(value: true);
			if (MainLayout != null)
			{
				GamepadManager.Remove(MainLayout);
				GamepadManager.SetTargetIndex(0);
				GamepadManager.Add(SubLayout, change: true);
			}
		}
	}

	public void Apply()
	{
		if (File.Exists(SaveManager.savemanager.DataPath2_Steam))
		{
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9)
		{
			PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
		}
		PlayData.init();
		GamepadManager.ListClear();
		GamepadManager.IsLayoutMode = false;
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(2, Main);
		if ((bool)Main)
		{
			Main.SelectFreeOrStoryModeObj.SetActive(value: true);
		}
	}

	public void Cancel()
	{
		if (EndHopeObj.activeInHierarchy)
		{
			EndHopeObj.SetActive(value: false);
			if (MainLayout != null)
			{
				GamepadManager.Remove(SubLayout);
				GamepadManager.SetTargetIndex(0);
				GamepadManager.Add(MainLayout, change: true);
			}
		}
	}
}
