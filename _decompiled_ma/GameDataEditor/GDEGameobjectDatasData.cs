using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEGameobjectDatasData : IGDEData
{
	private static string SchemaName = "GameobjectDatas";

	private static string GameobjectKey = "Gameobject";

	private GameObject _Gameobject;

	public string Gameobject_Path;

	private GameObject Gameobject
	{
		get
		{
			return null;
		}
		set
		{
			if (_Gameobject != value)
			{
				_Gameobject = value;
			}
		}
	}

	public GDEGameobjectDatasData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "GameobjectDatas" } };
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
		dict.TryGetString(GameobjectKey, out Gameobject_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Gameobject_Path = ModInfo.GetGameObjectPath(_key, GameobjectKey, Gameobject_Path);
	}

	public GDEGameobjectDatasData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEGameobjectDatasData gDEGameobjectDatasData = new GDEGameobjectDatasData(key);
		GDEDataManager.Get(_key, out var _);
		gDEGameobjectDatasData.Gameobject_Path = Gameobject_Path;
		return gDEGameobjectDatasData;
	}

	public GDEGameobjectDatasData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Gameobject()
	{
		GDEDataManager.ResetToDefault(_key, GameobjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(GameobjectKey, out _Gameobject, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, GameobjectKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
