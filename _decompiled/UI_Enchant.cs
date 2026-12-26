using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using Scrolls;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Enchant : ScrollUIBase, ITEM_USE
{
	public InventoryManager Inven;

	public List<InventoryManager> Equip = new List<InventoryManager>();

	public ItemBase UseItem;

	public TextMeshProUGUI Text;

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
		Inven.CreateInven(PlayData.TSavedata.Inventory);
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			Equip[i].CreateInven(PlayData.TSavedata.Party[i].Equip);
		}
		if (PlayData.TSavedata.IdentifyItems.Find((string a) => a == GDEItemKeys.Item_Scroll_Scroll_Enchant) == null)
		{
			Text.text = "?????";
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
				LayoutType = typeof(UI_Enchant),
				CanChangeLayoutPrev = false
			};
			for (int num = 0; num < Inven.Align.transform.childCount; num++)
			{
				InvenLayout.Targets.Add(Inven.Align.transform.GetChild(num).GetComponent<RectTransform>());
			}
			EquipLayout = new PadLayout
			{
				ColumnNum = 4,
				Index = layoutMax++,
				Size = new Vector2(80f, 80f),
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(UI_Enchant)
			};
			ButtonLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = layoutMax++,
				TargetType = typeof(Button),
				LayoutType = typeof(UI_Enchant),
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

	public void ItemUse(ItemObject select)
	{
		if (select.Item is Item_Equip)
		{
			if ((select.Item as Item_Equip).Enchant != null && (select.Item as Item_Equip).Enchant.CurseEnchant)
			{
				return;
			}
			ItemEnchant.RandomEnchant(select.Item as Item_Equip, (select.Item as Item_Equip).Enchant.Key, GoodEnchaents: false, Identify: true);
		}
		MasterAudio.PlaySound("Enchent");
		SelfDestroy();
		UseItem.MyManager.DelItem(UseItem, 1);
		(UseItem as Item_Scroll).Debug = true;
		Scroll_UseDefult.ScrollUseEffect(UseItem.GetName, UseItem.itemkey);
		if (!(FieldSystem.instance != null))
		{
			return;
		}
		foreach (AllyWindow item in FieldSystem.instance.PartyWindow)
		{
			item.EquipUpdate();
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
}
