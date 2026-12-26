using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using UnityEngine;

public class AllItemView : MonoBehaviour
{
	public InventoryManager myManager;

	private PadLayout inven;

	private List<RectTransform> Targets
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			ItemSlot[] componentsInChildren = myManager.Align.transform.GetComponentsInChildren<ItemSlot>();
			foreach (ItemSlot itemSlot in componentsInChildren)
			{
				list.Add(itemSlot.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private void Start()
	{
		inven = new PadLayout
		{
			ColumnNum = 20,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(ItemSlot),
			LayoutType = typeof(AllItemView)
		};
		inven.Targets = Targets;
		GamepadManager.inst.ItemSelectDel = MoveItemToInventory;
		GamepadManager.Add(inven, change: true);
	}

	private void OnDestroy()
	{
		GamepadManager.inst.ItemSelectDel = null;
		GamepadManager.Remove(inven);
	}

	private void Update()
	{
		if (Input.GetKeyDown(UIManager.GetKeyValue(GamepadManager.XBOX_X_KEY)) && GamepadManager.Get() == inven)
		{
			MoveItemToInventory(GamepadManager.GetTarget().GetComponent<ItemSlot>().Item.GetComponent<ItemObject>().Item);
		}
	}

	private void MoveItemToInventory(ItemBase item)
	{
		if (!(item.MyManager == myManager))
		{
			return;
		}
		if (PartyInventory.InvenM.InventoryItems.Count((ItemBase v) => v == null) <= 0)
		{
			if (item is Item_Equip)
			{
				(item as Item_Equip).PadClick();
			}
			else
			{
				EffectView.SimpleTextout(new Vector2(0f, 0f), ScriptLocalization.UI_Tooltip.InventoryFull, Localposition: true, 0.6f);
			}
		}
		else
		{
			PartyInventory.InvenM.AddNewItem(item);
			myManager.DelItem(item);
		}
	}
}
