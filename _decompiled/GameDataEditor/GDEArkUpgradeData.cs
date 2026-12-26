using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEArkUpgradeData : IGDEData
{
	private static string SchemaName = "ArkUpgrade";

	private static string PriceKey = "Price";

	private int _Price;

	private static string LockNumKey = "LockNum";

	private int _LockNum;

	private static string DescKey = "Desc";

	private string _Desc;

	private static string NameKey = "Name";

	private string _Name;

	private static string IconKey = "Icon";

	private Sprite _Icon;

	public string Icon_Path;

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

	public int LockNum
	{
		get
		{
			return _LockNum;
		}
		set
		{
			if (_LockNum != value)
			{
				_LockNum = value;
				GDEDataManager.SetInt(_key, LockNumKey, _LockNum);
			}
		}
	}

	public string Desc
	{
		get
		{
			return _Desc;
		}
		set
		{
			if (_Desc != value)
			{
				_Desc = value;
				GDEDataManager.SetString(_key, DescKey, _Desc);
			}
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				_Name = value;
				GDEDataManager.SetString(_key, NameKey, _Name);
			}
		}
	}

	private Sprite Icon
	{
		get
		{
			return null;
		}
		set
		{
			if (_Icon != value)
			{
				_Icon = value;
			}
		}
	}

	public GDEArkUpgradeData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "ArkUpgrade");
		dictionary.Merge(true, Price.ToGDEDict(PriceKey));
		dictionary.Merge(true, LockNum.ToGDEDict(LockNumKey));
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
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
		dict.TryGetInt(PriceKey, out _Price, _key);
		dict.TryGetInt(LockNumKey, out _LockNum, _key);
		dict.TryGetString(DescKey, out _Desc, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(IconKey, out Icon_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Price = GDEDataManager.GetInt(_key, PriceKey, _Price);
		_LockNum = GDEDataManager.GetInt(_key, LockNumKey, _LockNum);
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		Icon_Path = ModInfo.GetSpritePath(_key, IconKey, Icon_Path);
	}

	public GDEArkUpgradeData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEArkUpgradeData obj = new GDEArkUpgradeData(key)
		{
			Price = Price,
			LockNum = LockNum,
			Desc = Desc,
			Name = Name
		};
		GDEDataManager.Get(_key, out var _);
		obj.Icon_Path = Icon_Path;
		return obj;
	}

	public GDEArkUpgradeData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Price()
	{
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PriceKey, out _Price, _key);
	}

	public void Reset_LockNum()
	{
		GDEDataManager.ResetToDefault(_key, LockNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(LockNumKey, out _LockNum, _key);
	}

	public void Reset_Desc()
	{
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescKey, out _Desc, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_Icon()
	{
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IconKey, out _Icon, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.ResetToDefault(_key, LockNumKey);
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
