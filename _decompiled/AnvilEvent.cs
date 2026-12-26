using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnvilEvent : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private AnvilObject Main;

	public int Price;

	public Button CombineBtn;

	public Button ConvertBtn;

	public TextMeshProUGUI ConvertText;

	public TextMeshProUGUI CombineInfoText;

	public TextMeshProUGUI CombinePerText;

	public TextMeshProUGUI FirstUseText;

	public TextMeshProUGUI GoldText;

	public Image DiscountImage;

	public bool IsCombine;

	public bool IsConvert;

	public InventoryManager Inven;

	public void Init(EventObject Evo, AnvilObject MainAnvil)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		list.Add(null);
		CreateInven(list);
		Main = MainAnvil;
		Eventobj = Evo;
		List<ButtonData> list2 = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Anvil.Comb;
		buttonData.NoDelete = true;
		buttonData.ToolTipstring = ScriptLocalization.UI_Field_Object_Anvil.Comb_Desc;
		buttonData.call = delegate
		{
			B1Fuc();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object_Anvil.Convert;
		buttonData2.NoDelete = true;
		buttonData2.ToolTipstring = ScriptLocalization.UI_Field_Object_Anvil.Convert_Desc;
		buttonData2.call = delegate
		{
			B2Fuc();
		};
		ButtonData buttonData3 = new ButtonData();
		buttonData3.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData3.call = delegate
		{
			ESC();
		};
		list2.Add(buttonData);
		list2.Add(buttonData2);
		list2.Add(buttonData3);
		ButtonsUI.Init(list2);
		Inven.CreateInven(PartyInventory.InvenM.InventoryItems);
		Inven.InventoryItems = PartyInventory.InvenM.InventoryItems;
		FieldSystem.instance.ShareAllyWindowEquipOn();
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		if ((base.InventoryItems[0] != null || base.InventoryItems[1] != null) && !ToInventoryBool())
		{
			InventoryManager.Reward(base.InventoryItems);
		}
		FieldSystem.instance.ShareAllyWindowOff();
		Object.Destroy(base.gameObject);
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

	private void FixedUpdate()
	{
		if (Main.NotSale)
		{
			FirstUseText.gameObject.SetActive(value: false);
			DiscountImage.gameObject.SetActive(value: false);
			ConvertText.alignment = TextAlignmentOptions.Center;
		}
		if (base.InventoryItems.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Consume_GoldenApple) != null)
		{
			ButtonsUI.Buttons[1].mybtn.interactable = false;
			ButtonsUI.Buttons[1].Text.text = ScriptLocalization.UI_Field_Object_Anvil.Convert;
		}
		else if (base.InventoryItems[0] != null && base.InventoryItems[1] == null)
		{
			IsRedice(base.InventoryItems[0]);
			CombineInfoText.gameObject.SetActive(value: false);
			CombinePerText.gameObject.SetActive(value: false);
		}
		else if (base.InventoryItems[1] != null && base.InventoryItems[0] == null)
		{
			IsRedice(base.InventoryItems[1]);
			CombineInfoText.gameObject.SetActive(value: false);
			CombinePerText.gameObject.SetActive(value: false);
		}
		else
		{
			ButtonsUI.Buttons[1].mybtn.interactable = false;
			ButtonsUI.Buttons[1].Text.text = ScriptLocalization.UI_Field_Object_Anvil.Convert;
		}
		ButtonsUI.Buttons[0].mybtn.interactable = false;
		if (base.InventoryItems[0] != null && base.InventoryItems[1] != null)
		{
			ShowCombinePer();
			if (base.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_GoldenApple && base.InventoryItems[1].itemkey == GDEItemKeys.Item_Consume_GoldenApple)
			{
				ButtonsUI.Buttons[0].mybtn.interactable = false;
				CombineBtn.interactable = false;
			}
			else
			{
				ButtonsUI.Buttons[0].mybtn.interactable = true;
				CombineBtn.interactable = true;
			}
		}
		if (base.InventoryItems[0] != null && base.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			ConvertBtn.interactable = false;
		}
	}

	public void B2Fuc()
	{
		ItemBase itemBase = null;
		if (base.InventoryItems[0] != null && base.InventoryItems[1] == null)
		{
			itemBase = base.InventoryItems[0];
		}
		else if (base.InventoryItems[1] != null && base.InventoryItems[0] == null)
		{
			itemBase = base.InventoryItems[1];
		}
		if (itemBase == null)
		{
			return;
		}
		if (itemBase is Item_Passive)
		{
			InventoryManager.Reward(GDEItemKeys.Reward_GetArkPart);
		}
		else if (itemBase is Item_Equip)
		{
			int num = 0;
			while (true)
			{
				string equipRandom = PlayData.GetEquipRandom(itemBase.ItemClassNum);
				if (itemBase.itemkey != equipRandom)
				{
					InventoryManager.Reward(ItemBase.GetItem(equipRandom));
					break;
				}
				num++;
				if (num >= 50)
				{
					InventoryManager.Reward(ItemBase.GetItem(equipRandom));
					break;
				}
			}
		}
		Main.NotSale = true;
		MasterAudio.PlaySound("Anvil");
		PlayData.Gold -= Price;
		Eventobj.ChainUse();
		if (base.InventoryItems[0] != null && base.InventoryItems[1] == null)
		{
			DelItem(0);
		}
		else if (base.InventoryItems[1] != null && base.InventoryItems[0] == null)
		{
			DelItem(1);
		}
		AfterFirstConvert();
	}

	public void AfterFirstConvert()
	{
		DiscountImage.gameObject.SetActive(value: false);
		FirstUseText.gameObject.SetActive(value: false);
		ConvertText.alignment = TextAlignmentOptions.Center;
		ConvertBtn.interactable = false;
	}

	public void IsRedice(ItemBase inputitem)
	{
		Price = 10000;
		if (inputitem is Item_Equip)
		{
			switch (inputitem.ItemClassNum)
			{
			case 0:
				Price = 250;
				break;
			case 1:
				Price = 350;
				break;
			case 2:
				Price = 400;
				break;
			case 3:
				Price = 800;
				break;
			case 4:
				Price = 2000;
				break;
			}
		}
		else if (inputitem is Item_Passive)
		{
			Price = 1000;
		}
		else if (inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			Price = 0;
		}
		if (Price != 10000)
		{
			if (Main.NotSale)
			{
				ButtonsUI.Buttons[1].Text.text = ScriptLocalization.UI_Field_Object_Anvil.Convert + " (" + Price + ScriptLocalization.System.Gold + ")";
				GoldText.text = Price.ToString();
			}
			else
			{
				Price /= 2;
				ButtonsUI.Buttons[1].Text.text = ScriptLocalization.UI_Field_Object_Anvil.Convert + " (" + Price + ScriptLocalization.System.Gold + ") " + ScriptLocalization.UI_Field_Object_Anvil.Sale;
				GoldText.text = Price.ToString();
			}
		}
		if (Price <= PlayData.Gold)
		{
			ButtonsUI.Buttons[1].mybtn.interactable = true;
			ConvertBtn.interactable = true;
		}
		else
		{
			ButtonsUI.Buttons[1].mybtn.interactable = false;
			ConvertBtn.interactable = false;
		}
	}

	public override bool OnDropSlot(ItemBase inputitem)
	{
		if ((base.InventoryItems[1] != null || base.InventoryItems[0] != null) && inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			return base.OnDropSlot(inputitem);
		}
		if (IsCombine && !IsConvert && (inputitem is Item_Equip || inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple))
		{
			if (inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple && (base.InventoryItems[1] != null || base.InventoryItems[0] != null))
			{
				return true;
			}
			return base.OnDropSlot(inputitem);
		}
		if (!IsCombine && IsConvert && (inputitem is Item_Equip || inputitem is Item_Passive || inputitem.itemkey == GDEItemKeys.Item_Consume_GoldenApple))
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
		int num = 0;
		switch (Mathf.CeilToInt((0f + (float)base.InventoryItems[0].ItemClassNum + (float)base.InventoryItems[1].ItemClassNum + 1f) / 2f))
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
		if (base.InventoryItems[0] == null || base.InventoryItems[1] == null)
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
			string equipRandom;
			do
			{
				equipRandom = PlayData.GetEquipRandom(num);
				if (equipRandom == base.InventoryItems[0].itemkey || equipRandom == base.InventoryItems[1].itemkey)
				{
					num2++;
					continue;
				}
				InventoryManager.Reward(ItemBase.GetItem(equipRandom));
				DelItem(0);
				DelItem(1);
				return;
			}
			while (num2 < 50);
			InventoryManager.Reward(ItemBase.GetItem(equipRandom));
			DelItem(0);
			DelItem(1);
			return;
		}
		float num3 = 0f;
		int num4 = 0;
		if (base.InventoryItems[0] is Item_Equip)
		{
			num3 += (float)base.InventoryItems[0].ItemClassNum;
		}
		else
		{
			num4 += 50;
		}
		if (base.InventoryItems[1] is Item_Equip)
		{
			num3 += (float)base.InventoryItems[1].ItemClassNum;
		}
		else
		{
			num4 += 50;
		}
		int num5 = 0;
		switch (num4)
		{
		case 0:
			num3 += 1f;
			num5 = Mathf.CeilToInt(num3 / 2f);
			break;
		case 50:
			num5 = (int)num3;
			break;
		}
		if (Misc.RandomPer(100, num4))
		{
			MasterAudio.PlaySound("Anvil");
			InventoryManager.Reward(GDEItemKeys.Reward_GetArkPart);
			DelItem(0);
			DelItem(1);
			return;
		}
		if (num5 >= 4)
		{
			num5 = 4;
		}
		int num6 = 0;
		string equipRandom2;
		do
		{
			equipRandom2 = PlayData.GetEquipRandom(num5);
			if (equipRandom2 == base.InventoryItems[0].itemkey || equipRandom2 == base.InventoryItems[1].itemkey)
			{
				num6++;
				continue;
			}
			MasterAudio.PlaySound("Anvil");
			InventoryManager.Reward(ItemBase.GetItem(equipRandom2));
			DelItem(0);
			DelItem(1);
			Eventobj.ChainUse();
			return;
		}
		while (num6 < 50);
		MasterAudio.PlaySound("Anvil");
		InventoryManager.Reward(ItemBase.GetItem(equipRandom2));
		DelItem(0);
		DelItem(1);
		Eventobj.ChainUse();
	}
}
