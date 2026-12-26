using System.Collections.Generic;
using System.Linq;
using Curse;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CampAnvilEvent : InventoryManager
{
	public Button CombineBtn;

	public TextMeshProUGUI CombineInfoText;

	public TextMeshProUGUI CombinePerText;

	public TextMeshProUGUI CombineCountText;

	private CampUI Main;

	private PadLayout ItemLayout;

	private PadLayout ButtonLayout;

	private PadLayout EquipLayout;

	private List<RectTransform> ItemTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < Align.transform.childCount; i++)
			{
				list.Add(Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> EquipTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < FieldSystem.instance.PartyWindow.Count; i++)
			{
				for (int num = FieldSystem.instance.PartyWindow[i].MyInven.Align.transform.childCount - 1; num >= 0; num--)
				{
					list.Add(FieldSystem.instance.PartyWindow[i].MyInven.Align.transform.GetChild(num).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public void Init(CampUI _Main)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		list.Add(null);
		CreateInven(list, IsUsePlusIcon: true);
		Main = _Main;
		FieldSystem.instance.ShareAllyWindowEquipOn();
		if (ItemLayout != null)
		{
			return;
		}
		ItemLayout = new PadLayout
		{
			ColumnNum = 2,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(ItemSlot),
			LayoutType = typeof(CampAnvilEvent),
			Size = new Vector2(115f, 115f)
		};
		ButtonLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(Button),
			LayoutType = typeof(CampAnvilEvent),
			UseBox = false
		};
		ButtonLayout.Targets.Add(CombineBtn.GetComponent<RectTransform>());
		int num = 0;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			num += item.Equip.Count;
		}
		EquipLayout = new PadLayout
		{
			ColumnNum = num,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(ItemSlot),
			LayoutType = typeof(CampAnvilEvent),
			Size = new Vector2(100f, 100f)
		};
		GamepadManager.Add(ItemLayout);
		GamepadManager.Add(ButtonLayout);
		GamepadManager.Add(EquipLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		GamepadManager.inst.ItemSelectDel = MoveItem;
	}

	private void OnDestroy()
	{
		GamepadManager.inst.ItemSelectDel = null;
	}

	public void ESC()
	{
		if (!GamepadManager.IsPad || GamepadManager.TypeExist(typeof(CampAnvilEvent)))
		{
			GamepadManager.Remove(ItemLayout);
			GamepadManager.Remove(ButtonLayout);
			GamepadManager.Remove(EquipLayout);
			Main.CampUIOn();
			if ((base.InventoryItems[0] != null || base.InventoryItems[1] != null) && !ToInventoryBool())
			{
				InventoryManager.Reward(base.InventoryItems);
			}
			FieldSystem.instance.ShareAllyWindowOff();
			Object.Destroy(base.gameObject);
		}
	}

	public void ChangeType()
	{
		for (int i = 0; i < base.InventoryItems.Count; i++)
		{
			if (base.InventoryItems[i] != null && PartyInventory.InvenM.AddNewItem(base.InventoryItems[i]))
			{
				MasterAudio.PlaySound("SE_ItemAllGet");
				DelItem(i);
			}
		}
		Misc.NullCheck(this);
	}

	public void MoveItem(ItemBase item)
	{
		if (OnDropSlot(item) || PlayData.TSavedata.AnvilCount <= 0 || (item.MyManager is CharEquipInven && item.UnChangeable))
		{
			return;
		}
		InventoryManager myManager = item.MyManager;
		new List<ItemBase>();
		if (myManager is CampAnvilEvent)
		{
			DelItem(item);
			PartyInventory.InvenM.AddNewItem(item);
			return;
		}
		if (base.InventoryItems[0] == null || base.InventoryItems[1] == null)
		{
			AddNewItem(item);
			myManager.DelItem(item);
		}
		else if (base.InventoryItems[0] != null && base.InventoryItems[1] != null)
		{
			PartyInventory.InvenM.AddNewItem(base.InventoryItems[0]);
			DelItem(base.InventoryItems[0]);
			AddNewItem(item);
			myManager.DelItem(item);
		}
		if (base.InventoryItems[0] != null && base.InventoryItems[1] != null)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ButtonLayout, IndexChange: true);
		}
	}

	private void Update()
	{
		if (PlayData.TSavedata.AnvilCount <= 0)
		{
			CombineBtn.interactable = false;
		}
		else
		{
			GamepadManager.inst.ItemSelectDel = MoveItem;
		}
		CombineCountText.text = string.Format(ScriptLocalization.UI_SmallUI_CampAnvil.RemainNum, PlayData.TSavedata.AnvilCount.ToString());
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		if (GamepadManager.IsLayoutMode)
		{
			if (ItemLayout != null)
			{
				ItemLayout.Targets = ItemTrs;
			}
			if (EquipLayout != null)
			{
				EquipLayout.Targets = EquipTrs;
			}
			ButtonLayout.UseBox = !CombineBtn.interactable;
		}
	}

	private void FixedUpdate()
	{
		if (base.InventoryItems[0] == null || base.InventoryItems[1] == null)
		{
			CombineActive(active: false);
			return;
		}
		ItemBase itemBase = base.InventoryItems[0];
		ItemBase itemBase2 = base.InventoryItems[1];
		bool flag = itemBase.itemkey == GDEItemKeys.Item_Consume_GoldenApple;
		bool flag2 = itemBase2.itemkey == GDEItemKeys.Item_Consume_GoldenApple;
		bool flag3 = itemBase.itemkey == GDEItemKeys.Item_Misc_Scrap_0 || itemBase.itemkey == GDEItemKeys.Item_Misc_Scrap_1;
		bool flag4 = itemBase2.itemkey == GDEItemKeys.Item_Misc_Scrap_0 || itemBase2.itemkey == GDEItemKeys.Item_Misc_Scrap_1;
		bool flag5 = itemBase is Item_Passive;
		bool flag6 = itemBase2 is Item_Passive;
		if ((itemBase is Item_Equip && (itemBase as Item_Equip).Curse is Curse_powerfulCurse) || (itemBase2 is Item_Equip && (itemBase2 as Item_Equip).Curse is Curse_powerfulCurse))
		{
			CombineActive(active: false);
		}
		else if (flag && flag2)
		{
			CombineActive(active: false);
		}
		else if ((flag && flag4) || (flag2 && flag3))
		{
			CombineActive(active: false);
		}
		else if ((flag && flag6) || (flag2 && flag5))
		{
			CombineActive(active: false);
		}
		else if (flag5 != flag6)
		{
			CombineActive(active: false);
		}
		else if (flag5 && flag6)
		{
			CombineBtn.interactable = true;
			CombineInfoText.gameObject.SetActive(value: true);
			CombinePerText.gameObject.SetActive(value: true);
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Collections_ItemInfo.Relics, "FF24E3FF");
		}
		else
		{
			ShowCombinePer();
		}
	}

	public void CombineActive(bool active)
	{
		CombineInfoText.gameObject.SetActive(active);
		CombinePerText.gameObject.SetActive(active);
		CombineBtn.interactable = active;
	}

	public override bool OnDropSlot(ItemBase inputitem)
	{
		if ((base.InventoryItems[1] != null || base.InventoryItems[0] != null) && inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			return base.OnDropSlot(inputitem);
		}
		if (inputitem is Item_Equip || inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple || inputitem.itemkey == GDEItemKeys.Item_Misc_Scrap_0 || inputitem.itemkey == GDEItemKeys.Item_Misc_Scrap_1 || inputitem is Item_Passive)
		{
			if (inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple && (base.InventoryItems[1] != null || base.InventoryItems[0] != null))
			{
				return true;
			}
			return base.OnDropSlot(inputitem);
		}
		return true;
	}

	private void ShowCombinePer()
	{
		CombineInfoText.gameObject.SetActive(value: true);
		CombinePerText.gameObject.SetActive(value: true);
		CombineBtn.interactable = true;
		float num = 0f;
		int num2 = 0;
		num += (float)base.InventoryItems[0].ItemClassNum;
		num += (float)base.InventoryItems[1].ItemClassNum;
		if (base.InventoryItems.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Consume_GoldenApple) != null)
		{
			Item_Equip item_Equip = null;
			if (base.InventoryItems[0] is Item_Equip)
			{
				item_Equip = base.InventoryItems[0] as Item_Equip;
			}
			else
			{
				if (!(base.InventoryItems[1] is Item_Equip))
				{
					return;
				}
				item_Equip = base.InventoryItems[1] as Item_Equip;
			}
			num2 = 0;
			num2 = item_Equip.ItemClassNum;
			num2++;
			if (num2 >= 4)
			{
				num2 = 4;
			}
		}
		else
		{
			num += 1f;
			num2 = Mathf.CeilToInt(num / 2f);
		}
		switch (num2)
		{
		case 0:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per0, "FFFFFFFF");
			break;
		case 1:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per1, "74FF3EFF");
			break;
		case 2:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per2, "96B9FFFF");
			break;
		case 3:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per3, "FF24E3FF");
			break;
		case 4:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per4, "FFB900FF");
			break;
		case 5:
			CombinePerText.text = Misc.InputColor(ScriptLocalization.UI_Field_Object_Anvil.Per4, "FFB900FF");
			break;
		}
	}

	public void B1Fuc()
	{
		if (!CombineBtn.interactable || base.InventoryItems[0] == null || base.InventoryItems[1] == null)
		{
			return;
		}
		if (base.InventoryItems.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Consume_GoldenApple) != null)
		{
			Item_Equip item_Equip = null;
			if (base.InventoryItems[0] is Item_Equip)
			{
				item_Equip = base.InventoryItems[0] as Item_Equip;
			}
			else
			{
				if (!(base.InventoryItems[1] is Item_Equip))
				{
					return;
				}
				item_Equip = base.InventoryItems[1] as Item_Equip;
			}
			int num = 0;
			num = item_Equip.ItemClassNum;
			num++;
			if (num >= 4)
			{
				num = 4;
			}
			int num2 = 0;
			List<ItemBase> list = new List<ItemBase>();
			int num3 = ((!PlayData.TSavedata.CampAnvilPlus) ? 1 : 4);
			for (int num4 = 0; num4 < num3; num4++)
			{
				while (true)
				{
					string rewardkey = PlayData.GetEquipRandom(num);
					if (rewardkey == base.InventoryItems[0].itemkey || rewardkey == base.InventoryItems[1].itemkey || list.Any((ItemBase p) => p.itemkey == rewardkey))
					{
						num2++;
						if (num2 >= 50)
						{
							MasterAudio.PlaySound("Anvil");
							list.Add(ItemBase.GetItem(rewardkey));
							break;
						}
						continue;
					}
					MasterAudio.PlaySound("Anvil");
					list.Add(ItemBase.GetItem(rewardkey));
					break;
				}
			}
			if (num3 == 1)
			{
				InventoryManager.Reward(list);
			}
			else
			{
				UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(list);
			}
			DelItem(0);
			DelItem(1);
		}
		else if (base.InventoryItems[0] is Item_Passive && base.InventoryItems[1] is Item_Passive)
		{
			MasterAudio.PlaySound("Anvil");
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			DelItem(0);
			DelItem(1);
		}
		else
		{
			if (base.InventoryItems[0] is Item_Passive || base.InventoryItems[1] is Item_Passive)
			{
				return;
			}
			float num5 = 0f + (float)base.InventoryItems[0].ItemClassNum + (float)base.InventoryItems[1].ItemClassNum;
			int num6 = 0;
			num6 = Mathf.CeilToInt((num5 + 1f) / 2f);
			if (num6 >= 4)
			{
				num6 = 4;
			}
			int num7 = 0;
			List<ItemBase> list2 = new List<ItemBase>();
			int num8 = ((!PlayData.TSavedata.CampAnvilPlus) ? 1 : 4);
			for (int num9 = 0; num9 < num8; num9++)
			{
				while (true)
				{
					string rewardkey2 = PlayData.GetEquipRandom(num6);
					if (rewardkey2 == base.InventoryItems[0].itemkey || rewardkey2 == base.InventoryItems[1].itemkey || list2.Any((ItemBase p) => p.itemkey == rewardkey2))
					{
						num7++;
						if (num7 >= 50)
						{
							MasterAudio.PlaySound("Anvil");
							list2.Add(ItemBase.GetItem(rewardkey2));
							break;
						}
						continue;
					}
					MasterAudio.PlaySound("Anvil");
					list2.Add(ItemBase.GetItem(rewardkey2));
					break;
				}
			}
			if (num8 == 1)
			{
				InventoryManager.Reward(list2);
			}
			else
			{
				UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(list2);
			}
			DelItem(0);
			DelItem(1);
		}
		PlayData.TSavedata.AnvilCount--;
		if (PlayData.TSavedata.AnvilCount <= 0)
		{
			for (int num10 = 0; num10 < Align.transform.childCount; num10++)
			{
				Object.Destroy(Align.transform.GetChild(num10).gameObject);
			}
		}
	}
}
