using System;
using System.Linq;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using PItem;

[Serializable]
public class Item_Consume : Item_SkillBase
{
	public GDEItem_ConsumeData Data;

	public override string GetDescription
	{
		get
		{
			UseitemBase useitemBase = new UseitemBase();
			if (Data.FieldUse != "")
			{
				Type type = ModManager.GetType("UseItem.", Data.FieldUse);
				if (type != null)
				{
					useitemBase = (UseitemBase)Activator.CreateInstance(type);
					useitemBase.MyItem = this;
				}
			}
			if (useitemBase != null)
			{
				return useitemBase.DescExtended(base.GetDescription);
			}
			return base.GetDescription;
		}
	}

	public override void IconAdd()
	{
		IconAddAddressable(Data.image_Path);
	}

	public override void InputInfo(string key)
	{
		consume = true;
		Data = new GDEItem_ConsumeData(key);
		active_battle = Data.active_battle;
		active_field = Data.active_field;
		SkillData = Data.BattleUse;
		maxstack = Data.Stack;
		if (Data.itemClass.Key == GDEItemKeys.ItemClass_UnCommon)
		{
			ItemClassNum = 1;
		}
		if (Data.itemClass.Key == GDEItemKeys.ItemClass_Rare)
		{
			ItemClassNum = 2;
		}
		if (Data.itemClass.Key == GDEItemKeys.ItemClass_Unique)
		{
			ItemClassNum = 3;
		}
		if (Data.itemClass.Key == GDEItemKeys.ItemClass_Legendary)
		{
			ItemClassNum = 4;
		}
	}

	public override string ToolTip()
	{
		string text = "";
		bool flag = true;
		if (!active_battle || !active_field)
		{
			if (active_battle)
			{
				text = "\n" + ScriptLocalization.System_Item.UseBattle;
				if (BattleSystem.instance == null)
				{
					text = Misc.InputColor(text, "FF0000FF");
					flag = false;
				}
			}
			else if (active_field && (!PortableLunchBox.FoodList.Contains(itemkey) || PlayData.TSavedata == null || PlayData.TSavedata.Passive_Itembase == null || !PlayData.TSavedata.Passive_Itembase.Any((ItemBase i) => i != null && i.itemkey == "PortableLunchBox")))
			{
				text = "\n" + ScriptLocalization.System_Item.UseField;
				if (BattleSystem.instance != null)
				{
					text = Misc.InputColor(text, "FF0000FF");
					flag = false;
				}
			}
		}
		return base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Consume + text + "\n" + GetDescription + PriceTooltip(Price()) + UseRemoveString(!flag, ScriptLocalization.System_Item.UseItem);
	}

	public override bool Use()
	{
		UseitemBase useitemBase = new UseitemBase();
		if (Data.FieldUse != "")
		{
			Type type = ModManager.GetType("UseItem.", Data.FieldUse);
			if (type != null)
			{
				useitemBase = (UseitemBase)Activator.CreateInstance(type);
				useitemBase.MyItem = this;
			}
			if (Data.Target.Key == "null" || Data.Target == null)
			{
				return useitemBase.Use();
			}
			if (Data.Target.Key == GDEItemKeys.s_targettype_ally || Data.Target.Key == GDEItemKeys.s_targettype_deathally)
			{
				FieldSystem.instance.UseItem(useitemBase);
				return false;
			}
			if (Data.Target.Key == GDEItemKeys.s_targettype_teleport)
			{
				FieldSystem.instance.UseItemfieldTarget(useitemBase);
				return false;
			}
		}
		return true;
	}

	public override int Price()
	{
		return Data.Price;
	}
}
