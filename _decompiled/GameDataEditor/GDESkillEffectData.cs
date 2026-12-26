using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDESkillEffectData : IGDEData
{
	private static string SchemaName = "SkillEffect";

	private static string ForceHealKey = "ForceHeal";

	private bool _ForceHeal;

	private static string ChainHealKey = "ChainHeal";

	private bool _ChainHeal;

	private static string DMG_PerKey = "DMG_Per";

	private int _DMG_Per;

	private static string DMG_BaseKey = "DMG_Base";

	private int _DMG_Base;

	private static string HEAL_PerKey = "HEAL_Per";

	private int _HEAL_Per;

	private static string HEAL_BaseKey = "HEAL_Base";

	private int _HEAL_Base;

	private static string CRIKey = "CRI";

	private int _CRI;

	private static string HITKey = "HIT";

	private int _HIT;

	private static string APKey = "AP";

	private int _AP;

	private static string HEAL_MaxHpPerKey = "HEAL_MaxHpPer";

	private int _HEAL_MaxHpPer;

	private static string HorrorKey = "Horror";

	private int _Horror;

	private static string BuffPlusTagPerKey = "BuffPlusTagPer";

	public List<int> BuffPlusTagPer;

	private static string BuffsKey = "Buffs";

	public List<GDEBuffData> Buffs;

	public bool ForceHeal
	{
		get
		{
			return _ForceHeal;
		}
		set
		{
			if (_ForceHeal != value)
			{
				_ForceHeal = value;
				GDEDataManager.SetBool(_key, ForceHealKey, _ForceHeal);
			}
		}
	}

	public bool ChainHeal
	{
		get
		{
			return _ChainHeal;
		}
		set
		{
			if (_ChainHeal != value)
			{
				_ChainHeal = value;
				GDEDataManager.SetBool(_key, ChainHealKey, _ChainHeal);
			}
		}
	}

	public int DMG_Per
	{
		get
		{
			return _DMG_Per;
		}
		set
		{
			if (_DMG_Per != value)
			{
				_DMG_Per = value;
				GDEDataManager.SetInt(_key, DMG_PerKey, _DMG_Per);
			}
		}
	}

	public int DMG_Base
	{
		get
		{
			return _DMG_Base;
		}
		set
		{
			if (_DMG_Base != value)
			{
				_DMG_Base = value;
				GDEDataManager.SetInt(_key, DMG_BaseKey, _DMG_Base);
			}
		}
	}

	public int HEAL_Per
	{
		get
		{
			return _HEAL_Per;
		}
		set
		{
			if (_HEAL_Per != value)
			{
				_HEAL_Per = value;
				GDEDataManager.SetInt(_key, HEAL_PerKey, _HEAL_Per);
			}
		}
	}

	public int HEAL_Base
	{
		get
		{
			return _HEAL_Base;
		}
		set
		{
			if (_HEAL_Base != value)
			{
				_HEAL_Base = value;
				GDEDataManager.SetInt(_key, HEAL_BaseKey, _HEAL_Base);
			}
		}
	}

	public int CRI
	{
		get
		{
			return _CRI;
		}
		set
		{
			if (_CRI != value)
			{
				_CRI = value;
				GDEDataManager.SetInt(_key, CRIKey, _CRI);
			}
		}
	}

	public int HIT
	{
		get
		{
			return _HIT;
		}
		set
		{
			if (_HIT != value)
			{
				_HIT = value;
				GDEDataManager.SetInt(_key, HITKey, _HIT);
			}
		}
	}

	public int AP
	{
		get
		{
			return _AP;
		}
		set
		{
			if (_AP != value)
			{
				_AP = value;
				GDEDataManager.SetInt(_key, APKey, _AP);
			}
		}
	}

	public int HEAL_MaxHpPer
	{
		get
		{
			return _HEAL_MaxHpPer;
		}
		set
		{
			if (_HEAL_MaxHpPer != value)
			{
				_HEAL_MaxHpPer = value;
				GDEDataManager.SetInt(_key, HEAL_MaxHpPerKey, _HEAL_MaxHpPer);
			}
		}
	}

	public int Horror
	{
		get
		{
			return _Horror;
		}
		set
		{
			if (_Horror != value)
			{
				_Horror = value;
				GDEDataManager.SetInt(_key, HorrorKey, _Horror);
			}
		}
	}

	public void Set_BuffPlusTagPer()
	{
		GDEDataManager.SetIntList(_key, BuffPlusTagPerKey, BuffPlusTagPer);
	}

	public void Set_Buffs()
	{
		GDEDataManager.SetCustomList(_key, BuffsKey, Buffs);
	}

	public GDESkillEffectData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SkillEffect");
		dictionary.Merge(true, ForceHeal.ToGDEDict(ForceHealKey));
		dictionary.Merge(true, ChainHeal.ToGDEDict(ChainHealKey));
		dictionary.Merge(true, DMG_Per.ToGDEDict(DMG_PerKey));
		dictionary.Merge(true, DMG_Base.ToGDEDict(DMG_BaseKey));
		dictionary.Merge(true, HEAL_Per.ToGDEDict(HEAL_PerKey));
		dictionary.Merge(true, HEAL_Base.ToGDEDict(HEAL_BaseKey));
		dictionary.Merge(true, CRI.ToGDEDict(CRIKey));
		dictionary.Merge(true, HIT.ToGDEDict(HITKey));
		dictionary.Merge(true, AP.ToGDEDict(APKey));
		dictionary.Merge(true, HEAL_MaxHpPer.ToGDEDict(HEAL_MaxHpPerKey));
		dictionary.Merge(true, Horror.ToGDEDict(HorrorKey));
		dictionary.Merge(true, BuffPlusTagPer.ToGDEDict(BuffPlusTagPerKey));
		dictionary.Merge(true, Buffs.ToGDEDict(BuffsKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		if (Buffs != null)
		{
			for (int i = 0; i < Buffs.Count; i++)
			{
				GDEDataManager.UpdateItem(Buffs[i], rebuildKeyList);
				Buffs[i].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(ForceHealKey, out _ForceHeal, _key);
		dict.TryGetBool(ChainHealKey, out _ChainHeal, _key);
		dict.TryGetInt(DMG_PerKey, out _DMG_Per, _key);
		dict.TryGetInt(DMG_BaseKey, out _DMG_Base, _key);
		dict.TryGetInt(HEAL_PerKey, out _HEAL_Per, _key);
		dict.TryGetInt(HEAL_BaseKey, out _HEAL_Base, _key);
		dict.TryGetInt(CRIKey, out _CRI, _key);
		dict.TryGetInt(HITKey, out _HIT, _key);
		dict.TryGetInt(APKey, out _AP, _key);
		dict.TryGetInt(HEAL_MaxHpPerKey, out _HEAL_MaxHpPer, _key);
		dict.TryGetInt(HorrorKey, out _Horror, _key);
		dict.TryGetIntList(BuffPlusTagPerKey, out BuffPlusTagPer);
		dict.TryGetCustomList(BuffsKey, out Buffs);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_ForceHeal = GDEDataManager.GetBool(_key, ForceHealKey, _ForceHeal);
		_ChainHeal = GDEDataManager.GetBool(_key, ChainHealKey, _ChainHeal);
		_DMG_Per = GDEDataManager.GetInt(_key, DMG_PerKey, _DMG_Per);
		_DMG_Base = GDEDataManager.GetInt(_key, DMG_BaseKey, _DMG_Base);
		_HEAL_Per = GDEDataManager.GetInt(_key, HEAL_PerKey, _HEAL_Per);
		_HEAL_Base = GDEDataManager.GetInt(_key, HEAL_BaseKey, _HEAL_Base);
		_CRI = GDEDataManager.GetInt(_key, CRIKey, _CRI);
		_HIT = GDEDataManager.GetInt(_key, HITKey, _HIT);
		_AP = GDEDataManager.GetInt(_key, APKey, _AP);
		_HEAL_MaxHpPer = GDEDataManager.GetInt(_key, HEAL_MaxHpPerKey, _HEAL_MaxHpPer);
		_Horror = GDEDataManager.GetInt(_key, HorrorKey, _Horror);
		BuffPlusTagPer = GDEDataManager.GetIntList(_key, BuffPlusTagPerKey, BuffPlusTagPer);
		Buffs = GDEDataManager.GetCustomList(_key, BuffsKey, Buffs);
	}

	public GDESkillEffectData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDESkillEffectData gDESkillEffectData = new GDESkillEffectData(key);
		gDESkillEffectData.ForceHeal = ForceHeal;
		gDESkillEffectData.ChainHeal = ChainHeal;
		gDESkillEffectData.DMG_Per = DMG_Per;
		gDESkillEffectData.DMG_Base = DMG_Base;
		gDESkillEffectData.HEAL_Per = HEAL_Per;
		gDESkillEffectData.HEAL_Base = HEAL_Base;
		gDESkillEffectData.CRI = CRI;
		gDESkillEffectData.HIT = HIT;
		gDESkillEffectData.AP = AP;
		gDESkillEffectData.HEAL_MaxHpPer = HEAL_MaxHpPer;
		gDESkillEffectData.Horror = Horror;
		gDESkillEffectData.BuffPlusTagPer = new List<int>(BuffPlusTagPer);
		gDESkillEffectData.Set_BuffPlusTagPer();
		gDESkillEffectData.Buffs = new List<GDEBuffData>(Buffs);
		gDESkillEffectData.Set_Buffs();
		return gDESkillEffectData;
	}

	public GDESkillEffectData DeepClone()
	{
		GDESkillEffectData gDESkillEffectData = ShallowClone();
		gDESkillEffectData.Buffs = new List<GDEBuffData>();
		if (Buffs != null)
		{
			foreach (GDEBuffData buff in Buffs)
			{
				gDESkillEffectData.Buffs.Add(buff.DeepClone());
			}
		}
		gDESkillEffectData.Set_Buffs();
		return gDESkillEffectData;
	}

	public void Reset_ForceHeal()
	{
		GDEDataManager.ResetToDefault(_key, ForceHealKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ForceHealKey, out _ForceHeal, _key);
	}

	public void Reset_ChainHeal()
	{
		GDEDataManager.ResetToDefault(_key, ChainHealKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ChainHealKey, out _ChainHeal, _key);
	}

	public void Reset_DMG_Per()
	{
		GDEDataManager.ResetToDefault(_key, DMG_PerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(DMG_PerKey, out _DMG_Per, _key);
	}

	public void Reset_DMG_Base()
	{
		GDEDataManager.ResetToDefault(_key, DMG_BaseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(DMG_BaseKey, out _DMG_Base, _key);
	}

	public void Reset_HEAL_Per()
	{
		GDEDataManager.ResetToDefault(_key, HEAL_PerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(HEAL_PerKey, out _HEAL_Per, _key);
	}

	public void Reset_HEAL_Base()
	{
		GDEDataManager.ResetToDefault(_key, HEAL_BaseKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(HEAL_BaseKey, out _HEAL_Base, _key);
	}

	public void Reset_CRI()
	{
		GDEDataManager.ResetToDefault(_key, CRIKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(CRIKey, out _CRI, _key);
	}

	public void Reset_HIT()
	{
		GDEDataManager.ResetToDefault(_key, HITKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(HITKey, out _HIT, _key);
	}

	public void Reset_AP()
	{
		GDEDataManager.ResetToDefault(_key, APKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(APKey, out _AP, _key);
	}

	public void Reset_HEAL_MaxHpPer()
	{
		GDEDataManager.ResetToDefault(_key, HEAL_MaxHpPerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(HEAL_MaxHpPerKey, out _HEAL_MaxHpPer, _key);
	}

	public void Reset_Horror()
	{
		GDEDataManager.ResetToDefault(_key, HorrorKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(HorrorKey, out _Horror, _key);
	}

	public void Reset_BuffPlusTagPer()
	{
		GDEDataManager.ResetToDefault(_key, BuffPlusTagPerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetIntList(BuffPlusTagPerKey, out BuffPlusTagPer, _key);
	}

	public void Reset_Buffs()
	{
		GDEDataManager.ResetToDefault(_key, BuffsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(BuffsKey, out Buffs);
		Buffs = GDEDataManager.GetCustomList(_key, BuffsKey, Buffs);
		Buffs.ForEach(delegate(GDEBuffData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, DMG_PerKey);
		GDEDataManager.ResetToDefault(_key, DMG_BaseKey);
		GDEDataManager.ResetToDefault(_key, HEAL_PerKey);
		GDEDataManager.ResetToDefault(_key, HEAL_BaseKey);
		GDEDataManager.ResetToDefault(_key, BuffsKey);
		GDEDataManager.ResetToDefault(_key, CRIKey);
		GDEDataManager.ResetToDefault(_key, HITKey);
		GDEDataManager.ResetToDefault(_key, APKey);
		GDEDataManager.ResetToDefault(_key, HEAL_MaxHpPerKey);
		GDEDataManager.ResetToDefault(_key, HorrorKey);
		GDEDataManager.ResetToDefault(_key, BuffPlusTagPerKey);
		GDEDataManager.ResetToDefault(_key, ForceHealKey);
		GDEDataManager.ResetToDefault(_key, ChainHealKey);
		Reset_Buffs();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
