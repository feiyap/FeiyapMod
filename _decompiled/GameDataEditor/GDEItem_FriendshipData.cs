using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_FriendshipData : IGDEData
{
	private static string SchemaName = "Item_Friendship";

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string IconKey = "Icon";

	private Sprite _Icon;

	public string Icon_Path;

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				GDEDataManager.SetString(_key, nameKey, _name);
			}
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			if (_Description != value)
			{
				_Description = value;
				GDEDataManager.SetString(_key, DescriptionKey, _Description);
			}
		}
	}

	private Sprite Icon
	{
		get
		{
			return null;
		}
		set
		{
			if (_Icon != value)
			{
				_Icon = value;
			}
		}
	}

	public GDEItem_FriendshipData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Friendship");
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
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
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(IconKey, out Icon_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		Icon_Path = ModInfo.GetSpritePath(_key, IconKey, Icon_Path);
	}

	public GDEItem_FriendshipData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_FriendshipData obj = new GDEItem_FriendshipData(key)
		{
			name = name,
			Description = Description
		};
		GDEDataManager.Get(_key, out var _);
		obj.Icon_Path = Icon_Path;
		return obj;
	}

	public GDEItem_FriendshipData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_name()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(nameKey, out _name, _key);
	}

	public void Reset_Description()
	{
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescriptionKey, out _Description, _key);
	}

	public void Reset_Icon()
	{
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IconKey, out _Icon, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
