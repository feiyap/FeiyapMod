using System;
using System.Xml.Serialization;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using Scrolls;

[Serializable]
public class Item_Scroll : ItemBase
{
	[XmlIgnore]
	public GDEItem_ScrollData Data;

	public bool Debug;

	public override bool IsIdentify
	{
		get
		{
			if (Debug)
			{
				return true;
			}
			if (PlayData.TSavedata.IdentifyItems.Find((string a) => a == Data.Key) != null)
			{
				return true;
			}
			return false;
		}
	}

	public override string GetDescription
	{
		get
		{
			if (IsIdentify)
			{
				return base.GetDescription;
			}
			return ScriptLocalization.System.Item_UnknownItemNotice;
		}
	}

	public override string GetName
	{
		get
		{
			if (IsIdentify)
			{
				return base.GetName;
			}
			return ScriptLocalization.System_Item.UnknownScroll;
		}
	}

	public override int Price()
	{
		return 150;
	}

	public override void InputInfo(string key)
	{
		consume = true;
		Data = new GDEItem_ScrollData(key);
		active_battle = false;
		active_field = true;
		maxstack = 9;
		ItemClassNum = 1;
	}

	public override string ToolTip()
	{
		return base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Scroll + "\n" + GetDescription + PriceTooltip(Price()) + UseRemoveString(OnlyRemove: false, ScriptLocalization.System_Item.UseItem);
	}

	public override bool Use()
	{
		new Scroll_UseDefult();
		Type type = ModManager.GetType("Scrolls.", Data.Key);
		if (type == null && !string.IsNullOrEmpty(Data.SubClassName))
		{
			type = ModManager.GetType("Curse.", Data.SubClassName);
		}
		if (type != null)
		{
			Scroll_UseDefult obj = (Scroll_UseDefult)Activator.CreateInstance(type);
			obj.MyItem = this;
			if (UIManager.inst.CharstatUI.activeInHierarchy)
			{
				UIManager.CharstatClose();
			}
			return obj.ScrollUse();
		}
		return true;
	}
}
