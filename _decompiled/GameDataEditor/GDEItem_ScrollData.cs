using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEItem_ScrollData : IGDEData
{
	private static string SchemaName = "Item_Scroll";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string SubClassNameKey = "SubClassName";

	private string _SubClassName;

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

	public GDEItem_ScrollData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Scroll");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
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
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(SubClassNameKey, out _SubClassName, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_SubClassName = GDEDataManager.GetString(_key, SubClassNameKey, _SubClassName);
	}

	public GDEItem_ScrollData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEItem_ScrollData(key)
		{
			Lock = Lock,
			name = name,
			Description = Description,
			SubClassName = SubClassName
		};
	}

	public GDEItem_ScrollData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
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

	public void Reset_SubClassName()
	{
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SubClassNameKey, out _SubClassName, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
