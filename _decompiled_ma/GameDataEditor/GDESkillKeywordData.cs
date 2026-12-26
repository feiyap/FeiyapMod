using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDESkillKeywordData : IGDEData
{
	private static string SchemaName = "SkillKeyword";

	private static string NameKey = "Name";

	private string _Name;

	private static string DescKey = "Desc";

	private string _Desc;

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

	public GDESkillKeywordData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SkillKeyword");
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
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
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(DescKey, out _Desc, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
	}

	public GDESkillKeywordData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDESkillKeywordData(key)
		{
			Name = Name,
			Desc = Desc
		};
	}

	public GDESkillKeywordData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_Desc()
	{
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescKey, out _Desc, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
