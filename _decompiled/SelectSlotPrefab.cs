using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class SelectSlotPrefab : SaveLoadSlotBase
{
	public SaveSlot MySlot;

	[SerializeField]
	private List<GameObject> ErrorOffObjList = new List<GameObject>();

	[SerializeField]
	private GameObject ErrorTextObj;

	public void Init(SaveSlot s)
	{
		if (s.isError)
		{
			SaveText.text = s.SaveText.text;
			ErrorOffObjList.ForEach(delegate(GameObject v)
			{
				v.SetActive(value: false);
			});
			ErrorTextObj.SetActive(value: true);
		}
		else if (s.Off.activeSelf)
		{
			On.SetActive(value: false);
			Off.SetActive(value: true);
		}
		else
		{
			On.SetActive(value: true);
			Off.SetActive(value: false);
			SaveText.text = s.SaveText.text;
			DateText.text = s.DateText.text;
			CraditText.text = s.CraditText.text;
		}
		MySlot = s;
		base.gameObject.SetActive(value: true);
	}

	public void OnPointerClick()
	{
		Main.NowSelectSlot = this;
		Main.InfoText.text = string.Format(ScriptLocalization.UI_SaveLoad.ApplyDataToSlot, Index + 1);
		Main.ChangeLayout("BackupBtnLayout");
		Main.InfoWindow.SetActive(value: true);
	}

	public void OnPointerEnter()
	{
		MainImage.sprite = Main.OverSprite;
	}

	public void OnPointerExit()
	{
		MainImage.sprite = Main.NormalSprite;
	}
}
