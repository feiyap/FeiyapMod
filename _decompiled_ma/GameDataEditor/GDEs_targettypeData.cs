using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEs_targettypeData : IGDEData
{
	private static string SchemaName = "s_targettype";

	private static string EXITKey = "EXIT";

	private bool _EXIT;

	public bool EXIT
	{
		get
		{
			return _EXIT;
		}
		set
		{
			if (_EXIT != value)
			{
				_EXIT = value;
				GDEDataManager.SetBool(_key, EXITKey, _EXIT);
			}
		}
	}

	public GDEs_targettypeData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "s_targettype");
		dictionary.Merge(true, EXIT.ToGDEDict(EXITKey));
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
		dict.TryGetBool(EXITKey, out _EXIT, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_EXIT = GDEDataManager.GetBool(_key, EXITKey, _EXIT);
	}

	public GDEs_targettypeData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEs_targettypeData(key)
		{
			EXIT = EXIT
		};
	}

	public GDEs_targettypeData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_EXIT()
	{
		GDEDataManager.ResetToDefault(_key, EXITKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(EXITKey, out _EXIT, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, EXITKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
