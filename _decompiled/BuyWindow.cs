using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyWindow : UI
{
	public FieldStore MainStore;

	public GameObject ItemList;

	public List<SaleItem> SaleList = new List<SaleItem>();

	public GameObject StoreItem;

	public GameObject CashDesk;

	public PadScrollView SellPSV;

	public PadScrollView DeskPSV;

	public ScrollRect SellScrollRect;

	public ScrollRect DeskScrollRect;

	private bool TargetUpdate;

	public List<StoreItemButton> SellItems = new List<StoreItemButton>();

	public List<StoreItemButton> DeskItems = new List<StoreItemButton>();

	public SpecialStore sMain;

	public List<ItemBase> OriginItems;

	public TextMeshProUGUI CashdeskPrice;

	public GameObject BuyButton;

	public Button BuyBtn;

	public List<GameObject> Windows = new List<GameObject>();

	public List<GameObject> PadKeys;

	public RectTransform SelectEffect;

	public List<Image> SelectHighlight = new List<Image>();

	public List<Transform> Titles = new List<Transform>();

	public StoreIdentifyUI Identify;

	private int NowPageIndex;

	private PadLayout SellLayout;

	private PadLayout DeskLayout;

	private List<PadLayout> FieldLayouts = new List<PadLayout>();

	public Scrollbar Bar;

	private List<RectTransform> SellRt
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (StoreItemButton sellItem in SellItems)
			{
				if (sellItem.gameObject.activeSelf)
				{
					list.Add(sellItem.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private List<RectTransform> DeskRt
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (StoreItemButton deskItem in DeskItems)
			{
				if (deskItem.gameObject.activeSelf)
				{
					list.Add(deskItem.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public override void Start()
	{
		base.Start();
		CashdeskPrice.transform.parent.gameObject.SetActive(value: false);
		BuyButton.gameObject.SetActive(value: false);
		BuyBtn.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		foreach (GameObject padKey in PadKeys)
		{
			padKey.SetActive(GamepadManager.IsPad);
		}
		if (GamepadManager.IsPad)
		{
			BuyBtn.gameObject.SetActive(value: false);
			if (GamepadManager.IsLayoutMode)
			{
				if (GamepadManager.Get() == SellLayout)
				{
					SellPSV.enabled = true;
					DeskPSV.enabled = false;
				}
				else if (GamepadManager.Get() == DeskLayout)
				{
					SellPSV.enabled = false;
					DeskPSV.enabled = true;
				}
			}
		}
		if (DeskItems.Count != 0)
		{
			int num = 0;
			foreach (StoreItemButton deskItem in DeskItems)
			{
				num += deskItem.priceNum * deskItem.Item.StackCount;
			}
			if (num > PlayData.Gold)
			{
				CashdeskPrice.text = Misc.InputColor(num.ToString(), "FF1717FF");
			}
			else
			{
				CashdeskPrice.text = num.ToString();
			}
			CashdeskPrice.transform.parent.gameObject.SetActive(value: true);
			if (!GamepadManager.IsPad)
			{
				BuyBtn.gameObject.SetActive(value: true);
			}
		}
		else
		{
			CashdeskPrice.transform.parent.gameObject.SetActive(value: false);
			if (!GamepadManager.IsPad)
			{
				BuyBtn.gameObject.SetActive(value: false);
			}
		}
		if (!TargetUpdate)
		{
			return;
		}
		TargetUpdate = false;
		if (GamepadManager.IsPad)
		{
			SellLayout.Targets = SellRt;
			DeskLayout.Targets = DeskRt;
			if (SellRt.Count == 0)
			{
				GamepadManager.ChangeLayout(DeskLayout, IndexChange: true);
			}
		}
	}

	private void OpenCharStat()
	{
		UIManager.BeforeUI.Add(this);
		UIManager.CharstatOpen();
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Tab)))
		{
			UIManager.BeforeUI.Add(this);
			UIManager.CharstatOpen();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
		{
			UIManager.BeforeUI.Add(this);
			UIManager.CharstatOpen();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			BuyButtonClick();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
		{
			Click(0);
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
		{
			Click(1);
		}
	}

	public void Init(List<ItemBase> Items, FieldStore Store = null)
	{
		MainStore = Store;
		int num;
		for (num = 0; num < ItemList.transform.childCount; num++)
		{
			Object.Destroy(ItemList.transform.GetChild(num).gameObject);
			num--;
		}
		OriginItems = Items;
		foreach (ItemBase Item in Items)
		{
			MakeItem(Item);
		}
		Bar.value = 1f;
		base.transform.localRotation = default(Quaternion);
		FieldLayouts.AddRange(GamepadManager.GetList());
		GamepadManager.GetList().Clear();
		int layoutMax = GamepadManager.LayoutMax;
		SellLayout = new PadLayout
		{
			ColumnNum = 6,
			Index = layoutMax++,
			TargetType = typeof(StoreItemButton),
			LayoutType = typeof(BuyWindow),
			Size = new Vector2(142f, 226f),
			DontDestroy = true
		};
		DeskLayout = new PadLayout
		{
			ColumnNum = 6,
			Index = layoutMax++,
			TargetType = typeof(StoreItemButton),
			LayoutType = typeof(BuyWindow),
			Size = new Vector2(142f, 226f),
			DontDestroy = true
		};
		GamepadManager.Add(DeskLayout);
		GamepadManager.Add(SellLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(SellLayout, IndexChange: true);
			SellPSV.MainList = SellItems.Cast<object>().ToList();
			DeskPSV.MainList = DeskItems.Cast<object>().ToList();
		}
	}

	public void MakeItem(ItemBase i)
	{
		GameObject TempI = Object.Instantiate(StoreItem);
		TempI.transform.SetParent(ItemList.transform);
		TempI.GetComponent<ScrollEvent>().SR = SellScrollRect;
		Misc.UIInit(TempI);
		bool flag = false;
		foreach (SaleItem sale in SaleList)
		{
			if (sale.ItemKey == i.itemkey)
			{
				TempI.GetComponent<StoreItemButton>().SetInfo(i, sale.Price);
				TempI.GetComponent<StoreItemButton>().MyButton.onClick.RemoveAllListeners();
				TempI.GetComponent<StoreItemButton>().MyButton.onClick.AddListener(delegate
				{
					ToCashDesk(TempI.GetComponent<StoreItemButton>());
				});
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			TempI.GetComponent<StoreItemButton>().SetInfo(i);
			TempI.GetComponent<StoreItemButton>().MyButton.onClick.RemoveAllListeners();
			TempI.GetComponent<StoreItemButton>().MyButton.onClick.AddListener(delegate
			{
				ToCashDesk(TempI.GetComponent<StoreItemButton>());
			});
		}
		SellItems.Add(TempI.GetComponent<StoreItemButton>());
		TargetUpdate = true;
	}

	public bool InventoryCheck(ItemBase additem)
	{
		ItemBase itemBase = additem.Clone();
		itemBase.StackCount = 1;
		List<ItemBase> list = new List<ItemBase>();
		list.Add(itemBase);
		foreach (StoreItemButton deskItem in DeskItems)
		{
			if (!deskItem.Item.OutInventory)
			{
				list.Add(deskItem.Item);
			}
		}
		InventoryManager inventoryManager = new InventoryManager();
		List<ItemBase> list2 = new List<ItemBase>();
		foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
		{
			if (inventoryItem == null)
			{
				list2.Add(null);
			}
			else
			{
				list2.Add(inventoryItem.Clone());
			}
		}
		inventoryManager.InventoryItems = list2;
		foreach (ItemBase item in list)
		{
			if (!item.GetisEquip && !item.OutInventory)
			{
				int stackCount = item.StackCount;
				if (!inventoryManager.AddNewItem(item))
				{
					item.StackCount = stackCount;
					return false;
				}
			}
			else if (item.GetisEquip && !inventoryManager.AddNewItem(item))
			{
				return false;
			}
		}
		return true;
	}

	public void ToCashDesk(StoreItemButton ItemButton)
	{
		if (!InventoryCheck(ItemButton.Item))
		{
			ToolTipWindow.NewToolTip(ItemButton.transform, ScriptLocalization.UI_Tooltip.InventoryFull, 350, Vector2.zero, Vector2.zero, Vector2.zero);
			return;
		}
		ItemButton.Item.StackCount--;
		if (ItemButton.Item.StackCount == 0)
		{
			Object.Destroy(ItemButton.gameObject);
			SellItems.Remove(ItemButton);
		}
		foreach (StoreItemButton deskItem in DeskItems)
		{
			if (deskItem.Item.itemkey == ItemButton.Item.itemkey && deskItem.Item.StackCount < deskItem.Item.MaxStack)
			{
				deskItem.Item.StackCount++;
				return;
			}
		}
		GameObject TempI = Object.Instantiate(StoreItem);
		TempI.transform.SetParent(CashDesk.transform);
		TempI.GetComponent<ScrollEvent>().SR = DeskScrollRect;
		Misc.UIInit(TempI);
		bool flag = false;
		ItemBase itemBase = ItemButton.Item.Clone();
		itemBase.StackCount = 1;
		if (ItemButton.Item is Item_Equip && !string.IsNullOrEmpty((ItemButton.Item as Item_Equip).Curse.Name))
		{
			(itemBase as Item_Equip).Curse = (ItemButton.Item as Item_Equip).Curse;
			(itemBase as Item_Equip)._Isidentify = true;
		}
		foreach (SaleItem sale in SaleList)
		{
			if (sale.ItemKey == ItemButton.Item.itemkey)
			{
				TempI.GetComponent<StoreItemButton>().SetInfo(itemBase, sale.Price);
				TempI.GetComponent<StoreItemButton>().MyButton.onClick.RemoveAllListeners();
				TempI.GetComponent<StoreItemButton>().MyButton.onClick.AddListener(delegate
				{
					ToSellList(TempI.GetComponent<StoreItemButton>());
				});
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			TempI.GetComponent<StoreItemButton>().SetInfo(itemBase);
			TempI.GetComponent<StoreItemButton>().MyButton.onClick.RemoveAllListeners();
			TempI.GetComponent<StoreItemButton>().MyButton.onClick.AddListener(delegate
			{
				ToSellList(TempI.GetComponent<StoreItemButton>());
			});
		}
		DeskItems.Add(TempI.GetComponent<StoreItemButton>());
		TargetUpdate = true;
	}

	public void ToSellList(StoreItemButton ItemButton)
	{
		ItemButton.Item.StackCount--;
		ItemButton.GetComponent<ScrollEvent>().SR = SellScrollRect;
		if (ItemButton.Item.StackCount == 0)
		{
			Object.Destroy(ItemButton.gameObject);
			DeskItems.Remove(ItemButton);
		}
		foreach (StoreItemButton sellItem in SellItems)
		{
			if (sellItem.Item.itemkey == ItemButton.Item.itemkey && sellItem.Item.StackCount < sellItem.Item.MaxStack)
			{
				sellItem.Item.StackCount++;
				return;
			}
		}
		ItemBase itemBase = ItemButton.Item.Clone();
		itemBase.StackCount = 1;
		if (ItemButton.Item is Item_Equip && !string.IsNullOrEmpty((ItemButton.Item as Item_Equip).Curse.Name))
		{
			(itemBase as Item_Equip).Curse = (ItemButton.Item as Item_Equip).Curse;
			(itemBase as Item_Equip)._Isidentify = true;
		}
		MakeItem(itemBase);
	}

	public override void Delete()
	{
		int num;
		for (num = 0; num < DeskItems.Count; num++)
		{
			int stackCount = DeskItems[num].Item.StackCount;
			for (int i = 0; i < stackCount; i++)
			{
				ToSellList(DeskItems[num]);
			}
			num--;
		}
		OriginItems.Clear();
		foreach (StoreItemButton sellItem in SellItems)
		{
			OriginItems.Add(sellItem.Item);
		}
		FieldSystem.instance.CamChange(Mode: false);
		if (Identify.gameObject.activeSelf)
		{
			Identify.ESC();
		}
		GamepadManager.GetList().Clear();
		GamepadManager.GetList().AddRange(FieldLayouts);
		GamepadManager.IsLayoutMode = false;
		if (sMain != null)
		{
			sMain.StoreItemSave();
		}
		base.Delete();
	}

	public void BuyButtonClick()
	{
		int num = 0;
		foreach (StoreItemButton deskItem in DeskItems)
		{
			num += deskItem.priceNum * deskItem.Item.StackCount;
		}
		if (num > PlayData.Gold)
		{
			ToolTipWindow.NewToolTip(BuyButton.transform, ScriptLocalization.UI_Tooltip.NotEnoughGold, 350, Vector2.zero, Vector2.zero, Vector2.zero);
			return;
		}
		PlayData.Gold -= num;
		List<ItemBase> list = new List<ItemBase>();
		foreach (StoreItemButton deskItem2 in DeskItems)
		{
			if (deskItem2.Item is Item_Passive || deskItem2.Item is Item_Active)
			{
				PlayData.TSavedata.StorePassiveBuyNum++;
			}
			deskItem2.Item.Store = false;
			list.Add(deskItem2.Item);
		}
		InventoryManager inventoryManager = new InventoryManager();
		inventoryManager.InventoryItems = list;
		foreach (ItemBase item in list)
		{
			if (item.itemkey == GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC)
			{
				PlayData.TSavedata.IsGetDLCTicket = true;
			}
			else if (item.itemkey == GDEItemKeys.Item_Consume_DLC_Ticket_CasinoDLC)
			{
				PlayData.TSavedata.IsGetDLCTicket_Casino = true;
			}
		}
		inventoryManager.ToInventory();
		MasterAudio.PlaySound("CashRegister");
		int num2;
		for (num2 = 0; num2 < DeskItems.Count; num2++)
		{
			Object.Destroy(DeskItems[num2].gameObject);
			DeskItems.RemoveAt(num2);
			num2--;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.ChangeLayout(SellLayout, IndexChange: true);
			TargetUpdate = true;
		}
	}

	public void Enter(int index)
	{
		if (index == NowPageIndex)
		{
			return;
		}
		for (int i = 0; i < SelectHighlight.Count; i++)
		{
			if (i != NowPageIndex)
			{
				SelectHighlight[i].color = new Color(1f, 1f, 1f, 0f);
			}
		}
		SelectHighlight[index].color = new Color(1f, 1f, 1f, 0.5f);
	}

	public void Exit(int index)
	{
		if (index == NowPageIndex)
		{
			return;
		}
		for (int i = 0; i < SelectHighlight.Count; i++)
		{
			if (i != NowPageIndex)
			{
				SelectHighlight[i].color = new Color(1f, 1f, 1f, 0f);
			}
		}
	}

	public void Click(int index)
	{
		if (index == NowPageIndex)
		{
			return;
		}
		NowPageIndex = index;
		switch (index)
		{
		case 0:
			if (SellLayout != null)
			{
				GamepadManager.Add(DeskLayout);
				GamepadManager.Add(SellLayout);
				if (GamepadManager.IsPad)
				{
					GamepadManager.IsLayoutMode = true;
					GamepadManager.SetTargetIndex(0);
					GamepadManager.ChangeLayout(SellLayout, IndexChange: true);
					SellPSV.MainList = SellItems.Cast<object>().ToList();
					DeskPSV.MainList = DeskItems.Cast<object>().ToList();
				}
			}
			break;
		case 1:
			if (SellLayout != null)
			{
				GamepadManager.Remove(DeskLayout);
				GamepadManager.Remove(SellLayout);
			}
			Windows[1].GetComponent<StoreIdentifyUI>().LayoutSetting();
			break;
		}
		for (int i = 0; i < SelectHighlight.Count; i++)
		{
			if (i != NowPageIndex)
			{
				SelectHighlight[i].color = new Color(1f, 1f, 1f, 0f);
			}
		}
		SelectHighlight[index].color = new Color(1f, 1f, 1f, 0.7f);
		ChangeTab(index);
	}

	private void MoveRight()
	{
		NowPageIndex++;
		if (NowPageIndex > Windows.Count - 1)
		{
			NowPageIndex = Windows.Count - 1;
		}
		else
		{
			ChangeTab(NowPageIndex);
		}
	}

	private void MoveLeft()
	{
		NowPageIndex--;
		if (NowPageIndex < 0)
		{
			NowPageIndex = 0;
		}
		else
		{
			ChangeTab(NowPageIndex);
		}
	}

	private void ChangeTab(int index)
	{
		SelectEffect.SetParent(Titles[index]);
		SelectEffect.DOAnchorPosX(0f, 0.1f);
		foreach (GameObject window in Windows)
		{
			window.SetActive(value: false);
		}
		Windows[index].SetActive(value: true);
		switch (index)
		{
		case 1:
		{
			int num;
			for (num = 0; num < DeskItems.Count; num++)
			{
				int stackCount = DeskItems[num].Item.StackCount;
				for (int i = 0; i < stackCount; i++)
				{
					ToSellList(DeskItems[num]);
				}
				num--;
			}
			OriginItems.Clear();
			{
				foreach (StoreItemButton sellItem in SellItems)
				{
					OriginItems.Add(sellItem.Item);
				}
				break;
			}
		}
		case 0:
			Identify.ESC();
			break;
		}
	}
}
