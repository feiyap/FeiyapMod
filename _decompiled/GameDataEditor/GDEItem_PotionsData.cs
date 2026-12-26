using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_PotionsData : IGDEData
{
	private static string SchemaName = "Item_Potions";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string PotionValueKey = "PotionValue";

	private int _PotionValue;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

	private static string BattleUseKey = "BattleUse";

	private GDESkillData _BattleUse;

	public bool Lock
	{
		get
		{
			return _Lock;
		}
		set
		{
			if (_Lock != value)
			{
				_Lock = value;
				GDEDataManager.SetBool(_key, LockKey, _Lock);
			}
		}
	}

	public int PotionValue
	{
		get
		{
			return _PotionValue;
		}
		set
		{
			if (_PotionValue != value)
			{
				_PotionValue = value;
				GDEDataManager.SetInt(_key, PotionValueKey, _PotionValue);
			}
		}
	}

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

	private Sprite image
	{
		get
		{
			return null;
		}
		set
		{
			if (_image != value)
			{
				_image = value;
			}
		}
	}

	public GDESkillData BattleUse
	{
		get
		{
			return _BattleUse;
		}
		set
		{
			if (_BattleUse != value)
			{
				_BattleUse = value;
				GDEDataManager.SetCustom(_key, BattleUseKey, _BattleUse);
			}
		}
	}

	public GDEItem_PotionsData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Potions");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, PotionValue.ToGDEDict(PotionValueKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, BattleUse.ToGDEDict(BattleUseKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(BattleUse, rebuildKeyList);
		BattleUse.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetInt(PotionValueKey, out _PotionValue, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(imageKey, out image_Path);
		dict.TryGetString(BattleUseKey, out var value);
		_BattleUse = new GDESkillData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_PotionValue = GDEDataManager.GetInt(_key, PotionValueKey, _PotionValue);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
		_BattleUse = GDEDataManager.GetCustom(_key, BattleUseKey, _BattleUse);
	}

	public GDEItem_PotionsData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_PotionsData obj = new GDEItem_PotionsData(key)
		{
			Lock = Lock,
			PotionValue = PotionValue,
			name = name,
			Description = Description
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		obj.BattleUse = BattleUse;
		return obj;
	}

	public GDEItem_PotionsData DeepClone()
	{
		GDEItem_PotionsData gDEItem_PotionsData = ShallowClone();
		gDEItem_PotionsData.BattleUse = BattleUse.DeepClone();
		return gDEItem_PotionsData;
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_PotionValue()
	{
		GDEDataManager.ResetToDefault(_key, PotionValueKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PotionValueKey, out _PotionValue, _key);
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

	public void Reset_image()
	{
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(imageKey, out _image, _key);
	}

	public void Reset_BattleUse()
	{
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleUseKey, out var value);
		_BattleUse = new GDESkillData(value);
		BattleUse.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, BattleUseKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, PotionValueKey);
		Reset_BattleUse();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
