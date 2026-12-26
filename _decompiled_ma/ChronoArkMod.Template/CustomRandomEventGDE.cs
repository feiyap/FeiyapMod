using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomRandomEventGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private string _Desc = "";

	private string _Script = "";

	private int _UseItemSlot;

	private List<string> _UseButton = new List<string>();

	private List<string> _UseButtonTooltip = new List<string>();

	private string _EventDetails = "";

	private List<string> _OrderStrings = new List<string>();

	private bool _DisableBackButton;

	private string _MainImage = "";

	private string _EventFieldObject = "";

	private bool _RareEvent;

	private bool _SpecialAppearance;

	private bool _ItemSlotView;

	private string _EventFieldObject_2Stage = "";

	private string _EventFieldObject_3Stage = "";

	private string _MainImage_2Stage = "";

	private string _MainImage_3Stage = "";

	private string _Desc_2Stage = "";

	private string _Desc_3Stage = "";

	public string Name
	{
		get
		{
			gdata["Name"] = _Name;
			return _Name;
		}
		set
		{
			_Name = value;
			gdata["Name"] = value;
		}
	}

	public string Desc
	{
		get
		{
			gdata["Desc"] = _Desc;
			return _Desc;
		}
		set
		{
			_Desc = value;
			gdata["Desc"] = value;
		}
	}

	public string Script
	{
		get
		{
			gdata["Script"] = _Script;
			return _Script;
		}
		set
		{
			_Script = value;
			gdata["Script"] = value;
		}
	}

	public int UseItemSlot
	{
		get
		{
			gdata["UseItemSlot"] = _UseItemSlot;
			return _UseItemSlot;
		}
		set
		{
			_UseItemSlot = value;
			gdata["UseItemSlot"] = value;
		}
	}

	public List<string> UseButton
	{
		get
		{
			gdata["UseButton"] = _UseButton;
			return _UseButton;
		}
		set
		{
			_UseButton = value;
			gdata["UseButton"] = value;
		}
	}

	public List<string> UseButtonTooltip
	{
		get
		{
			gdata["UseButtonTooltip"] = _UseButtonTooltip;
			return _UseButtonTooltip;
		}
		set
		{
			_UseButtonTooltip = value;
			gdata["UseButtonTooltip"] = value;
		}
	}

	public string EventDetails
	{
		get
		{
			gdata["EventDetails"] = _EventDetails;
			return _EventDetails;
		}
		set
		{
			_EventDetails = value;
			gdata["EventDetails"] = value;
		}
	}

	public List<string> OrderStrings
	{
		get
		{
			gdata["OrderStrings"] = _OrderStrings;
			return _OrderStrings;
		}
		set
		{
			_OrderStrings = value;
			gdata["OrderStrings"] = value;
		}
	}

	public bool DisableBackButton
	{
		get
		{
			gdata["DisableBackButton"] = _DisableBackButton;
			return _DisableBackButton;
		}
		set
		{
			_DisableBackButton = value;
			gdata["DisableBackButton"] = value;
		}
	}

	public string MainImage
	{
		get
		{
			gdata["MainImage"] = _MainImage;
			return _MainImage;
		}
		set
		{
			_MainImage = value;
			gdata["MainImage"] = value;
		}
	}

	public string EventFieldObject
	{
		get
		{
			gdata["EventFieldObject"] = _EventFieldObject;
			return _EventFieldObject;
		}
		set
		{
			_EventFieldObject = value;
			gdata["EventFieldObject"] = value;
		}
	}

	public bool RareEvent
	{
		get
		{
			gdata["RareEvent"] = _RareEvent;
			return _RareEvent;
		}
		set
		{
			_RareEvent = value;
			gdata["RareEvent"] = value;
		}
	}

	public bool SpecialAppearance
	{
		get
		{
			gdata["SpecialAppearance"] = _SpecialAppearance;
			return _SpecialAppearance;
		}
		set
		{
			_SpecialAppearance = value;
			gdata["SpecialAppearance"] = value;
		}
	}

	public bool ItemSlotView
	{
		get
		{
			gdata["ItemSlotView"] = _ItemSlotView;
			return _ItemSlotView;
		}
		set
		{
			_ItemSlotView = value;
			gdata["ItemSlotView"] = value;
		}
	}

	public string EventFieldObject_2Stage
	{
		get
		{
			gdata["EventFieldObject_2Stage"] = _EventFieldObject_2Stage;
			return _EventFieldObject_2Stage;
		}
		set
		{
			_EventFieldObject_2Stage = value;
			gdata["EventFieldObject_2Stage"] = value;
		}
	}

	public string EventFieldObject_3Stage
	{
		get
		{
			gdata["EventFieldObject_3Stage"] = _EventFieldObject_3Stage;
			return _EventFieldObject_3Stage;
		}
		set
		{
			_EventFieldObject_3Stage = value;
			gdata["EventFieldObject_3Stage"] = value;
		}
	}

	public string MainImage_2Stage
	{
		get
		{
			gdata["MainImage_2Stage"] = _MainImage_2Stage;
			return _MainImage_2Stage;
		}
		set
		{
			_MainImage_2Stage = value;
			gdata["MainImage_2Stage"] = value;
		}
	}

	public string MainImage_3Stage
	{
		get
		{
			gdata["MainImage_3Stage"] = _MainImage_3Stage;
			return _MainImage_3Stage;
		}
		set
		{
			_MainImage_3Stage = value;
			gdata["MainImage_3Stage"] = value;
		}
	}

	public string Desc_2Stage
	{
		get
		{
			gdata["Desc_2Stage"] = _Desc_2Stage;
			return _Desc_2Stage;
		}
		set
		{
			_Desc_2Stage = value;
			gdata["Desc_2Stage"] = value;
		}
	}

	public string Desc_3Stage
	{
		get
		{
			gdata["Desc_3Stage"] = _Desc_3Stage;
			return _Desc_3Stage;
		}
		set
		{
			_Desc_3Stage = value;
			gdata["Desc_3Stage"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "RandomEvent";
	}
}
