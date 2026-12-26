using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDECurseListData : IGDEData
{
	private static string SchemaName = "CurseList";

	private static string SpecialKey = "Special";

	private bool _Special;

	private static string NameKey = "Name";

	private string _Name;

	private static string SubClassNameKey = "SubClassName";

	private string _SubClassName;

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

	public string SubClassName
	{
		get
		{
			return _SubClassName;
		}
		set
		{
			if (_SubClassName != value)
			{
				_SubClassName = value;
				GDEDataManager.SetString(_key, SubClassNameKey, _SubClassName);
			}
		}
	}

	public GDECurseListData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "CurseList");
		dictionary.Merge(true, Special.ToGDEDict(SpecialKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, SubClassName.ToGDEDict(SubClassNameKey));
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
		dict.TryGetBool(SpecialKey, out _Special, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(SubClassNameKey, out _SubClassName, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Special = GDEDataManager.GetBool(_key, SpecialKey, _Special);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_SubClassName = GDEDataManager.GetString(_key, SubClassNameKey, _SubClassName);
	}

	public GDECurseListData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDECurseListData(key)
		{
			Special = Special,
			Name = Name,
			SubClassName = SubClassName
		};
	}

	public GDECurseListData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Special()
	{
		GDEDataManager.ResetToDefault(_key, SpecialKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialKey, out _Special, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_SubClassName()
	{
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SubClassNameKey, out _SubClassName, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, SpecialKey);
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
