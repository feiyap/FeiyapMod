using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDERandomDropData : IGDEData
{
	private static string SchemaName = "RandomDrop";

	private static string CommonKey = "Common";

	private int _Common;

	private static string UnCommonKey = "UnCommon";

	private int _UnCommon;

	private static string RareKey = "Rare";

	private int _Rare;

	private static string UniqueKey = "Unique";

	private int _Unique;

	private static string LegendaryKey = "Legendary";

	private int _Legendary;

	private static string NoItemKey = "NoItem";

	private int _NoItem;

	public int Common
	{
		get
		{
			return _Common;
		}
		set
		{
			if (_Common != value)
			{
				_Common = value;
				GDEDataManager.SetInt(_key, CommonKey, _Common);
			}
		}
	}

	public int UnCommon
	{
		get
		{
			return _UnCommon;
		}
		set
		{
			if (_UnCommon != value)
			{
				_UnCommon = value;
				GDEDataManager.SetInt(_key, UnCommonKey, _UnCommon);
			}
		}
	}

	public int Rare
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
				GDEDataManager.SetInt(_key, RareKey, _Rare);
			}
		}
	}

	public int Unique
	{
		get
		{
			return _Unique;
		}
		set
		{
			if (_Unique != value)
			{
				_Unique = value;
				GDEDataManager.SetInt(_key, UniqueKey, _Unique);
			}
		}
	}

	public int Legendary
	{
		get
		{
			return _Legendary;
		}
		set
		{
			if (_Legendary != value)
			{
				_Legendary = value;
				GDEDataManager.SetInt(_key, LegendaryKey, _Legendary);
			}
		}
	}

	public int NoItem
	{
		get
		{
			return _NoItem;
		}
		set
		{
			if (_NoItem != value)
			{
				_NoItem = value;
				GDEDataManager.SetInt(_key, NoItemKey, _NoItem);
			}
		}
	}

	public GDERandomDropData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "RandomDrop");
		dictionary.Merge(true, Common.ToGDEDict(CommonKey));
		dictionary.Merge(true, UnCommon.ToGDEDict(UnCommonKey));
		dictionary.Merge(true, Rare.ToGDEDict(RareKey));
		dictionary.Merge(true, Unique.ToGDEDict(UniqueKey));
		dictionary.Merge(true, Legendary.ToGDEDict(LegendaryKey));
		dictionary.Merge(true, NoItem.ToGDEDict(NoItemKey));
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
		dict.TryGetInt(CommonKey, out _Common, _key);
		dict.TryGetInt(UnCommonKey, out _UnCommon, _key);
		dict.TryGetInt(RareKey, out _Rare, _key);
		dict.TryGetInt(UniqueKey, out _Unique, _key);
		dict.TryGetInt(LegendaryKey, out _Legendary, _key);
		dict.TryGetInt(NoItemKey, out _NoItem, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Common = GDEDataManager.GetInt(_key, CommonKey, _Common);
		_UnCommon = GDEDataManager.GetInt(_key, UnCommonKey, _UnCommon);
		_Rare = GDEDataManager.GetInt(_key, RareKey, _Rare);
		_Unique = GDEDataManager.GetInt(_key, UniqueKey, _Unique);
		_Legendary = GDEDataManager.GetInt(_key, LegendaryKey, _Legendary);
		_NoItem = GDEDataManager.GetInt(_key, NoItemKey, _NoItem);
	}

	public GDERandomDropData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDERandomDropData(key)
		{
			Common = Common,
			UnCommon = UnCommon,
			Rare = Rare,
			Unique = Unique,
			Legendary = Legendary,
			NoItem = NoItem
		};
	}

	public GDERandomDropData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Common()
	{
		GDEDataManager.ResetToDefault(_key, CommonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(CommonKey, out _Common, _key);
	}

	public void Reset_UnCommon()
	{
		GDEDataManager.ResetToDefault(_key, UnCommonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(UnCommonKey, out _UnCommon, _key);
	}

	public void Reset_Rare()
	{
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RareKey, out _Rare, _key);
	}

	public void Reset_Unique()
	{
		GDEDataManager.ResetToDefault(_key, UniqueKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(UniqueKey, out _Unique, _key);
	}

	public void Reset_Legendary()
	{
		GDEDataManager.ResetToDefault(_key, LegendaryKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(LegendaryKey, out _Legendary, _key);
	}

	public void Reset_NoItem()
	{
		GDEDataManager.ResetToDefault(_key, NoItemKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(NoItemKey, out _NoItem, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, CommonKey);
		GDEDataManager.ResetToDefault(_key, UnCommonKey);
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.ResetToDefault(_key, UniqueKey);
		GDEDataManager.ResetToDefault(_key, LegendaryKey);
		GDEDataManager.ResetToDefault(_key, NoItemKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
