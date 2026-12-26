using System;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectGiftUI : UI
{
	public Transform Align;

	public GameObject ListObject;

	[HideInInspector]
	public FriendShipUI MainUI;

	public TextMeshProUGUI SubTitle;

	public GDEItem_FriendshipData NowSelectedItem;

	public PadScrollView PSV;

	[Header("ItemInfo")]
	public GameObject ItemInfoObj;

	public Image ItemIcon;

	public TextMeshProUGUI ItemName;

	public TextMeshProUGUI ItemCount;

	public TextMeshProUGUI ItemDesc;

	public Action DeleteAction;

	public ScrollRect SR;

	private PadLayout ItemLayout;

	private List<PadLayout> PrevLayout = new List<PadLayout>();

	private List<GDEItem_FriendshipData> AllItem;

	public CharacterCollection CC;

	public HorizontalLayoutGroup KeyAlign;

	private List<GiftListObject> AllItems = new List<GiftListObject>();

	private List<RectTransform> AllItemTr
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (GiftListObject allItem in AllItems)
			{
				list.Add(allItem.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	public override void Start()
	{
		base.Start();
		ChildClear.Clear(Align);
		AllItem = new List<GDEItem_FriendshipData>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Friendship, out dataKeys);
		foreach (string item2 in dataKeys)
		{
			GDEItem_FriendshipData item = new GDEItem_FriendshipData(item2);
			AllItem.Add(item);
			GiftListObject component = UnityEngine.Object.Instantiate(ListObject, Align).GetComponent<GiftListObject>();
			component.MainUI = this;
			component.Index = AllItem.Count;
			component.GetComponent<ScrollEvent>().SR = SR;
			component.Init(item);
			AllItems.Add(component);
		}
		PSV.MainList = AllItems.Cast<object>().ToList();
		if (MainUI == null)
		{
			SubTitle.text = ScriptLocalization.UI_FriendShip_SelectGift.ShowSubTitle;
		}
		else
		{
			SubTitle.text = ScriptLocalization.UI_FriendShip_SelectGift.GiveSubTitle;
		}
		LayoutSetting();
	}

	private void LayoutSetting()
	{
		if (GamepadManager.GetList().Count > 0)
		{
			PrevLayout.AddRange(GamepadManager.GetList());
		}
		GamepadManager.ListClear();
		if (ItemLayout == null)
		{
			ItemLayout = new PadLayout
			{
				Index = 0,
				ColumnNum = 1,
				LayoutType = typeof(SelectGiftUI),
				TargetType = typeof(GiftListObject),
				UseBox = false,
				OnlyMoveVertical = true,
				Targets = AllItemTr
			};
		}
		GamepadManager.Add(ItemLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(ItemLayout, IndexChange: true);
		}
	}

	public void SetGift()
	{
		if (!(MainUI == null))
		{
			MasterAudio.PlaySound("SE_ClickButton");
			MainUI.NowSelectItem = NowSelectedItem;
			MainUI.SelectedGiftText.text = ScriptLocalization.UI_FriendShip_FriendShip.SelectedItem + "\n<size=30><color=white>" + NowSelectedItem.name + "</color></size>";
			AddressableLoadManager.LoadAsyncAction(NowSelectedItem.Icon_Path, AddressableLoadManager.ManageType.Stage, MainUI.SelectedGiftIcon);
			MainUI.LayoutSetting();
			Delete();
		}
	}

	public void SelectGift(GDEItem_FriendshipData SelectedGift, int Num, int Count, bool IsFound)
	{
		NowSelectedItem = SelectedGift;
		ItemInfoObj.gameObject.SetActive(value: true);
		ItemIcon.sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(SelectedGift.Icon_Path, AddressableLoadManager.ManageType.Stage);
		ItemIcon.GetComponent<_2dxFX_GrayScale>().enabled = !IsFound;
		ItemCount.text = "x" + Count;
		if (IsFound)
		{
			ItemName.text = "No." + Num.ToString("D2") + " " + SelectedGift.name;
			ItemDesc.text = SelectedGift.Description;
		}
		else
		{
			ItemName.text = "No." + Num.ToString("D2") + " ???";
			ItemDesc.text = "";
		}
	}

	public override void Delete()
	{
		GamepadManager.ListClear();
		GamepadManager.AddRange(PrevLayout);
		if (CC != null)
		{
			CC.isFriendShipUIOpen = false;
		}
		DeleteAction?.Invoke();
		base.Delete();
	}
}
