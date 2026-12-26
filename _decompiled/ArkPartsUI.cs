using UnityEngine;

public class ArkPartsUI : UI
{
	private PadLayout InvenLayout;

	public ArkPartsInven Inven;

	public override void Start()
	{
		base.Start();
		Inven.SlotClear();
		Inven.CreateInven(PlayData.TSavedata.Passive_Itembase);
		Inven.ItemUpdateFromInven();
		UIManager.inst.ArkPartsOn = true;
		if (InvenLayout == null)
		{
			InvenLayout = new PadLayout
			{
				ColumnNum = 8,
				Index = GamepadManager.LayoutMax,
				Size = new Vector2(80f, 80f),
				LayoutType = typeof(ArkPartsUI),
				TargetType = typeof(ItemSlot)
			};
			for (int i = 0; i < Inven.Align.transform.childCount; i++)
			{
				InvenLayout.Targets.Add(Inven.Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			GamepadManager.Add(InvenLayout);
			GamepadManager.inst.ItemSelectDel = MoveItem;
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(PartyInventory.Ins.InvenLayout);
			}
		}
	}

	public void MoveItem(ItemBase item)
	{
		if (!(item is Item_Passive))
		{
			return;
		}
		PartyInventory.Ins.PassiveLayoutUpdate = true;
		if (GamepadManager.Get() == InvenLayout)
		{
			if ((item as Item_Passive).Unchangeable)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < PartyInventory.InvenM.InventoryItems.Count; i++)
			{
				if (PartyInventory.InvenM.InventoryItems[i] == null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				PartyInventory.InvenM.AddNewItem(item);
				Inven.DelItem(item);
			}
			return;
		}
		bool flag2 = false;
		for (int j = 0; j < Inven.InventoryItems.Count; j++)
		{
			if (Inven.InventoryItems[j] == null)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			Inven.AddNewItem(item);
			PartyInventory.InvenM.DelItem(item);
			return;
		}
		int num = -1;
		for (int k = 0; k < Inven.InventoryItems.Count; k++)
		{
			if (!(Inven.InventoryItems[k] as Item_Passive).UnChangeable)
			{
				num = k;
				break;
			}
		}
		if (num != -1)
		{
			PartyInventory.InvenM.DelItem(item);
			PartyInventory.InvenM.AddNewItem(Inven.InventoryItems[num]);
			Inven.DelItem(Inven.InventoryItems[num]);
			Inven.AddNewItem(item);
		}
	}

	public override void Delete()
	{
		UIManager.inst.ArkPartsOn = false;
		GamepadManager.inst.ItemSelectDel = null;
		GamepadManager.Remove(InvenLayout);
		GamepadManager.IsLayoutMode = false;
		GamepadManager.PadBoxDelete();
		base.Delete();
	}
}
