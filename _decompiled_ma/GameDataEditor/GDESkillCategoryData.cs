using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDESkillCategoryData : IGDEData
{
	private static string SchemaName = "SkillCategory";

	public GDESkillCategoryData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "SkillCategory" } };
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

	public GDESkillCategoryData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDESkillCategoryData(key);
	}

	public GDESkillCategoryData DeepClone()
	{
		return ShallowClone();
	}

	public void ResetAll()
	{
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
