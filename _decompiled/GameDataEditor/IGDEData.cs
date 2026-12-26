using System.Collections.Generic;

namespace GameDataEditor;

public abstract class IGDEData
{
	protected string _key;

	public string OriginalKey;

	public string Key
	{
		get
		{
			return _key;
		}
		private set
		{
			_key = value;
		}
	}

	public IGDEData()
	{
		_key = string.Empty;
	}

	public IGDEData(string key)
	{
		if (GDEDataManager.Get(key, out var data))
		{
			LoadFromDict(key, data);
		}
		else
		{
			LoadFromSavedData(key);
		}
	}

	public abstract void LoadFromDict(string key, Dictionary<string, object> dict);

	public abstract void LoadFromSavedData(string key);

	public virtual void UpdateCustomItems(bool rebuildKeyList)
	{
	}

	public virtual Dictionary<string, object> SaveToDict()
	{
		return null;
	}
}
