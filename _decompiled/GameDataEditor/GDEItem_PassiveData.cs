using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_PassiveData : IGDEData
{
	private static string SchemaName = "Item_Passive";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string SpecialUnlockKey = "SpecialUnlock";

	private bool _SpecialUnlock;

	private static string UnchangeableKey = "Unchangeable";

	private bool _Unchangeable;

	private static string NoDropKey = "NoDrop";

	private bool _NoDrop;

	private static string OffKey = "Off";

	private bool _Off;

	private static string LastAreaNoDropKey = "LastAreaNoDrop";

	private bool _LastAreaNoDrop;

	private static string LastBattleNoDropKey = "LastBattleNoDrop";

	private bool _LastBattleNoDrop;

	private static string TimeMoneyPriceKey = "TimeMoneyPrice";

	private int _TimeMoneyPrice;

	private static string nameKey = "name";

	private string _name;

	private static string passive_scriptKey = "passive_script";

	private string _passive_script;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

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

	public bool SpecialUnlock
	{
		get
		{
			return _SpecialUnlock;
		}
		set
		{
			if (_SpecialUnlock != value)
			{
				_SpecialUnlock = value;
				GDEDataManager.SetBool(_key, SpecialUnlockKey, _SpecialUnlock);
			}
		}
	}

	public bool Unchangeable
	{
		get
		{
			return _Unchangeable;
		}
		set
		{
			if (_Unchangeable != value)
			{
				_Unchangeable = value;
				GDEDataManager.SetBool(_key, UnchangeableKey, _Unchangeable);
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

	public bool LastAreaNoDrop
	{
		get
		{
			return _LastAreaNoDrop;
		}
		set
		{
			if (_LastAreaNoDrop != value)
			{
				_LastAreaNoDrop = value;
				GDEDataManager.SetBool(_key, LastAreaNoDropKey, _LastAreaNoDrop);
			}
		}
	}

	public bool LastBattleNoDrop
	{
		get
		{
			return _LastBattleNoDrop;
		}
		set
		{
			if (_LastBattleNoDrop != value)
			{
				_LastBattleNoDrop = value;
				GDEDataManager.SetBool(_key, LastBattleNoDropKey, _LastBattleNoDrop);
			}
		}
	}

	public int TimeMoneyPrice
	{
		get
		{
			return _TimeMoneyPrice;
		}
		set
		{
			if (_TimeMoneyPrice != value)
			{
				_TimeMoneyPrice = value;
				GDEDataManager.SetInt(_key, TimeMoneyPriceKey, _TimeMoneyPrice);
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

	public string passive_script
	{
		get
		{
			return _passive_script;
		}
		set
		{
			if (_passive_script != value)
			{
				_passive_script = value;
				GDEDataManager.SetString(_key, passive_scriptKey, _passive_script);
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

	public GDEItem_PassiveData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Passive");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, SpecialUnlock.ToGDEDict(SpecialUnlockKey));
		dictionary.Merge(true, Unchangeable.ToGDEDict(UnchangeableKey));
		dictionary.Merge(true, NoDrop.ToGDEDict(NoDropKey));
		dictionary.Merge(true, Off.ToGDEDict(OffKey));
		dictionary.Merge(true, LastAreaNoDrop.ToGDEDict(LastAreaNoDropKey));
		dictionary.Merge(true, LastBattleNoDrop.ToGDEDict(LastBattleNoDropKey));
		dictionary.Merge(true, TimeMoneyPrice.ToGDEDict(TimeMoneyPriceKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, passive_script.ToGDEDict(passive_scriptKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
		dict.TryGetBool(UnchangeableKey, out _Unchangeable, _key);
		dict.TryGetBool(NoDropKey, out _NoDrop, _key);
		dict.TryGetBool(OffKey, out _Off, _key);
		dict.TryGetBool(LastAreaNoDropKey, out _LastAreaNoDrop, _key);
		dict.TryGetBool(LastBattleNoDropKey, out _LastBattleNoDrop, _key);
		dict.TryGetInt(TimeMoneyPriceKey, out _TimeMoneyPrice, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(passive_scriptKey, out _passive_script, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(imageKey, out image_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_SpecialUnlock = GDEDataManager.GetBool(_key, SpecialUnlockKey, _SpecialUnlock);
		_Unchangeable = GDEDataManager.GetBool(_key, UnchangeableKey, _Unchangeable);
		_NoDrop = GDEDataManager.GetBool(_key, NoDropKey, _NoDrop);
		_Off = GDEDataManager.GetBool(_key, OffKey, _Off);
		_LastAreaNoDrop = GDEDataManager.GetBool(_key, LastAreaNoDropKey, _LastAreaNoDrop);
		_LastBattleNoDrop = GDEDataManager.GetBool(_key, LastBattleNoDropKey, _LastBattleNoDrop);
		_TimeMoneyPrice = GDEDataManager.GetInt(_key, TimeMoneyPriceKey, _TimeMoneyPrice);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_passive_script = GDEDataManager.GetString(_key, passive_scriptKey, _passive_script);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
	}

	public GDEItem_PassiveData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_PassiveData obj = new GDEItem_PassiveData(key)
		{
			Lock = Lock,
			SpecialUnlock = SpecialUnlock,
			Unchangeable = Unchangeable,
			NoDrop = NoDrop,
			Off = Off,
			LastAreaNoDrop = LastAreaNoDrop,
			LastBattleNoDrop = LastBattleNoDrop,
			TimeMoneyPrice = TimeMoneyPrice,
			name = name,
			passive_script = passive_script,
			Description = Description
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		return obj;
	}

	public GDEItem_PassiveData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_SpecialUnlock()
	{
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
	}

	public void Reset_Unchangeable()
	{
		GDEDataManager.ResetToDefault(_key, UnchangeableKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(UnchangeableKey, out _Unchangeable, _key);
	}

	public void Reset_NoDrop()
	{
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NoDropKey, out _NoDrop, _key);
	}

	public void Reset_Off()
	{
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(OffKey, out _Off, _key);
	}

	public void Reset_LastAreaNoDrop()
	{
		GDEDataManager.ResetToDefault(_key, LastAreaNoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LastAreaNoDropKey, out _LastAreaNoDrop, _key);
	}

	public void Reset_LastBattleNoDrop()
	{
		GDEDataManager.ResetToDefault(_key, LastBattleNoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LastBattleNoDropKey, out _LastBattleNoDrop, _key);
	}

	public void Reset_TimeMoneyPrice()
	{
		GDEDataManager.ResetToDefault(_key, TimeMoneyPriceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(TimeMoneyPriceKey, out _TimeMoneyPrice, _key);
	}

	public void Reset_name()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(nameKey, out _name, _key);
	}

	public void Reset_passive_script()
	{
		GDEDataManager.ResetToDefault(_key, passive_scriptKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(passive_scriptKey, out _passive_script, _key);
	}

	public void Reset_Description()
	{
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescriptionKey, out _Description, _key);
	}

	public void Reset_image()
	{
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(imageKey, out _image, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, passive_scriptKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, TimeMoneyPriceKey);
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.ResetToDefault(_key, UnchangeableKey);
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.ResetToDefault(_key, LastAreaNoDropKey);
		GDEDataManager.ResetToDefault(_key, LastBattleNoDropKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
