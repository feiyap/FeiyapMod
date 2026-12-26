using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendShipVendingUI : UI
{
	public FriendShipVendingObj VendingObj;

	public Transform Align;

	public TextMeshProUGUI TimeMoney;

	public TextMeshProUGUI PriceText;

	public TextMeshProUGUI AllPriceText;

	private const int Price = 2;

	private int allPrice;

	public GiftItemWindow GiftItemPrefab;

	private GiftItemWindow GiftItemObj;

	public List<FriendShipVendingObj> ObjList = new List<FriendShipVendingObj>();

	public int ItemIndex = -1;

	public Button PlayBtn;

	public Button PlayAllBtn;

	public bool IsPlay;

	public PadLayout ItemLayout;

	public PadLayout BtnLayout;

	private List<PadLayout> PrevLayout = new List<PadLayout>();

	private int AllPrice
	{
		get
		{
			allPrice = 0;
			foreach (FriendShipVendingObj obj in ObjList)
			{
				if (!obj.IsSoldOut)
				{
					allPrice += 2;
				}
			}
			return allPrice;
		}
	}

	private List<RectTransform> ItemTr
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (FriendShipVendingObj obj in ObjList)
			{
				list.Add(obj.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	public override void Start()
	{
		base.Start();
		GetComponent<CanvasGroup>().DOFade(1f, 0.5f);
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Friendship, out dataKeys);
		List<string> tempList = new List<string>();
		if (SaveManager.NowData.VendingItems.Count > 0)
		{
			if (SaveManager.NowData.VendingRefill)
			{
				tempList.AddRange(dataKeys.Random(6));
				SaveManager.NowData.VendingItems.Clear();
				SaveManager.NowData.VendingItems.AddRange(tempList);
				SaveManager.NowData.VendingBuyItems.Clear();
				SaveManager.NowData.VendingRefill = false;
			}
			else
			{
				tempList.AddRange(SaveManager.NowData.VendingItems);
			}
		}
		else
		{
			tempList.AddRange(dataKeys.Random(6));
			SaveManager.NowData.VendingItems.Clear();
			SaveManager.NowData.VendingItems.AddRange(tempList);
			SaveManager.NowData.VendingBuyItems.Clear();
			SaveManager.NowData.VendingRefill = false;
		}
		int i;
		for (i = 0; i < tempList.Count; i++)
		{
			GDEItem_FriendshipData item = new GDEItem_FriendshipData(tempList[i]);
			FriendShipVendingObj friendShipVendingObj = Object.Instantiate(VendingObj, Align);
			friendShipVendingObj.Init(item);
			friendShipVendingObj.Index = i;
			friendShipVendingObj.Main = this;
			if (SaveManager.NowData.VendingBuyItems.Find((string a) => a == tempList[i]) != null)
			{
				friendShipVendingObj.IsSoldOut = true;
			}
			ObjList.Add(friendShipVendingObj);
		}
		if (GamepadManager.GetList().Count > 0)
		{
			PrevLayout.AddRange(GamepadManager.GetList());
			GamepadManager.ListClear();
		}
		if (ItemLayout == null)
		{
			ItemLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 3,
				LayoutType = typeof(FriendShipVendingUI),
				TargetType = typeof(FriendShipVendingObj),
				Size = new Vector2(270f, 270f),
				Pos = new Vector3(0f, 42.5f, 0f)
			};
			BtnLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 1,
				LayoutType = typeof(FriendShipVendingUI),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = true,
				Size = new Vector2(327f, 77f)
			};
			BtnLayout.Targets.Add(PlayAllBtn.GetComponent<RectTransform>());
			GamepadManager.Add(ItemLayout);
			GamepadManager.Add(BtnLayout);
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ItemLayout);
		}
		if (SaveManager.NowData.TalkMarkFlag.Count > 0)
		{
			SaveManager.NowData.TalkMarkFlag[2] = false;
			SaveManager.savemanager.Save();
		}
	}

	private void Update()
	{
		TimeMoney.text = "<mspace=mspace=33.2>" + SaveManager.NowData.TimeMoney + "</mspace>";
		PriceText.text = "<sprite=0> " + 2;
		AllPriceText.text = "<sprite=0> " + AllPrice;
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = IsPlay;
			GamepadManager.IsLayoutMode = true;
		}
		if (IsPlay)
		{
			return;
		}
		if (SaveManager.NowData.TimeMoney < 2 || ItemIndex == -1)
		{
			PlayBtn.interactable = false;
			if (BtnLayout != null)
			{
				BtnLayout.UseBox = true;
			}
		}
		else
		{
			PlayBtn.interactable = true;
			if (BtnLayout != null)
			{
				BtnLayout.UseBox = false;
			}
		}
		if (PlayAllBtn != null)
		{
			PlayAllBtn.interactable = SaveManager.NowData.TimeMoney >= AllPrice && AllPrice > 0;
		}
		if (GamepadManager.IsPad && ItemLayout != null)
		{
			ItemLayout.Targets = ItemTr;
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			FriendShipGiftItemView();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			FriendShipGiftItemView();
		}
	}

	public void FriendShipGiftItemView()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.GiftUI, AddressableLoadManager.ManageType.EachStage);
	}

	public void Play()
	{
		if (!IsPlay && SaveManager.NowData.TimeMoney >= 2 && ItemIndex != -1)
		{
			MasterAudio.PlaySound("Vending Machine");
			IsPlay = true;
			SaveManager.NowData.TimeMoney -= 2;
			PlayBtn.interactable = false;
			SaveManager.NowData.VendingBuyItems.Add(ObjList[ItemIndex].MyItem.Key);
			GiftItemWindowOn(ObjList[ItemIndex]);
			ObjList[ItemIndex].IsSoldOut = true;
			ItemIndex = -1;
		}
	}

	private void GiftItemWindowOn(FriendShipVendingObj f)
	{
		if (GiftItemObj == null)
		{
			GiftItemObj = UIManager.InstantiateActiveAddressable(UIManager.inst.GiftItemUI, AddressableLoadManager.ManageType.EachStage).GetComponent<GiftItemWindow>();
		}
		GiftItemObj.Init(f.MyItem, this);
	}

	public void PlayAll()
	{
		if (IsPlay)
		{
			return;
		}
		List<FriendShipVendingObj> list = ObjList.FindAll((FriendShipVendingObj obj) => !obj.IsSoldOut);
		if (list.Count == 0)
		{
			return;
		}
		int num = list.Count * 2;
		if (SaveManager.NowData.TimeMoney < num)
		{
			return;
		}
		MasterAudio.PlaySound("Vending Machine");
		IsPlay = true;
		SaveManager.NowData.TimeMoney -= num;
		PlayBtn.interactable = false;
		foreach (FriendShipVendingObj item in list)
		{
			SaveManager.NowData.VendingBuyItems.Add(item.MyItem.Key);
			item.IsSoldOut = true;
		}
		GiftItemWindowOnList(list);
		ItemIndex = -1;
	}

	private void GiftItemWindowOnList(List<FriendShipVendingObj> list)
	{
		if (GiftItemObj == null)
		{
			GiftItemObj = UIManager.InstantiateActiveAddressable(UIManager.inst.GiftItemUI, AddressableLoadManager.ManageType.EachStage).GetComponent<GiftItemWindow>();
		}
		List<GDEItem_FriendshipData> list2 = new List<GDEItem_FriendshipData>();
		foreach (FriendShipVendingObj item in list)
		{
			list2.Add(item.MyItem);
		}
		GiftItemObj.InitList(list2, this);
	}

	public override void SelfDestroy()
	{
		GamepadManager.ListClear();
		if (PrevLayout.Count > 0)
		{
			GamepadManager.AddRange(PrevLayout);
		}
		GetComponent<CanvasGroup>().DOFade(0f, 0.5f).OnComplete(delegate
		{
			GamepadManager.IsLayoutMode = false;
			base.SelfDestroy();
		});
	}
}
