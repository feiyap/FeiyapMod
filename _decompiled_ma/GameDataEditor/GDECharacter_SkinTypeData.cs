using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDECharacter_SkinTypeData : IGDEData
{
	private static string SchemaName = "Character_SkinType";

	private static string OrderKey = "Order";

	private int _Order;

	public int Order
	{
		get
		{
			return _Order;
		}
		set
		{
			if (_Order != value)
			{
				_Order = value;
				GDEDataManager.SetInt(_key, OrderKey, _Order);
			}
		}
	}

	public GDECharacter_SkinTypeData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Character_SkinType");
		dictionary.Merge(true, Order.ToGDEDict(OrderKey));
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
		dict.TryGetInt(OrderKey, out _Order, _key);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Order = GDEDataManager.GetInt(_key, OrderKey, _Order);
	}

	public GDECharacter_SkinTypeData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		return new GDECharacter_SkinTypeData(key)
		{
			Order = Order
		};
	}

	public GDECharacter_SkinTypeData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_Order()
	{
		GDEDataManager.ResetToDefault(_key, OrderKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(OrderKey, out _Order, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, OrderKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
