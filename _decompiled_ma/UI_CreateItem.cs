using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CreateItem : UI
{
	public class ClassComparer : IComparer<ItemBase>
	{
		public int Compare(ItemBase x, ItemBase y)
		{
			if (x.ItemTypeKey == GDESchemaKeys.Item_Passive)
			{
				return 1;
			}
			if (x.ItemClassNum > y.ItemClassNum)
			{
				return 1;
			}
			if (x.ItemClassNum < y.ItemClassNum)
			{
				return -1;
			}
			return 0;
		}
	}

	public InventoryManager InputInven;

	public InventoryManager OutputInven;

	public Button ShowCreateEnabledItemsButton;

	public Button ChangeButton;

	public Button ApplyButton;

	public Sprite Box_Inactive;

	public Sprite Box_Active;

	private bool IsReward;

	private ItemBase NowItem;

	private bool IsMain = true;

	public CampUI Main;

	public TextMeshProUGUI Price;

	public GameObject HoldKeyObj;

	public TextMeshProUGUI CreateDesc;

	private Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();

	public Gamepad_HoldKey Apply_HoldKey;

	public static bool SpecificActive { get; private set; }

	public override void Start()
	{
		base.Start();
		Init();
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			ShowAllItems();
		}
		if (Apply_HoldKey.GetHoldKeyDown())
		{
			Apply();
		}
		else if (Input.GetKeyUp(GamepadManager.XBOX_X_KEY))
		{
			ShowAllItems();
		}
	}

	private void Init()
	{
		InputInven.CreateInven(1);
		OutputInven.CreateInven(1);
		IsReward = false;
		IsMain = true;
		if (Layouts.Count != 0)
		{
			return;
		}
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 2,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(ItemSlot),
			LayoutType = typeof(UI_CreateItem),
			Size = new Vector2(120f, 120f)
		};
		padLayout.Targets.Add(InputInven.Align.transform.GetChild(0).GetComponent<RectTransform>());
		padLayout.Targets.Add(OutputInven.Align.transform.GetChild(0).GetComponent<RectTransform>());
		Layouts.Add("ItemLayout", padLayout);
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(Image),
			LayoutType = typeof(UI_CreateItem),
			UseBox = false
		};
		padLayout2.Targets.Add(ChangeButton.GetComponent<RectTransform>());
		Layouts.Add("ButtonLayout", padLayout2);
		foreach (PadLayout value in Layouts.Values)
		{
			GamepadManager.Add(value);
		}
		GamepadManager.RefreshList();
		if (GamepadManager.IsPad)
		{
			GamepadManager.inst.ItemSelectDel = ItemMove;
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(PartyInventory.Ins.InvenLayout, IndexChange: true);
		}
	}

	private void ItemMove(ItemBase item)
	{
		if (!IsMain)
		{
			return;
		}
		if (item.MyManager == PartyInventory.InvenM)
		{
			if (InputInven.InventoryItems[0] != null)
			{
				PartyInventory.InvenM.AddNewItem(InputInven.InventoryItems[0]);
			}
			List<ItemBase> list = new List<ItemBase>();
			list.Add(item);
			InputInven.CreateInven(list);
			PartyInventory.InvenM.DelItem(item);
		}
		else
		{
			InputInven.DelItem(item);
			PartyInventory.InvenM.AddNewItem(item);
		}
	}

	private void Update()
	{
		Price.color = ((PlayData.TSavedata._Gold >= 100) ? Misc.HexColor("FEAC27") : Misc.HexColor("FF1717"));
		HoldKeyObj.SetActive(ApplyButton.interactable && GamepadManager.IsPad);
		CreateDesc.color = (ApplyButton.interactable ? new Color(1f, 1f, 1f, 1f) : Misc.HexColor("525252"));
		if (!IsReward)
		{
			ApplyButton.interactable = OutputInven.InventoryItems[0] != null && PlayData.TSavedata._Gold >= 100;
		}
		else
		{
			ApplyButton.interactable = false;
		}
		if (InputInven.InventoryItems[0] != null)
		{
			if (NowItem != InputInven.InventoryItems[0])
			{
				OutputInven.CreateInven(1);
				NowItem = InputInven.InventoryItems[0];
				ShowCreateEnabledItems();
			}
			OutputInven.GetComponent<Image>().sprite = Box_Active;
		}
		else
		{
			OutputInven.GetComponent<Image>().sprite = Box_Inactive;
			if (NowItem != null)
			{
				NowItem = null;
				OutputInven.CreateInven(1);
			}
		}
		if (Layouts.Count > 0 && Layouts["ItemLayout"] != null)
		{
			Layouts["ItemLayout"].Targets[0] = InputInven.Align.transform.GetChild(0).GetComponent<RectTransform>();
			Layouts["ItemLayout"].Targets[1] = OutputInven.Align.transform.GetChild(0).GetComponent<RectTransform>();
		}
	}

	private void Awake()
	{
		SpecificActive = true;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		SpecificActive = false;
	}

	public void ShowCreateEnabledItems()
	{
		List<ItemBase> list = new List<ItemBase>();
		ItemBase itemBase = InputInven.InventoryItems[0];
		if (itemBase == null)
		{
			return;
		}
		if (itemBase.itemkey == GDEItemKeys.Item_Active_LucysNecklace || itemBase.itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || itemBase.itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || itemBase.itemkey == GDEItemKeys.Item_Active_LucysNecklace4 || itemBase.itemkey == GDEItemKeys.Item_Active_ShadowPriest_Thurible)
		{
			EffectView.SimpleTextout(ApplyButton.transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		foreach (string savedPreviousItem in SaveManager.NowData.SavedPreviousItems)
		{
			if (PlayData.TSavedata.EquipList_Legendary.Contains(savedPreviousItem) || PlayData.TSavedata.EquipList_Unique.Contains(savedPreviousItem) || PlayData.TSavedata.PassiveList.Contains(savedPreviousItem) || PlayData.TSavedata.ActiveList.Contains(savedPreviousItem))
			{
				continue;
			}
			ItemBase item = ItemBase.GetItem(savedPreviousItem);
			if (item == null || !(item.ItemTypeKey == itemBase.ItemTypeKey))
			{
				continue;
			}
			if (item.ItemTypeKey == GDESchemaKeys.Item_Equip)
			{
				if (item.ItemClassNum == itemBase.ItemClassNum)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			IsMain = false;
			list.Sort(new ClassComparer());
			GetComponent<CanvasGroup>().alpha = 0f;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			GetComponent<CanvasGroup>().interactable = false;
			SelectItemUI se = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			se.Init(list, ShowItemToOutputInven, back: true);
			se.BackButtonFunc = BackBtnFunc;
			se.BackButton.GetComponent<Button>().onClick.AddListener(delegate
			{
				IsMain = true;
				GetComponent<CanvasGroup>().alpha = 1f;
				GetComponent<CanvasGroup>().blocksRaycasts = true;
				GetComponent<CanvasGroup>().interactable = true;
				se.GetComponent<UI>().SelfDestroy();
			});
		}
		else if (itemBase.ItemTypeKey == GDESchemaKeys.Item_Equip || itemBase.ItemTypeKey == GDESchemaKeys.Item_Passive || itemBase.ItemTypeKey == GDESchemaKeys.Item_Active)
		{
			EffectView.SimpleTextout(ApplyButton.transform, ScriptLocalization.UI_SmallUI_CreateItem.ThereisnoConditionalItem);
		}
		else
		{
			EffectView.SimpleTextout(ApplyButton.transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}

	public void ShowAllItems()
	{
		if (!IsMain)
		{
			return;
		}
		List<ItemBase> list = new List<ItemBase>();
		foreach (string savedPreviousItem in SaveManager.NowData.SavedPreviousItems)
		{
			if (!PlayData.TSavedata.EquipList_Legendary.Contains(savedPreviousItem) && !PlayData.TSavedata.EquipList_Unique.Contains(savedPreviousItem) && !PlayData.TSavedata.PassiveList.Contains(savedPreviousItem) && !PlayData.TSavedata.ActiveList.Contains(savedPreviousItem))
			{
				ItemBase item = ItemBase.GetItem(savedPreviousItem);
				if (item != null)
				{
					_ = item.ItemTypeKey == GDESchemaKeys.Item_Equip;
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			IsMain = false;
			list.Sort(new ClassComparer());
			GetComponent<CanvasGroup>().alpha = 0f;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			GetComponent<CanvasGroup>().interactable = false;
			SelectItemUI se = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			se.Init(list, ReturnToUI, back: true);
			se.BackButtonFunc = BackBtnFunc;
			se.BackButton.GetComponent<Button>().onClick.AddListener(delegate
			{
				IsMain = true;
				GetComponent<CanvasGroup>().alpha = 1f;
				GetComponent<CanvasGroup>().blocksRaycasts = true;
				GetComponent<CanvasGroup>().interactable = true;
				se.SelfDestroy();
			});
		}
		else
		{
			EffectView.SimpleTextout(ApplyButton.transform, ScriptLocalization.UI_SmallUI_CreateItem.ThereisnoConditionalItem);
		}
	}

	private void BackBtnFunc(UI ui)
	{
		IsMain = true;
		GetComponent<CanvasGroup>().alpha = 1f;
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
		ui.SelfDestroy();
	}

	public void ReturnToUI(ItemBase item)
	{
		UIManager.inst.StartCoroutine(Co_DelayReturnToUI());
	}

	private IEnumerator Co_DelayReturnToUI()
	{
		yield return null;
		IsMain = true;
		GetComponent<CanvasGroup>().alpha = 1f;
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
	}

	private void ShowItemToOutputInven(ItemBase item)
	{
		IsMain = true;
		List<ItemBase> list = new List<ItemBase>();
		list.Add(item);
		OutputInven.CreateInven(list);
		GetComponent<CanvasGroup>().alpha = 1f;
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
	}

	public void Apply()
	{
		if (PlayData.TSavedata._Gold < 100)
		{
			return;
		}
		PlayData.TSavedata._Gold -= 100;
		IsReward = true;
		ItemBase itemBase = OutputInven.InventoryItems[0];
		if (itemBase.ItemTypeKey == GDESchemaKeys.Item_Passive)
		{
			PlayData.TSavedata.PassiveList.Add(itemBase.itemkey);
		}
		if (itemBase.ItemTypeKey == GDESchemaKeys.Item_Active)
		{
			PlayData.TSavedata.ActiveList.Add(itemBase.itemkey);
		}
		if (itemBase.ItemTypeKey == GDESchemaKeys.Item_Equip)
		{
			if (itemBase.ItemClassNum == 3)
			{
				PlayData.TSavedata.EquipList_Unique.Add(itemBase.itemkey);
			}
			if (itemBase.ItemClassNum == 4)
			{
				PlayData.TSavedata.EquipList_Legendary.Add(itemBase.itemkey);
			}
			if (itemBase.itemkey == GDEItemKeys.Item_Equip_FoxOrb_0 || itemBase.itemkey == GDEItemKeys.Item_Equip_FoxOrb)
			{
				PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_FoxOrb);
				PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_FoxOrb_0);
			}
			if (itemBase.itemkey == GDEItemKeys.Item_Equip_SweetPotato_1 || itemBase.itemkey == GDEItemKeys.Item_Equip_SweetPotato_0 || itemBase.itemkey == GDEItemKeys.Item_Equip_SweetPotato)
			{
				PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_SweetPotato);
				PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_SweetPotato_0);
				PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_SweetPotato_1);
			}
		}
		SaveManager.NowData.SavedPreviousItems.Remove(itemBase.itemkey);
		InventoryManager.Reward(OutputInven.InventoryItems);
		Init();
	}

	public void ESC()
	{
		if (!IsMain)
		{
			return;
		}
		if (InputInven.InventoryItems[0] != null && !IsReward)
		{
			InputInven.ToInventory();
		}
		if (Layouts.Count > 0)
		{
			foreach (PadLayout value in Layouts.Values)
			{
				GamepadManager.RemoveOne(value);
			}
			GamepadManager.RefreshList();
		}
		PartyInventory.Ins.ItemSelectDel = null;
		Main.CampUIOn();
		SelfDestroy();
	}
}
