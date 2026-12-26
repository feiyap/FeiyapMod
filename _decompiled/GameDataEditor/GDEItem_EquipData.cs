using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_EquipData : IGDEData
{
	private static string SchemaName = "Item_Equip";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string OffKey = "Off";

	private bool _Off;

	private static string SpecialUnlockKey = "SpecialUnlock";

	private bool _SpecialUnlock;

	private static string NoDropKey = "NoDrop";

	private bool _NoDrop;

	private static string TimeMoneyPriceKey = "TimeMoneyPrice";

	private int _TimeMoneyPrice;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string Equip_ScriptKey = "Equip_Script";

	private string _Equip_Script;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

	private static string ItemclassKey = "Itemclass";

	private GDEItemClassData _Itemclass;

	private static string EquipSkillKey = "EquipSkill";

	public List<GDESkillData> EquipSkill;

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

	public bool Off
	{
		get
		{
			return _Off;
		}
		set
		{
			if (_Off != value)
			{
				_Off = value;
				GDEDataManager.SetBool(_key, OffKey, _Off);
			}
		}
	}

	public bool SpecialUnlock
	{
		get
		{
			return _SpecialUnlock;
		}
		set
		{
			if (_SpecialUnlock != value)
			{
				_SpecialUnlock = value;
				GDEDataManager.SetBool(_key, SpecialUnlockKey, _SpecialUnlock);
			}
		}
	}

	public bool NoDrop
	{
		get
		{
			return _NoDrop;
		}
		set
		{
			if (_NoDrop != value)
			{
				_NoDrop = value;
				GDEDataManager.SetBool(_key, NoDropKey, _NoDrop);
			}
		}
	}

	public int TimeMoneyPrice
	{
		get
		{
			return _TimeMoneyPrice;
		}
		set
		{
			if (_TimeMoneyPrice != value)
			{
				_TimeMoneyPrice = value;
				GDEDataManager.SetInt(_key, TimeMoneyPriceKey, _TimeMoneyPrice);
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

	public string Equip_Script
	{
		get
		{
			return _Equip_Script;
		}
		set
		{
			if (_Equip_Script != value)
			{
				_Equip_Script = value;
				GDEDataManager.SetString(_key, Equip_ScriptKey, _Equip_Script);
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

	public GDEItemClassData Itemclass
	{
		get
		{
			return _Itemclass;
		}
		set
		{
			if (_Itemclass != value)
			{
				_Itemclass = value;
				GDEDataManager.SetCustom(_key, ItemclassKey, _Itemclass);
			}
		}
	}

	public void Set_EquipSkill()
	{
		GDEDataManager.SetCustomList(_key, EquipSkillKey, EquipSkill);
	}

	public GDEItem_EquipData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Equip");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, Off.ToGDEDict(OffKey));
		dictionary.Merge(true, SpecialUnlock.ToGDEDict(SpecialUnlockKey));
		dictionary.Merge(true, NoDrop.ToGDEDict(NoDropKey));
		dictionary.Merge(true, TimeMoneyPrice.ToGDEDict(TimeMoneyPriceKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, Equip_Script.ToGDEDict(Equip_ScriptKey));
		dictionary.Merge(true, Itemclass.ToGDEDict(ItemclassKey));
		dictionary.Merge(true, EquipSkill.ToGDEDict(EquipSkillKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Itemclass, rebuildKeyList);
		Itemclass.UpdateCustomItems(rebuildKeyList);
		if (EquipSkill != null)
		{
			for (int i = 0; i < EquipSkill.Count; i++)
			{
				GDEDataManager.UpdateItem(EquipSkill[i], rebuildKeyList);
				EquipSkill[i].UpdateCustomItems(rebuildKeyList);
			}
		}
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
		dict.TryGetBool(OffKey, out _Off, _key);
		dict.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
		dict.TryGetBool(NoDropKey, out _NoDrop, _key);
		dict.TryGetInt(TimeMoneyPriceKey, out _TimeMoneyPrice, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(Equip_ScriptKey, out _Equip_Script, _key);
		dict.TryGetString(imageKey, out image_Path);
		dict.TryGetString(ItemclassKey, out var value);
		_Itemclass = new GDEItemClassData(value);
		dict.TryGetCustomList(EquipSkillKey, out EquipSkill);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_Off = GDEDataManager.GetBool(_key, OffKey, _Off);
		_SpecialUnlock = GDEDataManager.GetBool(_key, SpecialUnlockKey, _SpecialUnlock);
		_NoDrop = GDEDataManager.GetBool(_key, NoDropKey, _NoDrop);
		_TimeMoneyPrice = GDEDataManager.GetInt(_key, TimeMoneyPriceKey, _TimeMoneyPrice);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_Equip_Script = GDEDataManager.GetString(_key, Equip_ScriptKey, _Equip_Script);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
		_Itemclass = GDEDataManager.GetCustom(_key, ItemclassKey, _Itemclass);
		EquipSkill = GDEDataManager.GetCustomList(_key, EquipSkillKey, EquipSkill);
	}

	public GDEItem_EquipData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_EquipData obj = new GDEItem_EquipData(key)
		{
			Lock = Lock,
			Off = Off,
			SpecialUnlock = SpecialUnlock,
			NoDrop = NoDrop,
			TimeMoneyPrice = TimeMoneyPrice,
			name = name,
			Description = Description,
			Equip_Script = Equip_Script
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		obj.Itemclass = Itemclass;
		obj.EquipSkill = new List<GDESkillData>(EquipSkill);
		obj.Set_EquipSkill();
		return obj;
	}

	public GDEItem_EquipData DeepClone()
	{
		GDEItem_EquipData gDEItem_EquipData = ShallowClone();
		gDEItem_EquipData.Itemclass = Itemclass.DeepClone();
		gDEItem_EquipData.EquipSkill = new List<GDESkillData>();
		if (EquipSkill != null)
		{
			foreach (GDESkillData item in EquipSkill)
			{
				gDEItem_EquipData.EquipSkill.Add(item.DeepClone());
			}
		}
		gDEItem_EquipData.Set_EquipSkill();
		return gDEItem_EquipData;
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_Off()
	{
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(OffKey, out _Off, _key);
	}

	public void Reset_SpecialUnlock()
	{
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
	}

	public void Reset_NoDrop()
	{
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NoDropKey, out _NoDrop, _key);
	}

	public void Reset_TimeMoneyPrice()
	{
		GDEDataManager.ResetToDefault(_key, TimeMoneyPriceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(TimeMoneyPriceKey, out _TimeMoneyPrice, _key);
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

	public void Reset_Equip_Script()
	{
		GDEDataManager.ResetToDefault(_key, Equip_ScriptKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Equip_ScriptKey, out _Equip_Script, _key);
	}

	public void Reset_image()
	{
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(imageKey, out _image, _key);
	}

	public void Reset_Itemclass()
	{
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ItemclassKey, out var value);
		_Itemclass = new GDEItemClassData(value);
		Itemclass.ResetAll();
	}

	public void Reset_EquipSkill()
	{
		GDEDataManager.ResetToDefault(_key, EquipSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EquipSkillKey, out EquipSkill);
		EquipSkill = GDEDataManager.GetCustomList(_key, EquipSkillKey, EquipSkill);
		EquipSkill.ForEach(delegate(GDESkillData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, Equip_ScriptKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, TimeMoneyPriceKey);
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		GDEDataManager.ResetToDefault(_key, EquipSkillKey);
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		Reset_Itemclass();
		Reset_EquipSkill();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
