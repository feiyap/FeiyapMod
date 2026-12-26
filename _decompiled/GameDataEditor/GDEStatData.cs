using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEStatData : IGDEData
{
	private static string maxhpKey = "maxhp";

	private int _maxhp;

	private static string atkKey = "atk";

	private int _atk;

	private static string defKey = "def";

	private int _def;

	private static string criKey = "cri";

	private int _cri;

	private static string dodgeKey = "dodge";

	private int _dodge;

	private static string hitKey = "hit";

	private int _hit;

	private static string spdKey = "spd";

	private int _spd;

	private static string apregenKey = "apregen";

	private int _apregen;

	public int maxhp
	{
		get
		{
			return _maxhp;
		}
		set
		{
			if (_maxhp != value)
			{
				_maxhp = value;
				GDEDataManager.SetInt(_key, maxhpKey, _maxhp);
			}
		}
	}

	public int atk
	{
		get
		{
			return _atk;
		}
		set
		{
			if (_atk != value)
			{
				_atk = value;
				GDEDataManager.SetInt(_key, atkKey, _atk);
			}
		}
	}

	public int def
	{
		get
		{
			return _def;
		}
		set
		{
			if (_def != value)
			{
				_def = value;
				GDEDataManager.SetInt(_key, defKey, _def);
			}
		}
	}

	public int cri
	{
		get
		{
			return _cri;
		}
		set
		{
			if (_cri != value)
			{
				_cri = value;
				GDEDataManager.SetInt(_key, criKey, _cri);
			}
		}
	}

	public int dodge
	{
		get
		{
			return _dodge;
		}
		set
		{
			if (_dodge != value)
			{
				_dodge = value;
				GDEDataManager.SetInt(_key, dodgeKey, _dodge);
			}
		}
	}

	public int hit
	{
		get
		{
			return _hit;
		}
		set
		{
			if (_hit != value)
			{
				_hit = value;
				GDEDataManager.SetInt(_key, hitKey, _hit);
			}
		}
	}

	public int spd
	{
		get
		{
			return _spd;
		}
		set
		{
			if (_spd != value)
			{
				_spd = value;
				GDEDataManager.SetInt(_key, spdKey, _spd);
			}
		}
	}

	public int apregen
	{
		get
		{
			return _apregen;
		}
		set
		{
			if (_apregen != value)
			{
				_apregen = value;
				GDEDataManager.SetInt(_key, apregenKey, _apregen);
			}
		}
	}

	public GDEStatData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Stat");
		dictionary.Merge(true, maxhp.ToGDEDict(maxhpKey));
		dictionary.Merge(true, atk.ToGDEDict(atkKey));
		dictionary.Merge(true, def.ToGDEDict(defKey));
		dictionary.Merge(true, cri.ToGDEDict(criKey));
		dictionary.Merge(true, dodge.ToGDEDict(dodgeKey));
		dictionary.Merge(true, hit.ToGDEDict(hitKey));
		dictionary.Merge(true, spd.ToGDEDict(spdKey));
		dictionary.Merge(true, apregen.ToGDEDict(apregenKey));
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
		dict.TryGetInt(maxhpKey, out _maxhp);
		dict.TryGetInt(atkKey, out _atk);
		dict.TryGetInt(defKey, out _def);
		dict.TryGetInt(criKey, out _cri);
		dict.TryGetInt(dodgeKey, out _dodge);
		dict.TryGetInt(hitKey, out _hit);
		dict.TryGetInt(spdKey, out _spd);
		dict.TryGetInt(apregenKey, out _apregen);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_maxhp = GDEDataManager.GetInt(_key, maxhpKey, _maxhp);
		_atk = GDEDataManager.GetInt(_key, atkKey, _atk);
		_def = GDEDataManager.GetInt(_key, defKey, _def);
		_cri = GDEDataManager.GetInt(_key, criKey, _cri);
		_dodge = GDEDataManager.GetInt(_key, dodgeKey, _dodge);
		_hit = GDEDataManager.GetInt(_key, hitKey, _hit);
		_spd = GDEDataManager.GetInt(_key, spdKey, _spd);
		_apregen = GDEDataManager.GetInt(_key, apregenKey, _apregen);
	}

	public GDEStatData ShallowClone()
	{
		return new GDEStatData(Guid.NewGuid().ToString())
		{
			maxhp = maxhp,
			atk = atk,
			def = def,
			cri = cri,
			dodge = dodge,
			hit = hit,
			spd = spd,
			apregen = apregen
		};
	}

	public GDEStatData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_maxhp()
	{
		GDEDataManager.ResetToDefault(_key, maxhpKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(maxhpKey, out _maxhp);
	}

	public void Reset_atk()
	{
		GDEDataManager.ResetToDefault(_key, atkKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(atkKey, out _atk);
	}

	public void Reset_def()
	{
		GDEDataManager.ResetToDefault(_key, defKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(defKey, out _def);
	}

	public void Reset_cri()
	{
		GDEDataManager.ResetToDefault(_key, criKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(criKey, out _cri);
	}

	public void Reset_dodge()
	{
		GDEDataManager.ResetToDefault(_key, dodgeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(dodgeKey, out _dodge);
	}

	public void Reset_hit()
	{
		GDEDataManager.ResetToDefault(_key, hitKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(hitKey, out _hit);
	}

	public void Reset_spd()
	{
		GDEDataManager.ResetToDefault(_key, spdKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(spdKey, out _spd);
	}

	public void Reset_apregen()
	{
		GDEDataManager.ResetToDefault(_key, apregenKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(apregenKey, out _apregen);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, maxhpKey);
		GDEDataManager.ResetToDefault(_key, atkKey);
		GDEDataManager.ResetToDefault(_key, defKey);
		GDEDataManager.ResetToDefault(_key, criKey);
		GDEDataManager.ResetToDefault(_key, dodgeKey);
		GDEDataManager.ResetToDefault(_key, hitKey);
		GDEDataManager.ResetToDefault(_key, spdKey);
		GDEDataManager.ResetToDefault(_key, apregenKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
