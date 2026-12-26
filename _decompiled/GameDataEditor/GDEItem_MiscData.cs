using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEItem_MiscData : IGDEData
{
	private static string SchemaName = "Item_Misc";

	private static string stackKey = "stack";

	private bool _stack;

	private static string outinventoryKey = "outinventory";

	private bool _outinventory;

	private static string MaxStackKey = "MaxStack";

	private int _MaxStack;

	private static string PriceKey = "Price";

	private int _Price;

	private static string nameKey = "name";

	private string _name;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string imageKey = "image";

	private Sprite _image;

	public string image_Path;

	private static string ItemclassKey = "Itemclass";

	private GDEItemClassData _Itemclass;

	public bool stack
	{
		get
		{
			return _stack;
		}
		set
		{
			if (_stack != value)
			{
				_stack = value;
				GDEDataManager.SetBool(_key, stackKey, _stack);
			}
		}
	}

	public bool outinventory
	{
		get
		{
			return _outinventory;
		}
		set
		{
			if (_outinventory != value)
			{
				_outinventory = value;
				GDEDataManager.SetBool(_key, outinventoryKey, _outinventory);
			}
		}
	}

	public int MaxStack
	{
		get
		{
			return _MaxStack;
		}
		set
		{
			if (_MaxStack != value)
			{
				_MaxStack = value;
				GDEDataManager.SetInt(_key, MaxStackKey, _MaxStack);
			}
		}
	}

	public int Price
	{
		get
		{
			return _Price;
		}
		set
		{
			if (_Price != value)
			{
				_Price = value;
				GDEDataManager.SetInt(_key, PriceKey, _Price);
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

	public GDEItem_MiscData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Item_Misc");
		dictionary.Merge(true, stack.ToGDEDict(stackKey));
		dictionary.Merge(true, outinventory.ToGDEDict(outinventoryKey));
		dictionary.Merge(true, MaxStack.ToGDEDict(MaxStackKey));
		dictionary.Merge(true, Price.ToGDEDict(PriceKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, Itemclass.ToGDEDict(ItemclassKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Itemclass, rebuildKeyList);
		Itemclass.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(stackKey, out _stack, _key);
		dict.TryGetBool(outinventoryKey, out _outinventory, _key);
		dict.TryGetInt(MaxStackKey, out _MaxStack, _key);
		dict.TryGetInt(PriceKey, out _Price, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(imageKey, out image_Path);
		dict.TryGetString(ItemclassKey, out var value);
		_Itemclass = new GDEItemClassData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_stack = GDEDataManager.GetBool(_key, stackKey, _stack);
		_outinventory = GDEDataManager.GetBool(_key, outinventoryKey, _outinventory);
		_MaxStack = GDEDataManager.GetInt(_key, MaxStackKey, _MaxStack);
		_Price = GDEDataManager.GetInt(_key, PriceKey, _Price);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		image_Path = ModInfo.GetSpritePath(_key, imageKey, image_Path);
		_Itemclass = GDEDataManager.GetCustom(_key, ItemclassKey, _Itemclass);
	}

	public GDEItem_MiscData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItem_MiscData obj = new GDEItem_MiscData(key)
		{
			stack = stack,
			outinventory = outinventory,
			MaxStack = MaxStack,
			Price = Price,
			name = name,
			Description = Description
		};
		GDEDataManager.Get(_key, out var _);
		obj.image_Path = image_Path;
		obj.Itemclass = Itemclass;
		return obj;
	}

	public GDEItem_MiscData DeepClone()
	{
		GDEItem_MiscData gDEItem_MiscData = ShallowClone();
		gDEItem_MiscData.Itemclass = Itemclass.DeepClone();
		return gDEItem_MiscData;
	}

	public void Reset_stack()
	{
		GDEDataManager.ResetToDefault(_key, stackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(stackKey, out _stack, _key);
	}

	public void Reset_outinventory()
	{
		GDEDataManager.ResetToDefault(_key, outinventoryKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(outinventoryKey, out _outinventory, _key);
	}

	public void Reset_MaxStack()
	{
		GDEDataManager.ResetToDefault(_key, MaxStackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(MaxStackKey, out _MaxStack, _key);
	}

	public void Reset_Price()
	{
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PriceKey, out _Price, _key);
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

	public void Reset_Itemclass()
	{
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ItemclassKey, out var value);
		_Itemclass = new GDEItemClassData(value);
		Itemclass.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, stackKey);
		GDEDataManager.ResetToDefault(_key, outinventoryKey);
		GDEDataManager.ResetToDefault(_key, imageKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, MaxStackKey);
		GDEDataManager.ResetToDefault(_key, PriceKey);
		GDEDataManager.ResetToDefault(_key, ItemclassKey);
		Reset_Itemclass();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
