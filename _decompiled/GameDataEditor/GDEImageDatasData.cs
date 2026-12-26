using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEImageDatasData : IGDEData
{
	private static string SchemaName = "ImageDatas";

	private static string SpritesKey = "Sprites";

	public List<string> Sprites_Path = new List<string>();

	private List<Sprite> _Sprites;

	private List<Sprite> Sprites
	{
		get
		{
			return null;
		}
		set
		{
			if (_Sprites != value)
			{
				_Sprites = value;
			}
		}
	}

	public GDEImageDatasData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		return new Dictionary<string, object> { { "_gdeSchema", "ImageDatas" } };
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
		dict.TryGetStringList(SpritesKey, out Sprites_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Sprites_Path = ModInfo.GetSpriteListPath(_key, SpritesKey, Sprites_Path);
	}

	public GDEImageDatasData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEImageDatasData gDEImageDatasData = new GDEImageDatasData(key);
		GDEDataManager.Get(_key, out var _);
		gDEImageDatasData.Sprites_Path = Sprites_Path;
		return gDEImageDatasData;
	}

	public GDEImageDatasData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Sprites()
	{
		GDEDataManager.ResetToDefault(_key, SpritesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSpriteList(SpritesKey, out _Sprites, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, SpritesKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
