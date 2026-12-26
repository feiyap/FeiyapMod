using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlot : SaveLoadSlotBase
{
	public string SlotName;

	public string SlotBackupName;

	public TextMeshProUGUI LoopText;

	public GameObject ErrorTextObj;

	public List<GameObject> ErrorOffObjList;

	public bool isError;

	public GameObject NowData;

	public Image IMG_NormalEnding;

	public Image IMG_TrueEnding;

	public Sprite Sprite_NormalEnding;

	public Sprite Sprite_TrueEnding;

	public void Init(NewSaveData data, string name, string backupName, int index)
	{
		Index = index;
		SlotName = name;
		SlotBackupName = backupName;
		SaveText.text = string.Format(ScriptLocalization.UI_SaveLoad.SaveSlot, Index + 1);
		if (data == null)
		{
			On.SetActive(value: false);
			Off.SetActive(value: true);
			return;
		}
		if (!data.IntrolEnd && data.TryNum == 0)
		{
			On.SetActive(value: false);
			Off.SetActive(value: true);
			return;
		}
		On.SetActive(value: true);
		Off.SetActive(value: false);
		LoopText.text = string.Format(ScriptLocalization.UI_SaveLoad.LoopNum, data.LoopNum + data.TryNum);
		if (data.SaveTime != null)
		{
			DateText.text = data.SaveTime.ToString();
		}
		CraditText.text = data.TimeMoney.ToString();
		if (data.statistics.NormalEndingClear)
		{
			IMG_NormalEnding.sprite = Sprite_NormalEnding;
		}
		if (data.statistics.TrueEndingClear)
		{
			IMG_TrueEnding.sprite = Sprite_TrueEnding;
		}
	}

	public void ErrorInit(string name, string backupName, int index)
	{
		Index = index;
		SlotName = name;
		SlotBackupName = backupName;
		SaveText.text = string.Format(ScriptLocalization.UI_SaveLoad.SaveSlot, index + 1);
		ErrorTextObj.SetActive(value: true);
		ErrorOffObjList.ForEach(delegate(GameObject v)
		{
			v.SetActive(value: false);
		});
		isError = true;
	}

	public void OnPointerClick()
	{
		if (!ErrorTextObj.activeInHierarchy)
		{
			Main.SlotLoadWindowOn(this);
			Main.SlotChoiceBox.SetParent(base.transform);
			Main.SlotChoiceBox.anchoredPosition = Vector2.zero;
			Main.SlotChoiceBox.gameObject.SetActive(value: true);
		}
	}

	public void OnPointerEnter()
	{
		MainImage.sprite = Main.SlotOverSprite;
	}

	public void OnPointerExit()
	{
		MainImage.sprite = Main.SlotNormalSprite;
	}
}
