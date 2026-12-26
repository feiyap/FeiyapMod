using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEStartingPartyData : IGDEData
{
	private static string SchemaName = "StartingParty";

	private static string NameKey = "Name";

	private string _Name;

	private static string DesKey = "Des";

	private string _Des;

	private static string RefPresetKey = "RefPreset";

	private GDEPresetData _RefPreset;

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

	public string Des
	{
		get
		{
			return _Des;
		}
		set
		{
			if (_Des != value)
			{
				_Des = value;
				GDEDataManager.SetString(_key, DesKey, _Des);
			}
		}
	}

	public GDEPresetData RefPreset
	{
		get
		{
			return _RefPreset;
		}
		set
		{
			if (_RefPreset != value)
			{
				_RefPreset = value;
				GDEDataManager.SetCustom(_key, RefPresetKey, _RefPreset);
			}
		}
	}

	public GDEStartingPartyData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "StartingParty");
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Des.ToGDEDict(DesKey));
		dictionary.Merge(true, RefPreset.ToGDEDict(RefPresetKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(RefPreset, rebuildKeyList);
		RefPreset.UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetString(DesKey, out _Des, _key);
		dict.TryGetString(RefPresetKey, out var value);
		_RefPreset = new GDEPresetData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Des = GDEDataManager.GetString(_key, DesKey, _Des);
		_RefPreset = GDEDataManager.GetCustom(_key, RefPresetKey, _RefPreset);
	}

	public GDEStartingPartyData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEStartingPartyData(key)
		{
			Name = Name,
			Des = Des,
			RefPreset = RefPreset
		};
	}

	public GDEStartingPartyData DeepClone()
	{
		GDEStartingPartyData gDEStartingPartyData = ShallowClone();
		gDEStartingPartyData.RefPreset = RefPreset.DeepClone();
		return gDEStartingPartyData;
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_Des()
	{
		GDEDataManager.ResetToDefault(_key, DesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DesKey, out _Des, _key);
	}

	public void Reset_RefPreset()
	{
		GDEDataManager.ResetToDefault(_key, RefPresetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(RefPresetKey, out var value);
		_RefPreset = new GDEPresetData(value);
		RefPreset.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, RefPresetKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, DesKey);
		Reset_RefPreset();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
