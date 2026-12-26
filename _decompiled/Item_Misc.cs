using System;
using System.Xml.Serialization;
using GameDataEditor;

[Serializable]
public class Item_Misc : ItemBase
{
	[XmlIgnore]
	public GDEItem_MiscData Data;

	public override void IconAdd()
	{
		IconAddAddressable(Data.image_Path);
	}

	public override void InputInfo(string key)
	{
		Data = new GDEItem_MiscData(key);
		outInventory = Data.outinventory;
		maxstack = Data.MaxStack;
		if (Data.Itemclass == null)
		{
			ItemClassNum = 0;
			return;
		}
		if (Data.Itemclass.Key == GDEItemKeys.ItemClass_UnCommon)
		{
			ItemClassNum = 1;
		}
		if (Data.Itemclass.Key == GDEItemKeys.ItemClass_Rare)
		{
			ItemClassNum = 2;
		}
		if (Data.Itemclass.Key == GDEItemKeys.ItemClass_Unique)
		{
			ItemClassNum = 3;
		}
		if (Data.Itemclass.Key == GDEItemKeys.ItemClass_Legendary)
		{
			ItemClassNum = 4;
		}
	}

	public override string ToolTip()
	{
		return base.ToolTip() + "\n" + GetDescription + PriceTooltip(Price()) + UseRemoveString(OnlyRemove: true, "");
	}

	public override int Price()
	{
		return Data.Price;
	}
}
