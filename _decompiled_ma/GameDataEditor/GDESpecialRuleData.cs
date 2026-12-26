using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDESpecialRuleData : IGDEData
{
	private static string SchemaName = "SpecialRule";

	private static string ExceptKey = "Except";

	private bool _Except;

	private static string DifficultyKey = "Difficulty";

	private int _Difficulty;

	private static string NameKey = "Name";

	private string _Name;

	private static string DescKey = "Desc";

	private string _Desc;

	private static string SimpleTextKey = "SimpleText";

	private string _SimpleText;

	private static string SubClassNameKey = "SubClassName";

	private string _SubClassName;

	private static string IconKey = "Icon";

	private Sprite _Icon;

	public string Icon_Path;

	private static string RewardCountKey = "RewardCount";

	public List<int> RewardCount;

	private static string RewardKey = "Reward";

	public List<string> Reward;

	public bool Except
	{
		get
		{
			return _Except;
		}
		set
		{
			if (_Except != value)
			{
				_Except = value;
				GDEDataManager.SetBool(_key, ExceptKey, _Except);
			}
		}
	}

	public int Difficulty
	{
		get
		{
			return _Difficulty;
		}
		set
		{
			if (_Difficulty != value)
			{
				_Difficulty = value;
				GDEDataManager.SetInt(_key, DifficultyKey, _Difficulty);
			}
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				_Name = value;
				GDEDataManager.SetString(_key, NameKey, _Name);
			}
		}
	}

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

	public string SimpleText
	{
		get
		{
			return _SimpleText;
		}
		set
		{
			if (_SimpleText != value)
			{
				_SimpleText = value;
				GDEDataManager.SetString(_key, SimpleTextKey, _SimpleText);
			}
		}
	}

	public string SubClassName
	{
		get
		{
			return _SubClassName;
		}
		set
		{
			if (_SubClassName != value)
			{
				_SubClassName = value;
				GDEDataManager.SetString(_key, SubClassNameKey, _SubClassName);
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

	public void Set_RewardCount()
	{
		GDEDataManager.SetIntList(_key, RewardCountKey, RewardCount);
	}

	public void Set_Reward()
	{
		GDEDataManager.SetStringList(_key, RewardKey, Reward);
	}

	public GDESpecialRuleData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SpecialRule");
		dictionary.Merge(true, Except.ToGDEDict(ExceptKey));
		dictionary.Merge(true, Difficulty.ToGDEDict(DifficultyKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
		dictionary.Merge(true, SimpleText.ToGDEDict(SimpleTextKey));
		dictionary.Merge(true, SubClassName.ToGDEDict(SubClassNameKey));
		dictionary.Merge(true, RewardCount.ToGDEDict(RewardCountKey));
		dictionary.Merge(true, Reward.ToGDEDict(RewardKey));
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
		dict.TryGetBool(ExceptKey, out _Except, _key);
		dict.TryGetInt(DifficultyKey, out _Difficulty, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(DescKey, out _Desc, _key);
		dict.TryGetString(SimpleTextKey, out _SimpleText, _key);
		dict.TryGetString(SubClassNameKey, out _SubClassName, _key);
		dict.TryGetString(IconKey, out Icon_Path);
		dict.TryGetIntList(RewardCountKey, out RewardCount);
		dict.TryGetStringList(RewardKey, out Reward);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Except = GDEDataManager.GetBool(_key, ExceptKey, _Except);
		_Difficulty = GDEDataManager.GetInt(_key, DifficultyKey, _Difficulty);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
		_SimpleText = GDEDataManager.GetString(_key, SimpleTextKey, _SimpleText);
		_SubClassName = GDEDataManager.GetString(_key, SubClassNameKey, _SubClassName);
		Icon_Path = ModInfo.GetSpritePath(_key, IconKey, Icon_Path);
		RewardCount = GDEDataManager.GetIntList(_key, RewardCountKey, RewardCount);
		Reward = GDEDataManager.GetStringList(_key, RewardKey, Reward);
	}

	public GDESpecialRuleData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDESpecialRuleData obj = new GDESpecialRuleData(key)
		{
			Except = Except,
			Difficulty = Difficulty,
			Name = Name,
			Desc = Desc,
			SimpleText = SimpleText,
			SubClassName = SubClassName
		};
		GDEDataManager.Get(_key, out var _);
		obj.Icon_Path = Icon_Path;
		obj.RewardCount = new List<int>(RewardCount);
		obj.Set_RewardCount();
		obj.Reward = new List<string>(Reward);
		obj.Set_Reward();
		return obj;
	}

	public GDESpecialRuleData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Except()
	{
		GDEDataManager.ResetToDefault(_key, ExceptKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ExceptKey, out _Except, _key);
	}

	public void Reset_Difficulty()
	{
		GDEDataManager.ResetToDefault(_key, DifficultyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(DifficultyKey, out _Difficulty, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_Desc()
	{
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescKey, out _Desc, _key);
	}

	public void Reset_SimpleText()
	{
		GDEDataManager.ResetToDefault(_key, SimpleTextKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SimpleTextKey, out _SimpleText, _key);
	}

	public void Reset_SubClassName()
	{
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SubClassNameKey, out _SubClassName, _key);
	}

	public void Reset_Icon()
	{
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IconKey, out _Icon, _key);
	}

	public void Reset_RewardCount()
	{
		GDEDataManager.ResetToDefault(_key, RewardCountKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetIntList(RewardCountKey, out RewardCount, _key);
	}

	public void Reset_Reward()
	{
		GDEDataManager.ResetToDefault(_key, RewardKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(RewardKey, out Reward, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.ResetToDefault(_key, DifficultyKey);
		GDEDataManager.ResetToDefault(_key, SimpleTextKey);
		GDEDataManager.ResetToDefault(_key, RewardKey);
		GDEDataManager.ResetToDefault(_key, RewardCountKey);
		GDEDataManager.ResetToDefault(_key, ExceptKey);
		GDEDataManager.ResetToDefault(_key, SubClassNameKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
