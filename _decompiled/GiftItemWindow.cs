using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using UnityEngine;

public class GiftItemWindow : UI
{
	public CanvasGroup PressAnyKey;

	public GameObject GiftItemEntryPrefab;

	public Transform ItemContainer;

	private bool On;

	private GDEItem_FriendshipData Data;

	private List<GDEItem_FriendshipData> DataList;

	private FriendShipVendingUI Main;

	private bool PressStart;

	private bool IsListMode;

	private float pressDelay = 0.15f;

	public void Init(string Key, FriendShipVendingUI _main = null)
	{
		Init(new GDEItem_FriendshipData(Key), _main);
	}

	public void Init(GDEItem_FriendshipData _data, FriendShipVendingUI _main = null)
	{
		Data = _data;
		Main = _main;
		IsListMode = false;
		UIManager.inst.StartCoroutine(Co_Init(_data, _main));
	}

	public void InitList(List<GDEItem_FriendshipData> _dataList, FriendShipVendingUI _main = null)
	{
		DataList = _dataList;
		Main = _main;
		IsListMode = true;
		UIManager.inst.StartCoroutine(Co_InitList(_dataList, _main));
	}

	private IEnumerator Co_InitList(List<GDEItem_FriendshipData> _dataList, FriendShipVendingUI _main = null)
	{
		base.gameObject.SetActive(value: true);
		foreach (GDEItem_FriendshipData _data in _dataList)
		{
			GameObject obj = Object.Instantiate(GiftItemEntryPrefab, ItemContainer);
			obj.SetActive(value: true);
			obj.GetComponent<GiftItemEntry>().Init(_data);
		}
		GetComponent<CanvasGroup>().DOFade(1f, pressDelay);
		yield return new WaitForSeconds(0.5f);
		On = true;
		PressAnyKey.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
	}

	private IEnumerator Co_Init(GDEItem_FriendshipData _data, FriendShipVendingUI _main = null)
	{
		base.gameObject.SetActive(value: true);
		GameObject obj = Object.Instantiate(GiftItemEntryPrefab, ItemContainer);
		obj.SetActive(value: true);
		obj.GetComponent<GiftItemEntry>().Init(_data);
		GetComponent<CanvasGroup>().DOFade(1f, pressDelay);
		yield return new WaitForSeconds(0.5f);
		On = true;
		PressAnyKey.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
	}

	private void Update()
	{
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
			GamepadManager.IsLayoutMode = false;
		}
		if (!On)
		{
			return;
		}
		if (!PressStart)
		{
			PressStart = true;
			PressAnyKey.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
		}
		if (Input.anyKeyDown)
		{
			On = false;
			GetComponent<CanvasGroup>().DOFade(0f, pressDelay).OnComplete(delegate
			{
				PressKey();
			});
		}
	}

	private void PressKey()
	{
		GetComponent<CanvasGroup>().alpha = 0f;
		if (Main != null)
		{
			Main.IsPlay = false;
		}
		if (IsListMode && DataList != null)
		{
			foreach (GDEItem_FriendshipData data in DataList)
			{
				SaveManager.FriendShipItemAdd(data.Key);
			}
		}
		else if (Data != null)
		{
			SaveManager.FriendShipItemAdd(Data.Key);
		}
		GamepadManager.LayoutStop = false;
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		SelfDestroy();
	}

	public void SetOn()
	{
		On = true;
	}
}
