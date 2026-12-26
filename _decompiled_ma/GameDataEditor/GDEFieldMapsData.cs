using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEFieldMapsData : IGDEData
{
	private static string SchemaName = "FieldMaps";

	private static string MapKey = "Map";

	private GameObject _Map;

	public string Map_Path;

	private GameObject Map
	{
		get
		{
			return null;
		}
		set
		{
			if (_Map != value)
			{
				_Map = value;
			}
		}
	}

	public GDEFieldMapsData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "FieldMaps" } };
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
		dict.TryGetString(MapKey, out Map_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Map_Path = ModInfo.GetGameObjectPath(_key, MapKey, Map_Path);
	}

	public GDEFieldMapsData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEFieldMapsData gDEFieldMapsData = new GDEFieldMapsData(key);
		GDEDataManager.Get(_key, out var _);
		gDEFieldMapsData.Map_Path = Map_Path;
		return gDEFieldMapsData;
	}

	public GDEFieldMapsData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Map()
	{
		GDEDataManager.ResetToDefault(_key, MapKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(MapKey, out _Map, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, MapKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
