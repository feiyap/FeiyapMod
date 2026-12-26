using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using GameDataEditor;
using I2.Loc;
using PItem;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ItemBase
{
	[XmlIgnore]
	public string IconPath;

	[XmlIgnore]
	private bool _IsBattleTempItem;

	public string itemkey;

	protected bool outInventory;

	protected bool consume;

	protected bool active_battle;

	protected bool active_field;

	protected bool equip;

	protected int maxstack;

	protected int timemoneyprice;

	[XmlIgnore]
	public Sprite icon;

	[XmlIgnore]
	public int ItemClassNum;

	[XmlIgnore]
	public bool Store;

	[XmlIgnore]
	public InventoryManager MyManager;

	public string ItemTypeKey;

	public int StackCount = 1;

	protected Dictionary<string, object> KeyDictionary = new Dictionary<string, object>();

	[XmlIgnore]
	public virtual string GetName
	{
		get
		{
			string text = "";
			if (CharacterSkinData.SwimDLCItemKeyList.Contains(itemkey) || itemkey.Contains("SwimDLC"))
			{
				text = "<sprite name=SwimDLCIcon>";
			}
			else if (CharacterSkinData.CasinoDLCItemKeyList.Contains(itemkey) || itemkey.Contains("CasinoDLC"))
			{
				text = "<sprite name=CasinoDLCIcon>";
			}
			return text + KeyDictionary["name"].ToString();
		}
	}

	[XmlIgnore]
	public virtual string GetDescription => KeyDictionary["Description"].ToString();

	[XmlIgnore]
	public virtual bool GetOff
	{
		get
		{
			if (KeyDictionary.ContainsKey("Off") && KeyDictionary["Off"] != null)
			{
				KeyDictionary.TryGetBool("Off", out var value);
				if (value)
				{
					return true;
				}
			}
			return false;
		}
	}

	[XmlIgnore]
	public virtual bool GetLock
	{
		get
		{
			if (KeyDictionary.ContainsKey("Lock") && KeyDictionary["Lock"] != null)
			{
				KeyDictionary.TryGetBool("Lock", out var value);
				if (value && SaveManager.NowData.unlockList.UnlockItems.Find((string Temp) => Temp == itemkey) == null)
				{
					return true;
				}
			}
			return false;
		}
	}

	[XmlIgnore]
	public virtual bool GetNoDrop
	{
		get
		{
			if (KeyDictionary.ContainsKey("NoDrop") && KeyDictionary["NoDrop"] != null)
			{
				KeyDictionary.TryGetBool("NoDrop", out var value);
				return value;
			}
			return false;
		}
	}

	[XmlIgnore]
	public virtual bool GetSpecialUnlock
	{
		get
		{
			if (KeyDictionary.ContainsKey("SpecialUnlock") && KeyDictionary["SpecialUnlock"] != null)
			{
				KeyDictionary.TryGetBool("SpecialUnlock", out var value);
				if (value)
				{
					return true;
				}
			}
			return false;
		}
	}

	[XmlIgnore]
	public Sprite GetSprite
	{
		get
		{
			if (icon != null)
			{
				return icon;
			}
			if (string.IsNullOrEmpty(IconPath))
			{
				return null;
			}
			if (icon == null)
			{
				icon = AddressableLoadManager.LoadAsyncCompletion<Sprite>(IconPath, AddressableLoadManager.ManageType.None);
				return icon;
			}
			return icon;
		}
	}

	[XmlIgnore]
	public int GetUnlockPrice => Convert.ToInt32(KeyDictionary["TimeMoneyPrice"]);

	[XmlIgnore]
	public bool GetisEquip => equip;

	[XmlIgnore]
	public bool IsBattleTempItem
	{
		get
		{
			return _IsBattleTempItem;
		}
		set
		{
			_IsBattleTempItem = value;
		}
	}

	[XmlIgnore]
	public string ColorKey
	{
		get
		{
			string result = "D3D3D3FF";
			switch (ItemClassNum)
			{
			case 1:
				result = "A3C52FFF";
				break;
			case 2:
				result = "1681F3FF";
				break;
			case 3:
				result = "F53172FF";
				break;
			case 4:
				result = "F9D62FFF";
				break;
			}
			return result;
		}
	}

	[XmlIgnore]
	public bool UnChangeable
	{
		get
		{
			if (MyManager != null)
			{
				if (MyManager is CharEquipInven)
				{
					if (this is Item_Equip && (this as Item_Equip).IsCurse)
					{
						return true;
					}
				}
				else if (MyManager is ArkPartsInven && this is Item_Passive && (this as Item_Passive).Unchangeable)
				{
					return true;
				}
			}
			return false;
		}
	}

	[XmlIgnore]
	public virtual bool IsIdentify => true;

	[XmlIgnore]
	public bool Active
	{
		get
		{
			bool result = false;
			if (BattleSystem.instance == null && active_field)
			{
				result = true;
			}
			if (BattleSystem.instance != null)
			{
				if (active_battle)
				{
					result = true;
				}
				if (PortableLunchBox.FoodList.Contains(itemkey) && PlayData.TSavedata != null && PlayData.TSavedata.Passive_Itembase != null && PlayData.TSavedata.Passive_Itembase.Any((ItemBase i) => i != null && i.itemkey == "PortableLunchBox") && ((PlayData.TSavedata.Passive_Itembase.Find((ItemBase i) => i != null && i.itemkey == "PortableLunchBox") as Item_Passive).ItemScript as PortableLunchBox).flag)
				{
					result = true;
				}
			}
			if (this is Item_Active && ((this as Item_Active).ChargeNow == 0 || !(this as Item_Active).Data.Special))
			{
				result = false;
			}
			if (this is Item_Potions && SaveManager.Difficalty == 2 && BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null && BattleSystem.instance.AllyTeam.MaxPotionNum <= BattleSystem.instance.AllyTeam.UsedPotionNum && !(this as Item_Potions).NotCount)
			{
				result = false;
			}
			if (BattleSystem.instance == null && FieldSystem.instance != null && FieldSystem.instance.BattleAfterDelegate != null && FieldSystem.instance.BattleAfterDelegate.GetInvocationList().GetLength(0) != 0)
			{
				result = false;
			}
			return result;
		}
	}

	[XmlIgnore]
	public bool FieldNonLight
	{
		get
		{
			bool result = false;
			if (this is Item_Potions && itemkey != GDEItemKeys.Item_Potions_Potion_heal)
			{
				result = true;
			}
			if (this is Item_Active && (this as Item_Active).Data.Special)
			{
				if (!active_field && active_battle)
				{
					result = true;
				}
			}
			else if (this is Item_Consume && !active_field && active_battle)
			{
				result = true;
			}
			return result;
		}
	}

	[XmlIgnore]
	public bool Consume => consume;

	[XmlIgnore]
	public int MaxStack => maxstack;

	[XmlIgnore]
	public bool OutInventory => outInventory;

	public virtual void Init()
	{
	}

	public virtual void InputInfo(string key)
	{
	}

	public virtual string ToolTip()
	{
		return Misc.InputColor("<size=28><b>" + GetName + "</b></size>", ColorKey);
	}

	public virtual bool Use()
	{
		return true;
	}

	public virtual int Price()
	{
		return 100;
	}

	public virtual string PriceTooltip(int _price)
	{
		if (OutInventory)
		{
			return "";
		}
		if (PlayData.TSavedata.bMist != null && UnityEngine.Object.FindObjectOfType<BuyWindow>() != null && PlayData.TSavedata.bMist.RuleChange.StorePricePer != 0)
		{
			_price += (int)Misc.PerToNum(_price, PlayData.TSavedata.bMist.RuleChange.StorePricePer);
		}
		if (_price > 0)
		{
			return Misc.InputColor("\n<sprite name=Gold> <b>" + _price + "</b>", "FEAC27");
		}
		return "";
	}

	public string UseRemoveString(bool OnlyRemove, string UseString)
	{
		if (Store)
		{
			return "";
		}
		string text = "";
		if (GamepadManager.IsPad)
		{
			if (MyManager != null && !MyManager.ItemView)
			{
				if (MyManager != PartyInventory.InvenM && !(MyManager is ArkPartsInven) && !(MyManager is CharEquipInven))
				{
					text = text + "\n<sprite name=XBOX_A_KEY> " + ScriptLocalization.UI.RewardInven_Get;
				}
				else if (!OnlyRemove)
				{
					text = text + "\n<sprite name=XBOX_A_KEY> " + UseString;
				}
				if (itemkey == GDEItemKeys.Item_Active_LucysNecklace || itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
				{
					return text;
				}
				text = text + "\n<sprite name=XBOX_LB_KEY> + <sprite name=XBOX_A_KEY> " + ScriptLocalization.System_Item.Waste;
				if (BattleSystem.instance == null && MyManager == PartyInventory.InvenM)
				{
					text = text + "\n<sprite name=XBOX_Y_KEY> " + ScriptLocalization.UI_Inventory.PadMove;
				}
			}
		}
		else if (MyManager != null && !MyManager.ItemView)
		{
			if (!OnlyRemove)
			{
				text = text + "\n<sprite name=MOUSE_RIGHT> " + UseString;
			}
			if (itemkey == GDEItemKeys.Item_Active_LucysNecklace || itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
			{
				return text;
			}
			text = text + "\n<sprite name=LeftControl> + <sprite name=MOUSE_RIGHT> " + ScriptLocalization.System_Item.Waste;
		}
		return text;
	}

	public static ItemBase GetItem(string key)
	{
		if (key == "")
		{
			return null;
		}
		ItemBase itemBase = new ItemBase();
		GDEDataManager.Get(key, out var data);
		data.TryGetString("_gdeSchema", out var _);
		if (data == null)
		{
			return null;
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Consume)
		{
			data = new GDEItem_ConsumeData(key).SaveToDict();
			itemBase = new Item_Consume();
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Misc)
		{
			data = new GDEItem_MiscData(key).SaveToDict();
			itemBase = new Item_Misc();
			if (key == GDEItemKeys.Item_Misc_Item_Skill)
			{
				itemBase = new Item_Skill();
			}
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Passive)
		{
			data = new GDEItem_PassiveData(key).SaveToDict();
			itemBase = new Item_Passive();
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Active)
		{
			data = new GDEItem_ActiveData(key).SaveToDict();
			itemBase = new Item_Active();
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Equip)
		{
			data = new GDEItem_EquipData(key).SaveToDict();
			itemBase = new Item_Equip();
		}
		if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Potions)
		{
			data = new GDEItem_PotionsData(key).SaveToDict();
			itemBase = new Item_Potions();
		}
		else if (data["_gdeSchema"].ToString() == GDESchemaKeys.Item_Scroll)
		{
			data = new GDEItem_ScrollData(key).SaveToDict();
			itemBase = new Item_Scroll();
			if (PlayData.ScrollImages.Count != 0)
			{
				itemBase.icon = PlayData.ScrollImages.Find((ScrollSprite a) => a.key == key).sprite;
			}
		}
		itemBase.ItemTypeKey = data["_gdeSchema"].ToString();
		itemBase.itemkey = key;
		itemBase.KeyDictionary = data;
		itemBase.InputInfo(key);
		itemBase.IconAdd();
		return itemBase;
	}

	public virtual void IconAdd()
	{
	}

	public static ItemBase GetItem(string key, int Stack)
	{
		ItemBase item = GetItem(key);
		if (item != null)
		{
			item.StackCount = Stack;
		}
		return item;
	}

	public static Item_Skill GetItem(GDESkillData skilldata)
	{
		Item_Skill obj = GetItem(GDEItemKeys.Item_Misc_Item_Skill) as Item_Skill;
		obj.Init(skilldata);
		return obj;
	}

	public virtual ItemBase Clone()
	{
		return GetItem(itemkey, StackCount);
	}

	public void IconAddAddressable(string IconImagePath)
	{
		IconPath = IconImagePath;
		AddressableLoadManager.LoadAsyncAction(IconImagePath, AddressableLoadManager.ManageType.None, delegate(AsyncOperationHandle handle)
		{
			icon = handle.Result as Sprite;
		});
	}

	public void ShiftClick()
	{
		bool flag = false;
		ItemBase item = GetItem(itemkey);
		if (item is Item_Active && (item as Item_Active).Data.Special)
		{
			flag = true;
		}
		if (itemkey == GDEItemKeys.Item_Active_LucysNecklace || itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
		{
			flag = true;
		}
		if (UnChangeable)
		{
			flag = true;
		}
		if (!flag)
		{
			MyManager.DelItem(this, 1);
		}
	}

	public static ItemBase GetPotionRandom()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys);
		return GetItem(dataKeys.Random(RandomClassKey.Relic0));
	}
}
