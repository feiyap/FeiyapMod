using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEUnlockWindowData : IGDEData
{
	private static string SchemaName = "UnlockWindow";

	private static string UnlockStringKey = "UnlockString";

	private string _UnlockString;

	private static string UnlockSpriteKey = "UnlockSprite";

	private Sprite _UnlockSprite;

	public string UnlockSprite_Path;

	public string UnlockString
	{
		get
		{
			return _UnlockString;
		}
		set
		{
			if (_UnlockString != value)
			{
				_UnlockString = value;
				GDEDataManager.SetString(_key, UnlockStringKey, _UnlockString);
			}
		}
	}

	private Sprite UnlockSprite
	{
		get
		{
			return null;
		}
		set
		{
			if (_UnlockSprite != value)
			{
				_UnlockSprite = value;
			}
		}
	}

	public GDEUnlockWindowData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "UnlockWindow");
		dictionary.Merge(true, UnlockString.ToGDEDict(UnlockStringKey));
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
		dict.TryGetString(UnlockStringKey, out _UnlockString, _key);
		dict.TryGetString(UnlockSpriteKey, out UnlockSprite_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_UnlockString = GDEDataManager.GetString(_key, UnlockStringKey, _UnlockString);
		UnlockSprite_Path = ModInfo.GetSpritePath(_key, UnlockSpriteKey, UnlockSprite_Path);
	}

	public GDEUnlockWindowData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEUnlockWindowData obj = new GDEUnlockWindowData(key)
		{
			UnlockString = UnlockString
		};
		GDEDataManager.Get(_key, out var _);
		obj.UnlockSprite_Path = UnlockSprite_Path;
		return obj;
	}

	public GDEUnlockWindowData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_UnlockString()
	{
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(UnlockStringKey, out _UnlockString, _key);
	}

	public void Reset_UnlockSprite()
	{
		GDEDataManager.ResetToDefault(_key, UnlockSpriteKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(UnlockSpriteKey, out _UnlockSprite, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.ResetToDefault(_key, UnlockSpriteKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
