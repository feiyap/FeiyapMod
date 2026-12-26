namespace ChronoArkMod.Template;

public abstract class CustomItem_PassiveGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _name = "";

	private string _image = "";

	private string _passive_script = "";

	private string _Description = "";

	private bool _Lock;

	private int _TimeMoneyPrice;

	private bool _SpecialUnlock;

	private bool _Unchangeable;

	private bool _Off;

	private bool _NoDrop;

	private bool _LastAreaNoDrop;

	private bool _LastBattleNoDrop;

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

	public string passive_script
	{
		get
		{
			gdata["passive_script"] = _passive_script;
			return _passive_script;
		}
		set
		{
			_passive_script = value;
			gdata["passive_script"] = value;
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

	public int TimeMoneyPrice
	{
		get
		{
			gdata["TimeMoneyPrice"] = _TimeMoneyPrice;
			return _TimeMoneyPrice;
		}
		set
		{
			_TimeMoneyPrice = value;
			gdata["TimeMoneyPrice"] = value;
		}
	}

	public bool SpecialUnlock
	{
		get
		{
			gdata["SpecialUnlock"] = _SpecialUnlock;
			return _SpecialUnlock;
		}
		set
		{
			_SpecialUnlock = value;
			gdata["SpecialUnlock"] = value;
		}
	}

	public bool Unchangeable
	{
		get
		{
			gdata["Unchangeable"] = _Unchangeable;
			return _Unchangeable;
		}
		set
		{
			_Unchangeable = value;
			gdata["Unchangeable"] = value;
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

	public bool NoDrop
	{
		get
		{
			gdata["NoDrop"] = _NoDrop;
			return _NoDrop;
		}
		set
		{
			_NoDrop = value;
			gdata["NoDrop"] = value;
		}
	}

	public bool LastAreaNoDrop
	{
		get
		{
			gdata["LastAreaNoDrop"] = _LastAreaNoDrop;
			return _LastAreaNoDrop;
		}
		set
		{
			_LastAreaNoDrop = value;
			gdata["LastAreaNoDrop"] = value;
		}
	}

	public bool LastBattleNoDrop
	{
		get
		{
			gdata["LastBattleNoDrop"] = _LastBattleNoDrop;
			return _LastBattleNoDrop;
		}
		set
		{
			_LastBattleNoDrop = value;
			gdata["LastBattleNoDrop"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Item_Passive";
	}
}
