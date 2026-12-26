using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDESkillUpgradeData : IGDEData
{
	private static string SchemaName = "SkillUpgrade";

	private static string DescKey = "Desc";

	private string _Desc;

	private static string ClassKey = "Class";

	private string _Class;

	private static string CharacterKey = "Character";

	private string _Character;

	public string Desc
	{
		get
		{
			return _Desc;
		}
		set
		{
			if (_Desc != value)
			{
				_Desc = value;
				GDEDataManager.SetString(_key, DescKey, _Desc);
			}
		}
	}

	public string Class
	{
		get
		{
			return _Class;
		}
		set
		{
			if (_Class != value)
			{
				_Class = value;
				GDEDataManager.SetString(_key, ClassKey, _Class);
			}
		}
	}

	public string Character
	{
		get
		{
			return _Character;
		}
		set
		{
			if (_Character != value)
			{
				_Character = value;
				GDEDataManager.SetString(_key, CharacterKey, _Character);
			}
		}
	}

	public GDESkillUpgradeData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SkillUpgrade");
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
		dictionary.Merge(true, Class.ToGDEDict(ClassKey));
		dictionary.Merge(true, Character.ToGDEDict(CharacterKey));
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
		dict.TryGetString(DescKey, out _Desc, _key);
		dict.TryGetString(ClassKey, out _Class, _key);
		dict.TryGetString(CharacterKey, out _Character, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
		_Class = GDEDataManager.GetString(_key, ClassKey, _Class);
		_Character = GDEDataManager.GetString(_key, CharacterKey, _Character);
	}

	public GDESkillUpgradeData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDESkillUpgradeData(key)
		{
			Desc = Desc,
			Class = Class,
			Character = Character
		};
	}

	public GDESkillUpgradeData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Desc()
	{
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescKey, out _Desc, _key);
	}

	public void Reset_Class()
	{
		GDEDataManager.ResetToDefault(_key, ClassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ClassKey, out _Class, _key);
	}

	public void Reset_Character()
	{
		GDEDataManager.ResetToDefault(_key, CharacterKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CharacterKey, out _Character, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.ResetToDefault(_key, ClassKey);
		GDEDataManager.ResetToDefault(_key, CharacterKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
