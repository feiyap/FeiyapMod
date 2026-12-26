using System.Collections.Generic;
using GameDataEditor;

namespace ChronoArkMod;

public abstract class GDECustomSchemaData : IGDEData
{
	public Dictionary<string, object> gdata = new Dictionary<string, object>();

	public abstract string Schema { get; }

	public GDECustomSchemaData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(Schema, key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", Schema);
		dictionary.Merge(gdata);
		return dictionary;
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		LoadCustomGdata();
	}

	public abstract void LoadCustomGdata();
}
