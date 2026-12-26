using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FriendShipReplayPrefab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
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

	public int Index;

	public FriendShipWindow Main;

	[HideInInspector]
	public string DialoguePath;

	[HideInInspector]
	public string CharKey;

	public OnlyTitle OnlyTitleObj;

	public bool IsOnlyTitle;

	public bool IsArchive;

	public bool IsFinal;

	public ScrollEvent SE;

	public int Level;

	public void Over()
	{
		if (GamepadManager.IsPad && !IsOnlyTitle)
		{
			Main.PrefabOver(Index);
		}
	}

	public void Click()
	{
		if (GamepadManager.IsPad && !Lock && !IsOnlyTitle)
		{
			Main.PrefabClick(Index);
		}
	}

	public void Exit()
	{
		if (GamepadManager.IsPad && !IsOnlyTitle)
		{
			Main.PrefabExit(Index);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Right && !IsOnlyTitle)
		{
			Main.PrefabClick(Index);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!IsOnlyTitle)
		{
			Main.PrefabOver(Index);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!IsOnlyTitle)
		{
			Main.PrefabExit(Index);
		}
	}

	private void Update()
	{
		OnlyTitleObj.gameObject.SetActive(IsOnlyTitle);
		if (IsOnlyTitle)
		{
			UnlockObj.SetActive(value: false);
			LockObj.SetActive(value: false);
		}
		else
		{
			UnlockObj.SetActive(!Lock);
			LockObj.SetActive(Lock);
		}
	}
}
