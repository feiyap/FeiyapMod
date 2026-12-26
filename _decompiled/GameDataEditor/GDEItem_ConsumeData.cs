using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_ConsumeData : IGDEData
{
	private static string SchemaName = "Item_Consume";

	private static string active_fieldKey = "active_field";

	private bool _active_field;

	private static string active_battleKey = "active_battle";

	private bool _active_battle;

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string OffKey = "Off";

	private bool _Off;

	private static string StackKey = "Stack";

	private int _Stack;

	private static string PriceKey = "Price";

	private int _Price;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string FieldUseKey = "FieldUse";

	private string _FieldUse;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

	private static string TargetKey = "Target";

	private GDEs_targettypeData _Target;

	private static string BattleUseKey = "BattleUse";

	private GDESkillData _BattleUse;

	private static string itemClassKey = "itemClass";

	private GDEItemClassData _itemClass;

	public bool active_field
	{
		get
		{
			return _active_field;
		}
		set
		{
			if (_active_field != value)
			{
				_active_field = value;
				GDEDataManager.SetBool(_key, active_fieldKey, _active_field);
			}
		}
	}

	public bool active_battle
	{
		get
		{
			return _active_battle;
		}
		set
		{
			if (_active_battle != value)
			{
				_active_battle = value;
				GDEDataManager.SetBool(_key, active_battleKey, _active_battle);
			}
		}
	}

	public bool Lock
	{
		get
		{
			return _Lock;
		}
		set
		{
			if (_Lock != value)
			{
				_Lock = value;
				GDEDataManager.SetBool(_key, LockKey, _Lock);
			}
		}
	}

	public bool Off
	{
		get
		{
			return _Off;
		}
		set
		{
			if (_Off != value)
			{
				_Off = value;
				GDEDataManager.SetBool(_key, OffKey, _Off);
			}
		}
	}

	public int Stack
	{
		get
		{
			return _Stack;
		}
		set
		{
			if (_Stack != value)
			{
				_Stack = value;
				GDEDataManager.SetInt(_key, StackKey, _Stack);
			}
		}
	}

	public int Price
	{
		get
		{
			return _Price;
		}
		set
		{
			if (_Price != value)
			{
				_Price = value;
				GDEDataManager.SetInt(_key, PriceKey, _Price);
			}
		}
	}

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				GDEDataManager.SetString(_key, nameKey, _name);
			}
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			if (_Description != value)
			{
				_Description = value;
				GDEDataManager.SetString(_key, DescriptionKey, _Description);
			}
		}
	}

	public string FieldUse
	{
		get
		{
			return _FieldUse;
		}
		set
		{
			if (_FieldUse != value)
			{
				_FieldUse = value;
				GDEDataManager.SetString(_key, FieldUseKey, _FieldUse);
			}
		}
	}

	private Sprite image
	{
		get
		{
			return null;
		}
		set
		{
			if (_image != value)
			{
				_image = value;
			}
		}
	}

	public GDEs_targettypeData Target
	{
		get
		{
			return _Target;
		}
		set
		{
			if (_Target != value)
			{
				_Target = value;
				GDEDataManager.SetCustom(_key, TargetKey, _Target);
			}
		}
	}

	public GDESkillData BattleUse
	{
		get
		{
			return _BattleUse;
		}
		set
		{
			if (_BattleUse != value)
			{
				_BattleUse = value;
				GDEDataManager.SetCustom(_key, BattleUseKey, _BattleUse);
			}
		}
	}

	public GDEItemClassData itemClass
	{
		get
		{
			return _itemClass;
		}
		set
		{
			if (_itemClass != value)
			{
				_itemClass = value;
				GDEDataManager.SetCustom(_key, itemClassKey, _itemClass);
			}
		}
	}

	public GDEItem_ConsumeData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Consume");
		dictionary.Merge(true, active_field.ToGDEDict(active_fieldKey));
		dictionary.Merge(true, active_battle.ToGDEDict(active_battleKey));
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, Off.ToGDEDict(OffKey));
		dictionary.Merge(true, Stack.ToGDEDict(StackKey));
		dictionary.Merge(true, Price.ToGDEDict(PriceKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, FieldUse.ToGDEDict(FieldUseKey));
		dictionary.Merge(true, Target.ToGDEDict(TargetKey));
		dictionary.Merge(true, BattleUse.ToGDEDict(BattleUseKey));
		dictionary.Merge(true, itemClass.ToGDEDict(itemClassKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Target, rebuildKeyList);
		Target.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(BattleUse, rebuildKeyList);
		BattleUse.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(itemClass, rebuildKeyList);
		itemClass.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(active_fieldKey, out _active_field, _key);
		dict.TryGetBool(active_battleKey, out _active_battle, _key);
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetBool(OffKey, out _Off, _key);
		dict.TryGetInt(StackKey, out _Stack, _key);
		dict.TryGetInt(PriceKey, out _Price, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(FieldUseKey, out _FieldUse, _key);
		dict.TryGetString(imageKey, out image_Path);
		dict.TryGetString(TargetKey, out var value);
		_Target = new GDEs_targettypeData(value);
		dict.TryGetString(BattleUseKey, out value);
		_BattleUse = new GDESkillData(value);
		dict.TryGetString(itemClassKey, out value);
		_itemClass = new GDEItemClassData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_active_field = GDEDataManager.GetBool(_key, active_fieldKey, _active_field);
		_active_battle = GDEDataManager.GetBool(_key, active_battleKey, _active_battle);
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_Off = GDEDataManager.GetBool(_key, OffKey, _Off);
		_Stack = GDEDataManager.GetInt(_key, StackKey, _Stack);
		_Price = GDEDataManager.GetInt(_key, PriceKey, _Price);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_FieldUse = GDEDataManager.GetString(_key, FieldUseKey, _FieldUse);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
		_Target = GDEDataManager.GetCustom(_key, TargetKey, _Target);
		_BattleUse = GDEDataManager.GetCustom(_key, BattleUseKey, _BattleUse);
		_itemClass = GDEDataManager.GetCustom(_key, itemClassKey, _itemClass);
	}

	public GDEItem_ConsumeData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_ConsumeData obj = new GDEItem_ConsumeData(key)
		{
			active_field = active_field,
			active_battle = active_battle,
			Lock = Lock,
			Off = Off,
			Stack = Stack,
			Price = Price,
			name = name,
			Description = Description,
			FieldUse = FieldUse
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		obj.Target = Target;
		obj.BattleUse = BattleUse;
		obj.itemClass = itemClass;
		return obj;
	}

	public GDEItem_ConsumeData DeepClone()
	{
		GDEItem_ConsumeData gDEItem_ConsumeData = ShallowClone();
		gDEItem_ConsumeData.Target = Target.DeepClone();
		gDEItem_ConsumeData.BattleUse = BattleUse.DeepClone();
		gDEItem_ConsumeData.itemClass = itemClass.DeepClone();
		return gDEItem_ConsumeData;
	}

	public void Reset_active_field()
	{
		GDEDataManager.ResetToDefault(_key, active_fieldKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(active_fieldKey, out _active_field, _key);
	}

	public void Reset_active_battle()
	{
		GDEDataManager.ResetToDefault(_key, active_battleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(active_battleKey, out _active_battle, _key);
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_Off()
	{
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(OffKey, out _Off, _key);
	}

	public void Reset_Stack()
	{
		GDEDataManager.ResetToDefault(_key, StackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StackKey, out _Stack, _key);
	}

	public void Reset_Price()
	{
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PriceKey, out _Price, _key);
	}

	public void Reset_name()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(nameKey, out _name, _key);
	}

	public void Reset_Description()
	{
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescriptionKey, out _Description, _key);
	}

	public void Reset_FieldUse()
	{
		GDEDataManager.ResetToDefault(_key, FieldUseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(FieldUseKey, out _FieldUse, _key);
	}

	public void Reset_image()
	{
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(imageKey, out _image, _key);
	}

	public void Reset_Target()
	{
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(TargetKey, out var value);
		_Target = new GDEs_targettypeData(value);
		Target.ResetAll();
	}

	public void Reset_BattleUse()
	{
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleUseKey, out var value);
		_BattleUse = new GDESkillData(value);
		BattleUse.ResetAll();
	}

	public void Reset_itemClass()
	{
		GDEDataManager.ResetToDefault(_key, itemClassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(itemClassKey, out var value);
		_itemClass = new GDEItemClassData(value);
		itemClass.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, active_fieldKey);
		GDEDataManager.ResetToDefault(_key, active_battleKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.ResetToDefault(_key, FieldUseKey);
		GDEDataManager.ResetToDefault(_key, StackKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, itemClassKey);
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.ResetToDefault(_key, OffKey);
		Reset_Target();
		Reset_BattleUse();
		Reset_itemClass();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
