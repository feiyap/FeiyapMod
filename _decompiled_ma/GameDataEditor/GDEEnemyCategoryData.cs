using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEEnemyCategoryData : IGDEData
{
	private static string SchemaName = "EnemyCategory";

	public GDEEnemyCategoryData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "EnemyCategory" } };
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
		}
		else
		{
			LoadFromSavedData(dataKey);
		}
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
	}

	public GDEEnemyCategoryData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDEEnemyCategoryData(key);
	}

	public GDEEnemyCategoryData DeepClone()
	{
		return ShallowClone();
	}

	public void ResetAll()
	{
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
