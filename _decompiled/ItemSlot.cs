using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	public InventoryManager MyManager;

	public GameObject DisableObj;

	public int Number;

	public Image SlotImage;

	public Image BarImage;

	public Sprite EmptySprite;

	public Sprite PlusSprite;

	public Sprite[] ItemClass;

	public Sprite[] ItemBar;

	public Sprite ActiveNormal;

	public Sprite ActiveOver;

	public Sprite ActiveClick;

	public bool UseSlotPlusIcon;

	public GameObject Item
	{
		get
		{
			if (base.transform.childCount > 0)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					if (base.transform.GetChild(i).GetComponent<ItemObject>() != null)
					{
						return base.transform.GetChild(i).gameObject;
					}
				}
			}
			return null;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (MyManager != null && MyManager.InventoryItems != null && MyManager.InventoryItems.Count > 0)
		{
			if (!MyManager.IsActive && Number < MyManager.InventoryItems.Count && MyManager.InventoryItems[Number] != null)
			{
				SlotImage.sprite = ItemClass[MyManager.InventoryItems[Number].ItemClassNum];
				SetActiveIfDifferent(BarImage.gameObject, targetState: true);
				BarImage.sprite = ItemBar[MyManager.InventoryItems[Number].ItemClassNum];
			}
			else
			{
				SlotImage.sprite = (UseSlotPlusIcon ? PlusSprite : EmptySprite);
				SetActiveIfDifferent(BarImage.gameObject, targetState: false);
			}
		}
		bool targetState = MyManager != null && MyManager is CharEquipInven && ItemObject.itemBeingDragged != null && ItemObject.itemBeingDragged.DragItemData != null && ((MyManager.InventoryItems[Number] != null && MyManager.FindItem(ItemObject.itemBeingDragged.DragItemData.Item.itemkey) != 0 && MyManager.InventoryItems[Number].itemkey != ItemObject.itemBeingDragged.DragItemData.Item.itemkey) || (MyManager.InventoryItems[Number] == null && MyManager.FindItem(ItemObject.itemBeingDragged.DragItemData.Item.itemkey) != 0));
		SetActiveIfDifferent(DisableObj, targetState);
	}

	private void SetActiveIfDifferent(GameObject obj, bool targetState)
	{
		if (obj.activeInHierarchy != targetState)
		{
			obj.SetActive(targetState);
		}
	}

	public ItemObject GetItem()
	{
		if (Item != null)
		{
			return Item.GetComponent<ItemObject>();
		}
		return null;
	}

	public bool ItemInput(ItemBase item)
	{
		if (MyManager == PartyInventory.InvenM && item.OutInventory)
		{
			MyManager.AddNewItem(item);
			return true;
		}
		MyManager.AddNewItem(Number, item);
		return false;
	}

	public void ItemDel()
	{
		MyManager.DelItem(Number);
	}

	public void OnDrop(PointerEventData eventData)
	{
		if (MyManager.ItemView)
		{
			return;
		}
		if (!Item)
		{
			try
			{
				if (MyManager.OnDropSlot(ItemObject.itemBeingDragged.DragItemData.Item))
				{
					return;
				}
			}
			catch
			{
				return;
			}
			ItemInput(ItemObject.itemBeingDragged.DragItemData.Item);
			Object.Destroy(ItemObject.itemBeingDragged.DragObject);
			ItemObject.itemBeingDragged = null;
		}
		if (UIManager.inst.CharstatUI.activeInHierarchy)
		{
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().UpdateCharEquip();
		}
	}

	public void SwapItem(ItemObject swapItem)
	{
		if (MyManager.FullStackItemAdd(ItemObject.itemBeingDragged.DragItemData.Item))
		{
			Object.Destroy(swapItem.gameObject);
			Object.Destroy(ItemObject.itemBeingDragged.DragObject);
			return;
		}
		ItemBase item = swapItem.Item;
		if (!swapItem.MySlot.ItemInput(ItemObject.itemBeingDragged.DragItemData.Item))
		{
			ItemObject.itemBeingDragged.DragSlotData.ItemInput(item);
			Object.Destroy(swapItem.gameObject);
		}
		Object.Destroy(ItemObject.itemBeingDragged.DragObject);
	}

	public void OnPointerEnter()
	{
		if (base.enabled)
		{
			if (Item != null)
			{
				ToolTipWindow.itemTooltip(base.transform, Item.GetComponent<ItemObject>().Item);
			}
			if (Item != null && MyManager is ActiveInventory)
			{
				SlotImage.sprite = ActiveOver;
				GetComponent<RectTransform>().localScale = new Vector3(1.1f, 1.1f, 1.1f);
			}
		}
	}

	public void OnPointerExit()
	{
		if (base.enabled)
		{
			ToolTipWindow.ToolTipDestroy();
			if (Item != null && MyManager is ActiveInventory)
			{
				SlotImage.sprite = ActiveNormal;
				GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}

	public void OnPointerDown()
	{
		if (base.enabled)
		{
			if (Item != null && MyManager is ActiveInventory)
			{
				SlotImage.sprite = ActiveClick;
				GetComponent<RectTransform>().localScale = new Vector3(0.9f, 0.9f, 0.9f);
			}
			if (GamepadManager.ItemMoveOn && (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_Y_KEY)))
			{
				OnDrop(null);
				GamepadManager.ItemMoveOn = false;
				GamepadManager.ItemMoveEnd();
			}
		}
	}
}
