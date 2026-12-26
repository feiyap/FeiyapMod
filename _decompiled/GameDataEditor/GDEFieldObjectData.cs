using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEFieldObjectData : IGDEData
{
	private static string SchemaName = "FieldObject";

	private static string RareKey = "Rare";

	private bool _Rare;

	private static string NameKey = "Name";

	private string _Name;

	private static string DescKey = "Desc";

	private string _Desc;

	private static string ScriptKey = "Script";

	private string _Script;

	private static string ObjectKey = "Object";

	private GameObject _Object;

	public string Object_Path;

	private static string Object2Key = "Object2";

	private GameObject _Object2;

	public string Object2_Path;

	private static string Object3Key = "Object3";

	private GameObject _Object3;

	public string Object3_Path;

	private static string Object4Key = "Object4";

	private GameObject _Object4;

	public string Object4_Path;

	public bool Rare
	{
		get
		{
			return _Rare;
		}
		set
		{
			if (_Rare != value)
			{
				_Rare = value;
				GDEDataManager.SetBool(_key, RareKey, _Rare);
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

	public string Script
	{
		get
		{
			return _Script;
		}
		set
		{
			if (_Script != value)
			{
				_Script = value;
				GDEDataManager.SetString(_key, ScriptKey, _Script);
			}
		}
	}

	private GameObject Object
	{
		get
		{
			return null;
		}
		set
		{
			if (_Object != value)
			{
				_Object = value;
			}
		}
	}

	private GameObject Object2
	{
		get
		{
			return null;
		}
		set
		{
			if (_Object2 != value)
			{
				_Object2 = value;
			}
		}
	}

	private GameObject Object3
	{
		get
		{
			return null;
		}
		set
		{
			if (_Object3 != value)
			{
				_Object3 = value;
			}
		}
	}

	private GameObject Object4
	{
		get
		{
			return null;
		}
		set
		{
			if (_Object4 != value)
			{
				_Object4 = value;
			}
		}
	}

	public GDEFieldObjectData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "FieldObject");
		dictionary.Merge(true, Rare.ToGDEDict(RareKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
		dictionary.Merge(true, Script.ToGDEDict(ScriptKey));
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
		dict.TryGetBool(RareKey, out _Rare, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(DescKey, out _Desc, _key);
		dict.TryGetString(ScriptKey, out _Script, _key);
		dict.TryGetString(ObjectKey, out Object_Path);
		dict.TryGetString(Object2Key, out Object2_Path);
		dict.TryGetString(Object3Key, out Object3_Path);
		dict.TryGetString(Object4Key, out Object4_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Rare = GDEDataManager.GetBool(_key, RareKey, _Rare);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
		_Script = GDEDataManager.GetString(_key, ScriptKey, _Script);
		Object_Path = ModInfo.GetGameObjectPath(_key, ObjectKey, Object_Path);
		Object2_Path = ModInfo.GetGameObjectPath(_key, Object2Key, Object2_Path);
		Object3_Path = ModInfo.GetGameObjectPath(_key, Object3Key, Object3_Path);
		Object4_Path = ModInfo.GetGameObjectPath(_key, Object4Key, Object4_Path);
	}

	public GDEFieldObjectData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEFieldObjectData obj = new GDEFieldObjectData(key)
		{
			Rare = Rare,
			Name = Name,
			Desc = Desc,
			Script = Script
		};
		GDEDataManager.Get(_key, out var _);
		obj.Object_Path = Object_Path;
		obj.Object2_Path = Object2_Path;
		obj.Object3_Path = Object3_Path;
		obj.Object4_Path = Object4_Path;
		return obj;
	}

	public GDEFieldObjectData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Rare()
	{
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(RareKey, out _Rare, _key);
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

	public void Reset_Script()
	{
		GDEDataManager.ResetToDefault(_key, ScriptKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ScriptKey, out _Script, _key);
	}

	public void Reset_Object()
	{
		GDEDataManager.ResetToDefault(_key, ObjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(ObjectKey, out _Object, _key);
	}

	public void Reset_Object2()
	{
		GDEDataManager.ResetToDefault(_key, Object2Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(Object2Key, out _Object2, _key);
	}

	public void Reset_Object3()
	{
		GDEDataManager.ResetToDefault(_key, Object3Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(Object3Key, out _Object3, _key);
	}

	public void Reset_Object4()
	{
		GDEDataManager.ResetToDefault(_key, Object4Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(Object4Key, out _Object4, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, ObjectKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.ResetToDefault(_key, Object2Key);
		GDEDataManager.ResetToDefault(_key, ScriptKey);
		GDEDataManager.ResetToDefault(_key, Object3Key);
		GDEDataManager.ResetToDefault(_key, Object4Key);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
