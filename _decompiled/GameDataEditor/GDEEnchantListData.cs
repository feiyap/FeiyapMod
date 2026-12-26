using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEEnchantListData : IGDEData
{
	private static string SchemaName = "EnchantList";

	private static string CurseOptionKey = "CurseOption";

	private bool _CurseOption;

	private static string NameKey = "Name";

	private string _Name;

	private static string ClassNameKey = "ClassName";

	private string _ClassName;

	public bool CurseOption
	{
		get
		{
			return _CurseOption;
		}
		set
		{
			if (_CurseOption != value)
			{
				_CurseOption = value;
				GDEDataManager.SetBool(_key, CurseOptionKey, _CurseOption);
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

	public string ClassName
	{
		get
		{
			return _ClassName;
		}
		set
		{
			if (_ClassName != value)
			{
				_ClassName = value;
				GDEDataManager.SetString(_key, ClassNameKey, _ClassName);
			}
		}
	}

	public GDEEnchantListData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "EnchantList");
		dictionary.Merge(true, CurseOption.ToGDEDict(CurseOptionKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, ClassName.ToGDEDict(ClassNameKey));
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
		dict.TryGetBool(CurseOptionKey, out _CurseOption, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(ClassNameKey, out _ClassName, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_CurseOption = GDEDataManager.GetBool(_key, CurseOptionKey, _CurseOption);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_ClassName = GDEDataManager.GetString(_key, ClassNameKey, _ClassName);
	}

	public GDEEnchantListData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEEnchantListData(key)
		{
			CurseOption = CurseOption,
			Name = Name,
			ClassName = ClassName
		};
	}

	public GDEEnchantListData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_CurseOption()
	{
		GDEDataManager.ResetToDefault(_key, CurseOptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CurseOptionKey, out _CurseOption, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_ClassName()
	{
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ClassNameKey, out _ClassName, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.ResetToDefault(_key, CurseOptionKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
