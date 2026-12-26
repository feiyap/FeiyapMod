using System;
using System.Xml.Serialization;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using Potions;

[Serializable]
public class Item_Potions : Item_SkillBase
{
	[XmlIgnore]
	public GDEItem_PotionsData Data;

	public bool Debug;

	public bool NotCount;

	public override bool IsIdentify => true;

	public override string GetDescription
	{
		get
		{
			if (IsIdentify)
			{
				return base.GetDescription;
			}
			return ScriptLocalization.System_Item.UnknownPotionNotice;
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
			return ScriptLocalization.System_Item.UnknownPotion;
		}
	}

	public override void IconAdd()
	{
		IconAddAddressable(Data.image_Path);
	}

	public override void InputInfo(string key)
	{
		consume = true;
		Data = new GDEItem_PotionsData(key);
		if (Data.BattleUse != null)
		{
			active_battle = true;
			SkillData = Data.BattleUse;
		}
		active_field = false;
		maxstack = 1;
		ItemClassNum = 1;
	}

	public override string ToolTip()
	{
		return base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Potion + "\n" + GetDescription + PriceTooltip(Price()) + UseRemoveString(OnlyRemove: false, ScriptLocalization.System_Item.UseItem);
	}

	public override bool Use()
	{
		UseitemBase useitemBase = new Potion_Idenfify();
		Type type = ModManager.GetType("Potions.", Data.Key);
		if (type != null)
		{
			useitemBase = (UseitemBase)Activator.CreateInstance(type);
		}
		useitemBase.MyItem = this;
		FieldSystem.instance.UseItem(useitemBase);
		return false;
	}

	public override int Price()
	{
		return 350;
	}
}
