using System.Collections.Generic;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreIdentifyUI : InventoryManager
{
	public BuyWindow Main;

	public TextMeshProUGUI Gold;

	public Button IdenBtn;

	private PadLayout ItemLayout;

	private PadLayout ButtonLayout;

	private List<RectTransform> SlotTr => new List<RectTransform> { Align.transform.GetChild(0).GetComponent<RectTransform>() };

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		CreateInven(list);
	}

	public void LayoutSetting()
	{
		if (ItemLayout == null)
		{
			ItemLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 1,
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(StoreIdentifyUI),
				Size = new Vector2(125f, 125f)
			};
			ButtonLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 1,
				TargetType = typeof(ButtonHighliteV2),
				LayoutType = typeof(StoreIdentifyUI),
				UseBox = false,
				Size = new Vector2(300f, 80f)
			};
			ButtonLayout.Targets.Add(IdenBtn.GetComponent<RectTransform>());
		}
		if (!GamepadManager.GetList().Contains(PartyInventory.Ins.InvenLayout))
		{
			GamepadManager.Add(PartyInventory.Ins.InvenLayout);
		}
		GamepadManager.Add(ItemLayout);
		GamepadManager.Add(ButtonLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(PartyInventory.Ins.InvenLayout, IndexChange: true);
		}
	}

	private void OnEnable()
	{
		GamepadManager.inst.ItemSelectDel = MoveItem;
	}

	private void OnDisable()
	{
		if (ItemLayout != null)
		{
			GamepadManager.Remove(ItemLayout);
			GamepadManager.inst.ItemSelectDel = null;
		}
	}

	private void OnDestroy()
	{
		if (ItemLayout != null)
		{
			GamepadManager.Remove(ItemLayout);
		}
	}

	public void ESC()
	{
		if (base.InventoryItems[0] != null)
		{
			ToInventory(DestroyManager: false, NoSound: false);
		}
	}

	private void FixedUpdate()
	{
		if (Main.MainStore != null)
		{
			Gold.text = Main.MainStore.IdenfityGold.ToString();
		}
		if (Main.sMain != null)
		{
			Gold.text = Main.sMain.IdenfityGold.ToString();
		}
		if (base.InventoryItems[0] == null)
		{
			IdenBtn.interactable = false;
		}
		else
		{
			IdenBtn.interactable = true;
		}
	}

	private void MoveItem(ItemBase item)
	{
		InventoryManager myManager = item.MyManager;
		if (myManager is StoreIdentifyUI)
		{
			DelItem(item);
			PartyInventory.InvenM.AddNewItem(item);
		}
		else if (base.InventoryItems[0] == null)
		{
			AddNewItem(item);
			myManager.DelItem(item);
		}
		else
		{
			myManager.AddNewItem(base.InventoryItems[0]);
			DelItem(base.InventoryItems[0]);
			AddNewItem(item);
			myManager.DelItem(item);
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ButtonLayout);
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad)
		{
			if (ItemLayout != null)
			{
				ItemLayout.Targets = SlotTr;
			}
			if (ButtonLayout != null)
			{
				ButtonLayout.UseBox = !IdenBtn.interactable;
			}
		}
	}

	public void Enchant()
	{
		if (Main.MainStore != null)
		{
			if (PlayData.Gold < Main.MainStore.IdenfityGold)
			{
				ToolTipWindow.NewToolTip(IdenBtn.transform, ScriptLocalization.UI_Tooltip.NotEnoughGold, 350, Vector2.zero, Vector2.zero, Vector2.zero);
				return;
			}
			if (base.InventoryItems[0] != null)
			{
				PlayData.Gold -= Main.MainStore.IdenfityGold;
				if (base.InventoryItems[0] is Item_Equip)
				{
					(base.InventoryItems[0] as Item_Equip)._Isidentify = true;
				}
				else
				{
					PlayData.TSavedata.IdentifyItems.Add(base.InventoryItems[0].itemkey);
				}
				Main.MainStore.IdenfityGold += 100;
				MasterAudio.PlaySound("UseScroll");
				for (int i = 0; i < base.InventoryItems.Count; i++)
				{
					if (base.InventoryItems[i] != null && PartyInventory.InvenM.AddNewItem(base.InventoryItems[i]))
					{
						MasterAudio.PlaySound("SE_ItemAllGet");
						DelItem(i);
					}
				}
			}
		}
		if (!(Main.sMain != null))
		{
			return;
		}
		if (PlayData.Gold < Main.sMain.IdenfityGold)
		{
			ToolTipWindow.NewToolTip(IdenBtn.transform, ScriptLocalization.UI_Tooltip.NotEnoughGold, 350, Vector2.zero, Vector2.zero, Vector2.zero);
		}
		else
		{
			if (base.InventoryItems[0] == null)
			{
				return;
			}
			PlayData.Gold -= Main.sMain.IdenfityGold;
			if (base.InventoryItems[0] is Item_Equip)
			{
				(base.InventoryItems[0] as Item_Equip)._Isidentify = true;
			}
			else
			{
				PlayData.TSavedata.IdentifyItems.Add(base.InventoryItems[0].itemkey);
			}
			Main.sMain.IdenfityGold += 100;
			MasterAudio.PlaySound("UseScroll");
			for (int j = 0; j < base.InventoryItems.Count; j++)
			{
				if (base.InventoryItems[j] != null && PartyInventory.InvenM.AddNewItem(base.InventoryItems[j]))
				{
					MasterAudio.PlaySound("SE_ItemAllGet");
					DelItem(j);
				}
			}
		}
	}
}
