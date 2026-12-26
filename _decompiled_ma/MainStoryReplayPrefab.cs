using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainStoryReplayPrefab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public GameObject UnlockObj;

	public GameObject LockObj;

	public Image BG;

	public Image Icon;

	public TextMeshProUGUI Title;

	public string Desc;

	public string Year;

	public Sprite MainImage;

	public string ObjectName;

	public bool Lock;

	public TextMeshProUGUI LockDesc;

	public int Index;

	public MainStoryReplay Main;

	public GameObject NewAlarm;

	public Action MyEvent;

	public ScrollEvent SE;

	public GameObject OnlyTitleObj;

	public TextMeshProUGUI OnlyTitleDesc;

	public bool OnlyTitle;

	public bool Community;

	public EStoryPartType StoryPartType;

	public void Over()
	{
		if (GamepadManager.IsPad && !OnlyTitle)
		{
			Main.PrefabOver(Index);
		}
	}

	public void Click()
	{
		if (GamepadManager.IsPad && !Lock && !OnlyTitle)
		{
			Main.PrefabClick(Index);
		}
	}

	public void Exit()
	{
		if (GamepadManager.IsPad && !OnlyTitle)
		{
			Main.PrefabExit(Index);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Right && !OnlyTitle)
		{
			Main.PrefabClick(Index);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!OnlyTitle)
		{
			Main.PrefabOver(Index);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!OnlyTitle)
		{
			Main.PrefabExit(Index);
		}
	}

	private void Update()
	{
		OnlyTitleObj.gameObject.SetActive(OnlyTitle);
		BG.gameObject.SetActive(!OnlyTitle);
	}
}
