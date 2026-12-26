using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecordPrefab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public GameObject UnlockObj;

	public GameObject LockObj;

	public Image BG;

	public Image Icon;

	public TextMeshProUGUI Title;

	public TextMeshProUGUI LockTitle;

	public string Desc;

	public string Year;

	public bool UseRecordEffect;

	public List<Record_Character> Characters = new List<Record_Character>();

	public Sprite MainImage;

	public string ObjectName;

	public bool Lock;

	public int Index;

	public RecordWindow Main;

	public GameObject NewAlarm;

	public AssetReference MyDialogue;

	public Record_TimelinePos TimelinePos;

	public int TimelinePercent;

	public bool Community;

	public GameObject OnlyTitleObj;

	public TextMeshProUGUI OnlyTitleDesc;

	public bool OnlyTitle;

	public ScrollEvent SE;

	public void Over()
	{
		if (GamepadManager.IsPad && !OnlyTitle)
		{
			Main.RecordOver(Index);
		}
	}

	public void Click()
	{
		if (GamepadManager.IsPad && !Lock && !OnlyTitle)
		{
			Main.RecordClick(Index);
		}
	}

	public void Exit()
	{
		if (GamepadManager.IsPad && !OnlyTitle)
		{
			Main.RecordExit(Index);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Right && !OnlyTitle)
		{
			Main.RecordClick(Index);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!OnlyTitle)
		{
			Main.RecordOver(Index);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!OnlyTitle)
		{
			Main.RecordExit(Index);
		}
	}

	private void Update()
	{
		OnlyTitleObj.gameObject.SetActive(OnlyTitle);
		BG.gameObject.SetActive(!OnlyTitle);
	}
}
