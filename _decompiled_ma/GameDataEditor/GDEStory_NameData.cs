using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEStory_NameData : IGDEData
{
	private static string NameKey = "Name";

	private string _Name;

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

	public GDEStory_NameData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Story_Name");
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
		dict.TryGetString(NameKey, out _Name);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
	}

	public GDEStory_NameData ShallowClone()
	{
		return new GDEStory_NameData(Guid.NewGuid().ToString())
		{
			Name = Name
		};
	}

	public GDEStory_NameData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
