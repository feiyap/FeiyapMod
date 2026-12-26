using System;
using System.Xml.Serialization;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

[Serializable]
public class Item_Passive : ItemBase
{
	[XmlIgnore]
	public GDEItem_PassiveData MyData;

	[XmlIgnore]
	public PassiveBase ItemScript = new PassiveBase();

	public bool Unchangeable;

	public bool IsUseStack;

	public bool HideStackNum;

	private bool _Deactivateinbattle;

	private bool _Deactivateinfield;

	public int UseStackNum;

	public bool Deactivateinbattle
	{
		get
		{
			return _Deactivateinbattle;
		}
		set
		{
			_Deactivateinbattle = value;
		}
	}

	public bool Deactivateinfield { get; set; }

	public override void IconAdd()
	{
		IconAddAddressable(MyData.image_Path);
	}

	public override void InputInfo(string key)
	{
		MyData = new GDEItem_PassiveData(key);
		Type type = ModManager.GetType("PItem.", MyData.passive_script);
		if (type != null)
		{
			ItemScript = (PassiveBase)Activator.CreateInstance(type);
			if (ItemScript is PassiveItemBase)
			{
				(ItemScript as PassiveItemBase).MyItem = this;
			}
			ItemScript.Init();
		}
		ItemClassNum = 3;
		if (MyData.Unchangeable)
		{
			Unchangeable = true;
		}
	}

	public override string ToolTip()
	{
		string text = base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Passive + "\n";
		if (Unchangeable)
		{
			text = text + ScriptLocalization.UI_Tooltip.PassiveItem_Unchangeable + "\n";
		}
		string text2 = "";
		if (GetDescription != "")
		{
			text2 += ItemScript.DescExtended(GetDescription);
		}
		text2 += PriceTooltip(Price());
		if (UIManager.inst.ArkPartsOn)
		{
			string text3 = (GamepadManager.IsPad ? "\n<sprite name=XBOX_A_KEY> " : "\n<sprite name=MOUSE_RIGHT> ");
			string text4 = ((MyManager is ArkPartsInven) ? ScriptLocalization.System_Item.Equip_Off : ScriptLocalization.System_Item.Equip_On);
			text2 = text2 + text3 + text4;
		}
		return text + text2 + UseRemoveString(OnlyRemove: true, "");
	}

	public override int Price()
	{
		if (Store)
		{
			return PlayData.TSavedata.StorePassiveBuyNum * 150 + 900;
		}
		return 900;
	}

	public void RightClick()
	{
		if (!UIManager.inst.ArkPartsOn || base.UnChangeable)
		{
			return;
		}
		if (MyManager is ArkPartsInven)
		{
			bool flag = false;
			for (int i = 0; i < PartyInventory.InvenM.InventoryItems.Count; i++)
			{
				if (PartyInventory.InvenM.InventoryItems[i] == null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			MyManager.DelItem(this);
			PartyInventory.InvenM.AddNewItem(this);
		}
		else if (MyManager == PartyInventory.InvenM)
		{
			ArkPartsUI arkPartsUI = UnityEngine.Object.FindObjectOfType<ArkPartsUI>();
			int num = 0;
			for (int j = 0; j < arkPartsUI.Inven.InventoryItems.Count; j++)
			{
				if (arkPartsUI.Inven.InventoryItems[j] == null)
				{
					num = j;
					break;
				}
			}
			if (arkPartsUI.Inven.InventoryItems[num] != null)
			{
				while (arkPartsUI.Inven.InventoryItems[num].UnChangeable)
				{
					num++;
					if (num >= arkPartsUI.Inven.InventoryItems.Count)
					{
						return;
					}
				}
			}
			PartyInventory.InvenM.DelItem(this);
			if (arkPartsUI.Inven.InventoryItems[num] != null)
			{
				PartyInventory.InvenM.AddNewItem(arkPartsUI.Inven.InventoryItems[num]);
			}
			arkPartsUI.Inven.AddNewItem(num, this);
		}
		PartyInventory.Ins.PassiveLayoutUpdate = true;
	}
}
