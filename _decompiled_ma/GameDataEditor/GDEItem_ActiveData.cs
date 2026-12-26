using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_ActiveData : IGDEData
{
	private static string SchemaName = "Item_Active";

	private static string active_fieldKey = "active_field";

	private bool _active_field;

	private static string active_battleKey = "active_battle";

	private bool _active_battle;

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string NoDropKey = "NoDrop";

	private bool _NoDrop;

	private static string SpecialKey = "Special";

	private bool _Special;

	private static string ChargeKey = "Charge";

	private int _Charge;

	private static string ChargeBattleNumKey = "ChargeBattleNum";

	private int _ChargeBattleNum;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string FieldUseKey = "FieldUse";

	private string _FieldUse;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

	private static string BattleUseKey = "BattleUse";

	private GDESkillData _BattleUse;

	private static string TargetKey = "Target";

	private GDEs_targettypeData _Target;

	private static string ItemclassKey = "Itemclass";

	private GDEItemClassData _Itemclass;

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

	public bool NoDrop
	{
		get
		{
			return _NoDrop;
		}
		set
		{
			if (_NoDrop != value)
			{
				_NoDrop = value;
				GDEDataManager.SetBool(_key, NoDropKey, _NoDrop);
			}
		}
	}

	public bool Special
	{
		get
		{
			return _Special;
		}
		set
		{
			if (_Special != value)
			{
				_Special = value;
				GDEDataManager.SetBool(_key, SpecialKey, _Special);
			}
		}
	}

	public int Charge
	{
		get
		{
			return _Charge;
		}
		set
		{
			if (_Charge != value)
			{
				_Charge = value;
				GDEDataManager.SetInt(_key, ChargeKey, _Charge);
			}
		}
	}

	public int ChargeBattleNum
	{
		get
		{
			return _ChargeBattleNum;
		}
		set
		{
			if (_ChargeBattleNum != value)
			{
				_ChargeBattleNum = value;
				GDEDataManager.SetInt(_key, ChargeBattleNumKey, _ChargeBattleNum);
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

	public GDEItemClassData Itemclass
	{
		get
		{
			return _Itemclass;
		}
		set
		{
			if (_Itemclass != value)
			{
				_Itemclass = value;
				GDEDataManager.SetCustom(_key, ItemclassKey, _Itemclass);
			}
		}
	}

	public GDEItem_ActiveData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Active");
		dictionary.Merge(true, active_field.ToGDEDict(active_fieldKey));
		dictionary.Merge(true, active_battle.ToGDEDict(active_battleKey));
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, NoDrop.ToGDEDict(NoDropKey));
		dictionary.Merge(true, Special.ToGDEDict(SpecialKey));
		dictionary.Merge(true, Charge.ToGDEDict(ChargeKey));
		dictionary.Merge(true, ChargeBattleNum.ToGDEDict(ChargeBattleNumKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, FieldUse.ToGDEDict(FieldUseKey));
		dictionary.Merge(true, BattleUse.ToGDEDict(BattleUseKey));
		dictionary.Merge(true, Target.ToGDEDict(TargetKey));
		dictionary.Merge(true, Itemclass.ToGDEDict(ItemclassKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(BattleUse, rebuildKeyList);
		BattleUse.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Target, rebuildKeyList);
		Target.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Itemclass, rebuildKeyList);
		Itemclass.UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(NoDropKey, out _NoDrop, _key);
		dict.TryGetBool(SpecialKey, out _Special, _key);
		dict.TryGetInt(ChargeKey, out _Charge, _key);
		dict.TryGetInt(ChargeBattleNumKey, out _ChargeBattleNum, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(FieldUseKey, out _FieldUse, _key);
		dict.TryGetString(imageKey, out image_Path);
		dict.TryGetString(BattleUseKey, out var value);
		_BattleUse = new GDESkillData(value);
		dict.TryGetString(TargetKey, out value);
		_Target = new GDEs_targettypeData(value);
		dict.TryGetString(ItemclassKey, out value);
		_Itemclass = new GDEItemClassData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_active_field = GDEDataManager.GetBool(_key, active_fieldKey, _active_field);
		_active_battle = GDEDataManager.GetBool(_key, active_battleKey, _active_battle);
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_NoDrop = GDEDataManager.GetBool(_key, NoDropKey, _NoDrop);
		_Special = GDEDataManager.GetBool(_key, SpecialKey, _Special);
		_Charge = GDEDataManager.GetInt(_key, ChargeKey, _Charge);
		_ChargeBattleNum = GDEDataManager.GetInt(_key, ChargeBattleNumKey, _ChargeBattleNum);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_FieldUse = GDEDataManager.GetString(_key, FieldUseKey, _FieldUse);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
		_BattleUse = GDEDataManager.GetCustom(_key, BattleUseKey, _BattleUse);
		_Target = GDEDataManager.GetCustom(_key, TargetKey, _Target);
		_Itemclass = GDEDataManager.GetCustom(_key, ItemclassKey, _Itemclass);
	}

	public GDEItem_ActiveData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_ActiveData obj = new GDEItem_ActiveData(key)
		{
			active_field = active_field,
			active_battle = active_battle,
			Lock = Lock,
			NoDrop = NoDrop,
			Special = Special,
			Charge = Charge,
			ChargeBattleNum = ChargeBattleNum,
			name = name,
			Description = Description,
			FieldUse = FieldUse
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		obj.BattleUse = BattleUse;
		obj.Target = Target;
		obj.Itemclass = Itemclass;
		return obj;
	}

	public GDEItem_ActiveData DeepClone()
	{
		GDEItem_ActiveData gDEItem_ActiveData = ShallowClone();
		gDEItem_ActiveData.BattleUse = BattleUse.DeepClone();
		gDEItem_ActiveData.Target = Target.DeepClone();
		gDEItem_ActiveData.Itemclass = Itemclass.DeepClone();
		return gDEItem_ActiveData;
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

	public void Reset_NoDrop()
	{
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NoDropKey, out _NoDrop, _key);
	}

	public void Reset_Special()
	{
		GDEDataManager.ResetToDefault(_key, SpecialKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialKey, out _Special, _key);
	}

	public void Reset_Charge()
	{
		GDEDataManager.ResetToDefault(_key, ChargeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(ChargeKey, out _Charge, _key);
	}

	public void Reset_ChargeBattleNum()
	{
		GDEDataManager.ResetToDefault(_key, ChargeBattleNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(ChargeBattleNumKey, out _ChargeBattleNum, _key);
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

	public void Reset_BattleUse()
	{
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleUseKey, out var value);
		_BattleUse = new GDESkillData(value);
		BattleUse.ResetAll();
	}

	public void Reset_Target()
	{
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(TargetKey, out var value);
		_Target = new GDEs_targettypeData(value);
		Target.ResetAll();
	}

	public void Reset_Itemclass()
	{
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ItemclassKey, out var value);
		_Itemclass = new GDEItemClassData(value);
		Itemclass.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, active_fieldKey);
		GDEDataManager.ResetToDefault(_key, active_battleKey);
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, FieldUseKey);
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.ResetToDefault(_key, ChargeKey);
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.ResetToDefault(_key, SpecialKey);
		GDEDataManager.ResetToDefault(_key, ChargeBattleNumKey);
		Reset_BattleUse();
		Reset_Target();
		Reset_Itemclass();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
