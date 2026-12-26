using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEItemClassData : IGDEData
{
	private static string SchemaName = "ItemClass";

	private static string DummyKey = "Dummy";

	private bool _Dummy;

	public bool Dummy
	{
		get
		{
			return _Dummy;
		}
		set
		{
			if (_Dummy != value)
			{
				_Dummy = value;
				GDEDataManager.SetBool(_key, DummyKey, _Dummy);
			}
		}
	}

	public GDEItemClassData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "ItemClass");
		dictionary.Merge(true, Dummy.ToGDEDict(DummyKey));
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
		dict.TryGetBool(DummyKey, out _Dummy, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Dummy = GDEDataManager.GetBool(_key, DummyKey, _Dummy);
	}

	public GDEItemClassData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEItemClassData(key)
		{
			Dummy = Dummy
		};
	}

	public GDEItemClassData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Dummy()
	{
		GDEDataManager.ResetToDefault(_key, DummyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DummyKey, out _Dummy, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, DummyKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
