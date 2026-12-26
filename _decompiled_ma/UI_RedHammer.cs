using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_RedHammer : ScrollUIBase, ITEM_USE
{
	public InventoryManager Inven;

	public List<InventoryManager> Equip = new List<InventoryManager>();

	public ItemBase UseItem;

	private List<RectTransform> Target1
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < Equip[0].Align.transform.childCount; i++)
			{
				list.Add(Equip[0].Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			for (int j = 0; j < Equip[1].Align.transform.childCount; j++)
			{
				list.Add(Equip[1].Align.transform.GetChild(j).GetComponent<RectTransform>());
			}
			for (int k = 0; k < Equip[2].Align.transform.childCount; k++)
			{
				list.Add(Equip[2].Align.transform.GetChild(k).GetComponent<RectTransform>());
			}
			for (int l = 0; l < Equip[3].Align.transform.childCount; l++)
			{
				list.Add(Equip[3].Align.transform.GetChild(l).GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private new void Start()
	{
		UIManager.CharstatClose();
		Inven.CreateInven(PlayData.TSavedata.Inventory);
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			Equip[i].CreateInven(PlayData.TSavedata.Party[i].Equip);
		}
		if (Layouts.Count == 0)
		{
			int layoutMax = GamepadManager.LayoutMax;
			InvenLayout = new PadLayout
			{
				ColumnNum = 9,
				Index = layoutMax++,
				Size = new Vector2(80f, 80f),
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(UI_RedHammer),
				CanChangeLayoutPrev = false
			};
			for (int j = 0; j < Inven.Align.transform.childCount; j++)
			{
				InvenLayout.Targets.Add(Inven.Align.transform.GetChild(j).GetComponent<RectTransform>());
			}
			EquipLayout = new PadLayout
			{
				ColumnNum = 4,
				Index = layoutMax++,
				Size = new Vector2(80f, 80f),
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(UI_RedHammer)
			};
			ButtonLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = layoutMax++,
				TargetType = typeof(Button),
				LayoutType = typeof(UI_RedHammer),
				UseBox = false,
				CanChangeLayoutNext = false
			};
			ButtonLayout.Targets.Add(CancelButton);
			Layouts.Add(ButtonLayout);
			Layouts.Add(EquipLayout);
			Layouts.Add(InvenLayout);
			GamepadManager.Add(ButtonLayout);
			GamepadManager.Add(EquipLayout);
			GamepadManager.Add(InvenLayout);
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
				UIManager.inst.StartCoroutine(Co_Delay());
			}
		}
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(0.25f);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(InvenLayout, IndexChange: true);
	}

	private void Update()
	{
		if (Layouts.Count > 0)
		{
			EquipLayout.Targets = Target1;
		}
	}

	public override void SelfDestroy()
	{
		GamepadManager.Remove(Layouts);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.IsLayoutMode = false;
		PartyInventory.InvenM.ItemUpdateFromInven();
		base.SelfDestroy();
	}

	public void ItemUse(ItemObject select)
	{
		if (!(select.Item is Item_Equip))
		{
			return;
		}
		new SelectEquip().SelectEquipWindow(3, (select.Item as Item_Equip).ItemClassNum);
		Inven.DelItem(select.Item);
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			Equip[i].DelItem(select.Item);
		}
		UseItem.MyManager.DelItem(UseItem, 1);
		PartyInventory.InvenM.ItemUpdateFromInven();
		if (FieldSystem.instance != null)
		{
			foreach (AllyWindow item in FieldSystem.instance.PartyWindow)
			{
				item.EquipUpdate();
			}
		}
		SelfDestroy();
	}
}
