namespace ChronoArkMod.Template;

public abstract class CustomItem_ConsumeGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _name = "";

	private string _image = "";

	private bool _active_field;

	private bool _active_battle;

	private string _Description = "";

	private string _Target = "null";

	private string _BattleUse = "null";

	private string _FieldUse = "";

	private int _Stack;

	private bool _Lock;

	private string _itemClass = "null";

	private int _Price;

	private bool _Off;

	public string name
	{
		get
		{
			gdata["name"] = _name;
			return _name;
		}
		set
		{
			_name = value;
			gdata["name"] = value;
		}
	}

	public string image
	{
		get
		{
			gdata["image"] = _image;
			return _image;
		}
		set
		{
			_image = value;
			gdata["image"] = value;
		}
	}

	public bool active_field
	{
		get
		{
			gdata["active_field"] = _active_field;
			return _active_field;
		}
		set
		{
			_active_field = value;
			gdata["active_field"] = value;
		}
	}

	public bool active_battle
	{
		get
		{
			gdata["active_battle"] = _active_battle;
			return _active_battle;
		}
		set
		{
			_active_battle = value;
			gdata["active_battle"] = value;
		}
	}

	public string Description
	{
		get
		{
			gdata["Description"] = _Description;
			return _Description;
		}
		set
		{
			_Description = value;
			gdata["Description"] = value;
		}
	}

	public string Target
	{
		get
		{
			gdata["Target"] = _Target;
			return _Target;
		}
		set
		{
			_Target = value;
			gdata["Target"] = value;
		}
	}

	public string BattleUse
	{
		get
		{
			gdata["BattleUse"] = _BattleUse;
			return _BattleUse;
		}
		set
		{
			_BattleUse = value;
			gdata["BattleUse"] = value;
		}
	}

	public string FieldUse
	{
		get
		{
			gdata["FieldUse"] = _FieldUse;
			return _FieldUse;
		}
		set
		{
			_FieldUse = value;
			gdata["FieldUse"] = value;
		}
	}

	public int Stack
	{
		get
		{
			gdata["Stack"] = _Stack;
			return _Stack;
		}
		set
		{
			_Stack = value;
			gdata["Stack"] = value;
		}
	}

	public bool Lock
	{
		get
		{
			gdata["Lock"] = _Lock;
			return _Lock;
		}
		set
		{
			_Lock = value;
			gdata["Lock"] = value;
		}
	}

	public string itemClass
	{
		get
		{
			gdata["itemClass"] = _itemClass;
			return _itemClass;
		}
		set
		{
			_itemClass = value;
			gdata["itemClass"] = value;
		}
	}

	public int Price
	{
		get
		{
			gdata["Price"] = _Price;
			return _Price;
		}
		set
		{
			_Price = value;
			gdata["Price"] = value;
		}
	}

	public bool Off
	{
		get
		{
			gdata["Off"] = _Off;
			return _Off;
		}
		set
		{
			_Off = value;
			gdata["Off"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Item_Consume";
	}
}
