using System;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class KeepPlayingUI : MonoBehaviour
{
	public GameObject InfoPrefab;

	public GameObject CharAlign;

	public GameObject InfoAlign;

	public TextMeshProUGUI GoldText;

	public Image StageIcon;

	public TextMeshProUGUI StageText;

	public TextMeshProUGUI TimeText;

	public List<Sprite> StageIcons;

	private DateTime Time;

	public MainSceneScript Main;

	public GameObject CancelObj;

	public TextMeshProUGUI ChallengeText;

	public RectTransform KeepBtn;

	public RectTransform FirstBtn;

	private GameObject DeleteObj;

	private int Index = -1;

	private PadLayout layout;

	public void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		GamepadManager.GetList().Clear();
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 2,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(KeepPlayingUI),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = false,
				CanChangeLayout = false
			};
			layout.Targets.Add(KeepBtn);
			layout.Targets.Add(FirstBtn);
		}
		GamepadManager.Add(layout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
	}

	private void Init()
	{
		Camera.main.gameObject.GetComponent<Bloom>().enabled = false;
		TempSaveData tempSave = SaveManager.savemanager.TempSave;
		foreach (Character item in tempSave.Party)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(InfoPrefab, CharAlign.transform);
			GDECharacterData gDECharacterData = new GDECharacterData(item.KeyData);
			string text = "";
			text = ((!CharacterSkinData.SkinCheck(gDECharacterData.Key)) ? gDECharacterData.FaceOriginChar_Path : CharacterSkinData.GetFaceChar(gDECharacterData));
			AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.None, gameObject.GetComponent<KeepPlaying_CharInfo>().FacePos);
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
		if (tempSave.SpRule != null)
		{
			ChallengeText.text = ScriptLocalization.UI_ChallengeUI.Title + " : " + tempSave.SpRule.Name;
		}
		else
		{
			ChallengeText.text = ScriptLocalization.System_Main_KeepPlaying.SubTitle;
		}
		long timeTick = tempSave.TimeTick;
		Time = new DateTime(2100, 1, 2, 0, 0, 0);
		Time += new TimeSpan(timeTick);
		TimeText.text = $"{int.Parse(Time.Hour.ToString()):00}" + ":" + $"{int.Parse(Time.Minute.ToString()):00}" + ":" + $"{int.Parse(Time.Second.ToString()):00}";
	}

	public void StartGame()
	{
		Main.StartFunc();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ESC()
	{
		if ((bool)DeleteObj)
		{
			UnityEngine.Object.Destroy(DeleteObj);
		}
		DeleteObj = UnityEngine.Object.Instantiate(CancelObj, Main.MainCanvas.transform);
		DeleteObj.GetComponent<KeepPlaying_DeleteData>().Main = this;
	}

	private void OnDestroy()
	{
		GamepadManager.ListClear();
	}

	public void Escape()
	{
		Main.CloseKeepPlayingUI();
		GamepadManager.GetList().Clear();
		GamepadManager.Add(Main.layout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(Main.layout, IndexChange: true);
		}
		if ((bool)DeleteObj)
		{
			UnityEngine.Object.Destroy(DeleteObj);
		}
		base.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (!DeleteObj)
		{
			if (GamepadManager.IsPad && GamepadManager.Get() != layout)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.IsLayoutMode = true;
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY) || Input.GetKeyDown(KeyCode.Escape))
			{
				Escape();
			}
		}
	}
}
