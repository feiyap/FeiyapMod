using System;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;

[Serializable]
public class Item_Active : Item_SkillBase
{
	public GDEItem_ActiveData Data;

	public int ChargeMax;

	public int _ChargeNow;

	public int ChargeLeftBattle;

	public bool IsCharge;

	public UseitemBase UseClass = new UseitemBase();

	public int ChargeNow
	{
		get
		{
			return _ChargeNow;
		}
		set
		{
			if (ChargeMax < value)
			{
				_ChargeNow = ChargeMax;
			}
			else
			{
				_ChargeNow = value;
			}
		}
	}

	public override string GetDescription
	{
		get
		{
			if (UseClass != null)
			{
				return UseClass.DescExtended(base.GetDescription);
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
		Data = new GDEItem_ActiveData(key);
		active_battle = Data.active_battle;
		active_field = Data.active_field;
		SkillData = Data.BattleUse;
		if (Data.Charge != 0)
		{
			IsCharge = true;
			ChargeMax = Data.Charge;
			ChargeNow = ChargeMax;
			ChargeLeftBattle = Data.ChargeBattleNum;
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
		if (Data.FieldUse != "")
		{
			Type type = ModManager.GetType("AItem.", Data.FieldUse);
			if (type != null)
			{
				UseClass = (UseitemBase)Activator.CreateInstance(type);
				UseClass.MyItem = this;
			}
		}
	}

	public override bool Use()
	{
		if (BattleSystem.instance != null)
		{
			return false;
		}
		if (Data.Special)
		{
			if (UseClass != null)
			{
				if (Data.Target.Key == "null" || Data.Target == null)
				{
					UseClass.Use();
					return true;
				}
				if (Data.Target.Key == GDEItemKeys.s_targettype_ally || Data.Target.Key == GDEItemKeys.s_targettype_deathally)
				{
					FieldSystem.instance.UseItem(UseClass);
					return false;
				}
				if (Data.Target.Key == GDEItemKeys.s_targettype_teleport)
				{
					FieldSystem.instance.UseItemfieldTarget(UseClass);
					return false;
				}
			}
		}
		else
		{
			if (PartyInventory.Ins.ActiveInven.InventoryItems[0] == null)
			{
				PartyInventory.Ins.ActiveInven.InventoryItems[0] = this;
				MyManager.DelItem(this);
				PartyInventory.Ins.ActiveInven.ActiveChargeImageOn();
				PartyInventory.Ins.ActiveInven.ItemUpdateFromInven();
				MyManager.ItemUpdateFromInven();
			}
			if (!SaveManager.NowData.unlockList.FoundActive.Contains(itemkey))
			{
				SaveManager.NowData.unlockList.FoundActive.Add(itemkey);
			}
		}
		return true;
	}

	public override string ToolTip()
	{
		string text = "\n";
		bool flag = true;
		if (!Data.Special)
		{
			if (MyManager == PartyInventory.InvenM)
			{
				text = "\n" + ScriptLocalization.System_Item.UseActiveItemEquip + "\n";
				text = Misc.InputColor(text, "FF0000FF");
				if (BattleSystem.instance == null)
				{
					flag = false;
				}
			}
		}
		else if (!active_battle || !active_field)
		{
			if (active_battle)
			{
				text = "\n" + ScriptLocalization.System_Item.UseBattle + "\n";
				if (BattleSystem.instance == null)
				{
					text = Misc.InputColor(text, "FF0000FF");
					flag = false;
				}
			}
			else if (active_field)
			{
				text = "\n" + ScriptLocalization.System_Item.UseField + "\n";
				if (BattleSystem.instance != null)
				{
					text = Misc.InputColor(text, "FF0000FF");
					flag = false;
				}
			}
		}
		string text2 = "";
		if (IsCharge)
		{
			if (!Data.Special)
			{
				text2 = "\n " + string.Format(ScriptLocalization.System_Item.ChargeMax, ChargeMax);
				if (MyManager is ActiveInventory)
				{
					if (ChargeMax != ChargeNow)
					{
						text2 = text2 + "\n " + string.Format(ScriptLocalization.System_Item.ChargeBattleLeft, ChargeLeftBattle);
					}
				}
				else
				{
					text2 = text2 + "\n " + string.Format(ScriptLocalization.System_Item.ChargeInfo, Data.ChargeBattleNum);
				}
			}
			else if (Data.Special)
			{
				text2 = "\n " + string.Format(ScriptLocalization.System_Item.Charge, ChargeNow);
			}
			if (ChargeNow == 0)
			{
				flag = false;
			}
		}
		text2 = Misc.InputColor(text2, "97D8FFFF");
		if (Data.Special)
		{
			return base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Active + text + GetDescription + text2 + UseRemoveString(!flag, ScriptLocalization.System_Item.UseItem);
		}
		return base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Active + text + GetDescription + text2 + PriceTooltip(Price()) + UseRemoveString(!flag, ScriptLocalization.System_Item.Equip_On);
	}

	public override int Price()
	{
		if (Store)
		{
			return PlayData.TSavedata.StorePassiveBuyNum * 150 + 1000;
		}
		return 1000;
	}
}
