using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDERandomEventData : IGDEData
{
	private static string SchemaName = "RandomEvent";

	private static string DisableBackButtonKey = "DisableBackButton";

	private bool _DisableBackButton;

	private static string RareEventKey = "RareEvent";

	private bool _RareEvent;

	private static string SpecialAppearanceKey = "SpecialAppearance";

	private bool _SpecialAppearance;

	private static string ItemSlotViewKey = "ItemSlotView";

	private bool _ItemSlotView;

	private static string UseItemSlotKey = "UseItemSlot";

	private int _UseItemSlot;

	private static string NameKey = "Name";

	private string _Name;

	private static string DescKey = "Desc";

	private string _Desc;

	private static string ScriptKey = "Script";

	private string _Script;

	private static string EventDetailsKey = "EventDetails";

	private string _EventDetails;

	private static string Desc_2StageKey = "Desc_2Stage";

	private string _Desc_2Stage;

	private static string Desc_3StageKey = "Desc_3Stage";

	private string _Desc_3Stage;

	private static string EventFieldObjectKey = "EventFieldObject";

	private GameObject _EventFieldObject;

	public string EventFieldObject_Path;

	private static string EventFieldObject_2StageKey = "EventFieldObject_2Stage";

	private GameObject _EventFieldObject_2Stage;

	public string EventFieldObject_2Stage_Path;

	private static string EventFieldObject_3StageKey = "EventFieldObject_3Stage";

	private GameObject _EventFieldObject_3Stage;

	public string EventFieldObject_3Stage_Path;

	private static string MainImageKey = "MainImage";

	private Sprite _MainImage;

	public string MainImage_Path;

	private static string MainImage_2StageKey = "MainImage_2Stage";

	private Sprite _MainImage_2Stage;

	public string MainImage_2Stage_Path;

	private static string MainImage_3StageKey = "MainImage_3Stage";

	private Sprite _MainImage_3Stage;

	public string MainImage_3Stage_Path;

	private static string UseButtonKey = "UseButton";

	public List<string> UseButton;

	private static string UseButtonTooltipKey = "UseButtonTooltip";

	public List<string> UseButtonTooltip;

	private static string OrderStringsKey = "OrderStrings";

	public List<string> OrderStrings;

	public bool DisableBackButton
	{
		get
		{
			return _DisableBackButton;
		}
		set
		{
			if (_DisableBackButton != value)
			{
				_DisableBackButton = value;
				GDEDataManager.SetBool(_key, DisableBackButtonKey, _DisableBackButton);
			}
		}
	}

	public bool RareEvent
	{
		get
		{
			return _RareEvent;
		}
		set
		{
			if (_RareEvent != value)
			{
				_RareEvent = value;
				GDEDataManager.SetBool(_key, RareEventKey, _RareEvent);
			}
		}
	}

	public bool SpecialAppearance
	{
		get
		{
			return _SpecialAppearance;
		}
		set
		{
			if (_SpecialAppearance != value)
			{
				_SpecialAppearance = value;
				GDEDataManager.SetBool(_key, SpecialAppearanceKey, _SpecialAppearance);
			}
		}
	}

	public bool ItemSlotView
	{
		get
		{
			return _ItemSlotView;
		}
		set
		{
			if (_ItemSlotView != value)
			{
				_ItemSlotView = value;
				GDEDataManager.SetBool(_key, ItemSlotViewKey, _ItemSlotView);
			}
		}
	}

	public int UseItemSlot
	{
		get
		{
			return _UseItemSlot;
		}
		set
		{
			if (_UseItemSlot != value)
			{
				_UseItemSlot = value;
				GDEDataManager.SetInt(_key, UseItemSlotKey, _UseItemSlot);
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

	public string EventDetails
	{
		get
		{
			return _EventDetails;
		}
		set
		{
			if (_EventDetails != value)
			{
				_EventDetails = value;
				GDEDataManager.SetString(_key, EventDetailsKey, _EventDetails);
			}
		}
	}

	public string Desc_2Stage
	{
		get
		{
			return _Desc_2Stage;
		}
		set
		{
			if (_Desc_2Stage != value)
			{
				_Desc_2Stage = value;
				GDEDataManager.SetString(_key, Desc_2StageKey, _Desc_2Stage);
			}
		}
	}

	public string Desc_3Stage
	{
		get
		{
			return _Desc_3Stage;
		}
		set
		{
			if (_Desc_3Stage != value)
			{
				_Desc_3Stage = value;
				GDEDataManager.SetString(_key, Desc_3StageKey, _Desc_3Stage);
			}
		}
	}

	private GameObject EventFieldObject
	{
		get
		{
			return null;
		}
		set
		{
			if (_EventFieldObject != value)
			{
				_EventFieldObject = value;
			}
		}
	}

	private GameObject EventFieldObject_2Stage
	{
		get
		{
			return null;
		}
		set
		{
			if (_EventFieldObject_2Stage != value)
			{
				_EventFieldObject_2Stage = value;
			}
		}
	}

	private GameObject EventFieldObject_3Stage
	{
		get
		{
			return null;
		}
		set
		{
			if (_EventFieldObject_3Stage != value)
			{
				_EventFieldObject_3Stage = value;
			}
		}
	}

	private Sprite MainImage
	{
		get
		{
			return null;
		}
		set
		{
			if (_MainImage != value)
			{
				_MainImage = value;
			}
		}
	}

	private Sprite MainImage_2Stage
	{
		get
		{
			return null;
		}
		set
		{
			if (_MainImage_2Stage != value)
			{
				_MainImage_2Stage = value;
			}
		}
	}

	private Sprite MainImage_3Stage
	{
		get
		{
			return null;
		}
		set
		{
			if (_MainImage_3Stage != value)
			{
				_MainImage_3Stage = value;
			}
		}
	}

	public void Set_UseButton()
	{
		GDEDataManager.SetStringList(_key, UseButtonKey, UseButton);
	}

	public void Set_UseButtonTooltip()
	{
		GDEDataManager.SetStringList(_key, UseButtonTooltipKey, UseButtonTooltip);
	}

	public void Set_OrderStrings()
	{
		GDEDataManager.SetStringList(_key, OrderStringsKey, OrderStrings);
	}

	public GDERandomEventData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "RandomEvent");
		dictionary.Merge(true, DisableBackButton.ToGDEDict(DisableBackButtonKey));
		dictionary.Merge(true, RareEvent.ToGDEDict(RareEventKey));
		dictionary.Merge(true, SpecialAppearance.ToGDEDict(SpecialAppearanceKey));
		dictionary.Merge(true, ItemSlotView.ToGDEDict(ItemSlotViewKey));
		dictionary.Merge(true, UseItemSlot.ToGDEDict(UseItemSlotKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Desc.ToGDEDict(DescKey));
		dictionary.Merge(true, Script.ToGDEDict(ScriptKey));
		dictionary.Merge(true, EventDetails.ToGDEDict(EventDetailsKey));
		dictionary.Merge(true, Desc_2Stage.ToGDEDict(Desc_2StageKey));
		dictionary.Merge(true, Desc_3Stage.ToGDEDict(Desc_3StageKey));
		dictionary.Merge(true, UseButton.ToGDEDict(UseButtonKey));
		dictionary.Merge(true, UseButtonTooltip.ToGDEDict(UseButtonTooltipKey));
		dictionary.Merge(true, OrderStrings.ToGDEDict(OrderStringsKey));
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
		dict.TryGetBool(DisableBackButtonKey, out _DisableBackButton, _key);
		dict.TryGetBool(RareEventKey, out _RareEvent, _key);
		dict.TryGetBool(SpecialAppearanceKey, out _SpecialAppearance, _key);
		dict.TryGetBool(ItemSlotViewKey, out _ItemSlotView, _key);
		dict.TryGetInt(UseItemSlotKey, out _UseItemSlot, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(DescKey, out _Desc, _key);
		dict.TryGetString(ScriptKey, out _Script, _key);
		dict.TryGetString(EventDetailsKey, out _EventDetails, _key);
		dict.TryGetString(Desc_2StageKey, out _Desc_2Stage, _key);
		dict.TryGetString(Desc_3StageKey, out _Desc_3Stage, _key);
		dict.TryGetString(EventFieldObjectKey, out EventFieldObject_Path);
		dict.TryGetString(EventFieldObject_2StageKey, out EventFieldObject_2Stage_Path);
		dict.TryGetString(EventFieldObject_3StageKey, out EventFieldObject_3Stage_Path);
		dict.TryGetString(MainImageKey, out MainImage_Path);
		dict.TryGetString(MainImage_2StageKey, out MainImage_2Stage_Path);
		dict.TryGetString(MainImage_3StageKey, out MainImage_3Stage_Path);
		dict.TryGetStringList(UseButtonKey, out UseButton);
		dict.TryGetStringList(UseButtonTooltipKey, out UseButtonTooltip);
		dict.TryGetStringList(OrderStringsKey, out OrderStrings);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_DisableBackButton = GDEDataManager.GetBool(_key, DisableBackButtonKey, _DisableBackButton);
		_RareEvent = GDEDataManager.GetBool(_key, RareEventKey, _RareEvent);
		_SpecialAppearance = GDEDataManager.GetBool(_key, SpecialAppearanceKey, _SpecialAppearance);
		_ItemSlotView = GDEDataManager.GetBool(_key, ItemSlotViewKey, _ItemSlotView);
		_UseItemSlot = GDEDataManager.GetInt(_key, UseItemSlotKey, _UseItemSlot);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Desc = GDEDataManager.GetString(_key, DescKey, _Desc);
		_Script = GDEDataManager.GetString(_key, ScriptKey, _Script);
		_EventDetails = GDEDataManager.GetString(_key, EventDetailsKey, _EventDetails);
		_Desc_2Stage = GDEDataManager.GetString(_key, Desc_2StageKey, _Desc_2Stage);
		_Desc_3Stage = GDEDataManager.GetString(_key, Desc_3StageKey, _Desc_3Stage);
		EventFieldObject_Path = ModInfo.GetGameObjectPath(_key, EventFieldObjectKey, EventFieldObject_Path);
		EventFieldObject_2Stage_Path = ModInfo.GetGameObjectPath(_key, EventFieldObject_2StageKey, EventFieldObject_2Stage_Path);
		EventFieldObject_3Stage_Path = ModInfo.GetGameObjectPath(_key, EventFieldObject_3StageKey, EventFieldObject_3Stage_Path);
		MainImage_Path = ModInfo.GetSpritePath(_key, MainImageKey, MainImage_Path);
		MainImage_2Stage_Path = ModInfo.GetSpritePath(_key, MainImage_2StageKey, MainImage_2Stage_Path);
		MainImage_3Stage_Path = ModInfo.GetSpritePath(_key, MainImage_3StageKey, MainImage_3Stage_Path);
		UseButton = GDEDataManager.GetStringList(_key, UseButtonKey, UseButton);
		UseButtonTooltip = GDEDataManager.GetStringList(_key, UseButtonTooltipKey, UseButtonTooltip);
		OrderStrings = GDEDataManager.GetStringList(_key, OrderStringsKey, OrderStrings);
	}

	public GDERandomEventData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDERandomEventData obj = new GDERandomEventData(key)
		{
			DisableBackButton = DisableBackButton,
			RareEvent = RareEvent,
			SpecialAppearance = SpecialAppearance,
			ItemSlotView = ItemSlotView,
			UseItemSlot = UseItemSlot,
			Name = Name,
			Desc = Desc,
			Script = Script,
			EventDetails = EventDetails,
			Desc_2Stage = Desc_2Stage,
			Desc_3Stage = Desc_3Stage
		};
		GDEDataManager.Get(_key, out var _);
		obj.EventFieldObject_Path = EventFieldObject_Path;
		obj.EventFieldObject_2Stage_Path = EventFieldObject_2Stage_Path;
		obj.EventFieldObject_3Stage_Path = EventFieldObject_3Stage_Path;
		obj.MainImage_Path = MainImage_Path;
		obj.MainImage_2Stage_Path = MainImage_2Stage_Path;
		obj.MainImage_3Stage_Path = MainImage_3Stage_Path;
		obj.UseButton = new List<string>(UseButton);
		obj.Set_UseButton();
		obj.UseButtonTooltip = new List<string>(UseButtonTooltip);
		obj.Set_UseButtonTooltip();
		obj.OrderStrings = new List<string>(OrderStrings);
		obj.Set_OrderStrings();
		return obj;
	}

	public GDERandomEventData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_DisableBackButton()
	{
		GDEDataManager.ResetToDefault(_key, DisableBackButtonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DisableBackButtonKey, out _DisableBackButton, _key);
	}

	public void Reset_RareEvent()
	{
		GDEDataManager.ResetToDefault(_key, RareEventKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(RareEventKey, out _RareEvent, _key);
	}

	public void Reset_SpecialAppearance()
	{
		GDEDataManager.ResetToDefault(_key, SpecialAppearanceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialAppearanceKey, out _SpecialAppearance, _key);
	}

	public void Reset_ItemSlotView()
	{
		GDEDataManager.ResetToDefault(_key, ItemSlotViewKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ItemSlotViewKey, out _ItemSlotView, _key);
	}

	public void Reset_UseItemSlot()
	{
		GDEDataManager.ResetToDefault(_key, UseItemSlotKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(UseItemSlotKey, out _UseItemSlot, _key);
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

	public void Reset_EventDetails()
	{
		GDEDataManager.ResetToDefault(_key, EventDetailsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EventDetailsKey, out _EventDetails, _key);
	}

	public void Reset_Desc_2Stage()
	{
		GDEDataManager.ResetToDefault(_key, Desc_2StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Desc_2StageKey, out _Desc_2Stage, _key);
	}

	public void Reset_Desc_3Stage()
	{
		GDEDataManager.ResetToDefault(_key, Desc_3StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Desc_3StageKey, out _Desc_3Stage, _key);
	}

	public void Reset_EventFieldObject()
	{
		GDEDataManager.ResetToDefault(_key, EventFieldObjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(EventFieldObjectKey, out _EventFieldObject, _key);
	}

	public void Reset_EventFieldObject_2Stage()
	{
		GDEDataManager.ResetToDefault(_key, EventFieldObject_2StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(EventFieldObject_2StageKey, out _EventFieldObject_2Stage, _key);
	}

	public void Reset_EventFieldObject_3Stage()
	{
		GDEDataManager.ResetToDefault(_key, EventFieldObject_3StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(EventFieldObject_3StageKey, out _EventFieldObject_3Stage, _key);
	}

	public void Reset_MainImage()
	{
		GDEDataManager.ResetToDefault(_key, MainImageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(MainImageKey, out _MainImage, _key);
	}

	public void Reset_MainImage_2Stage()
	{
		GDEDataManager.ResetToDefault(_key, MainImage_2StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(MainImage_2StageKey, out _MainImage_2Stage, _key);
	}

	public void Reset_MainImage_3Stage()
	{
		GDEDataManager.ResetToDefault(_key, MainImage_3StageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(MainImage_3StageKey, out _MainImage_3Stage, _key);
	}

	public void Reset_UseButton()
	{
		GDEDataManager.ResetToDefault(_key, UseButtonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(UseButtonKey, out UseButton, _key);
	}

	public void Reset_UseButtonTooltip()
	{
		GDEDataManager.ResetToDefault(_key, UseButtonTooltipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(UseButtonTooltipKey, out UseButtonTooltip, _key);
	}

	public void Reset_OrderStrings()
	{
		GDEDataManager.ResetToDefault(_key, OrderStringsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(OrderStringsKey, out OrderStrings, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, DescKey);
		GDEDataManager.ResetToDefault(_key, ScriptKey);
		GDEDataManager.ResetToDefault(_key, UseItemSlotKey);
		GDEDataManager.ResetToDefault(_key, UseButtonKey);
		GDEDataManager.ResetToDefault(_key, UseButtonTooltipKey);
		GDEDataManager.ResetToDefault(_key, EventDetailsKey);
		GDEDataManager.ResetToDefault(_key, OrderStringsKey);
		GDEDataManager.ResetToDefault(_key, DisableBackButtonKey);
		GDEDataManager.ResetToDefault(_key, MainImageKey);
		GDEDataManager.ResetToDefault(_key, EventFieldObjectKey);
		GDEDataManager.ResetToDefault(_key, RareEventKey);
		GDEDataManager.ResetToDefault(_key, SpecialAppearanceKey);
		GDEDataManager.ResetToDefault(_key, ItemSlotViewKey);
		GDEDataManager.ResetToDefault(_key, EventFieldObject_2StageKey);
		GDEDataManager.ResetToDefault(_key, EventFieldObject_3StageKey);
		GDEDataManager.ResetToDefault(_key, MainImage_2StageKey);
		GDEDataManager.ResetToDefault(_key, MainImage_3StageKey);
		GDEDataManager.ResetToDefault(_key, Desc_2StageKey);
		GDEDataManager.ResetToDefault(_key, Desc_3StageKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
