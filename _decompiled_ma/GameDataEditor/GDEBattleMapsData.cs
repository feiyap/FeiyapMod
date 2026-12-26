using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEBattleMapsData : IGDEData
{
	private static string SchemaName = "BattleMaps";

	private static string MapPrefabKey = "MapPrefab";

	private GameObject _MapPrefab;

	public string MapPrefab_Path;

	private GameObject MapPrefab
	{
		get
		{
			return null;
		}
		set
		{
			if (_MapPrefab != value)
			{
				_MapPrefab = value;
			}
		}
	}

	public GDEBattleMapsData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "BattleMaps" } };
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
		dict.TryGetString(MapPrefabKey, out MapPrefab_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		MapPrefab_Path = ModInfo.GetGameObjectPath(_key, MapPrefabKey, MapPrefab_Path);
	}

	public GDEBattleMapsData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEBattleMapsData gDEBattleMapsData = new GDEBattleMapsData(key);
		GDEDataManager.Get(_key, out var _);
		gDEBattleMapsData.MapPrefab_Path = MapPrefab_Path;
		return gDEBattleMapsData;
	}

	public GDEBattleMapsData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_MapPrefab()
	{
		GDEDataManager.ResetToDefault(_key, MapPrefabKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(MapPrefabKey, out _MapPrefab, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, MapPrefabKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
