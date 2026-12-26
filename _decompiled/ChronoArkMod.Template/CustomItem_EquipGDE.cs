using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomItem_EquipGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _name = "";

	private string _image = "";

	private string _Description = "";

	private string _Equip_Script = "";

	private bool _Lock;

	private int _TimeMoneyPrice;

	private string _Itemclass = "null";

	private List<string> _EquipSkill = new List<string>();

	private bool _Off;

	private bool _SpecialUnlock;

	private bool _NoDrop;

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

	public string Equip_Script
	{
		get
		{
			gdata["Equip_Script"] = _Equip_Script;
			return _Equip_Script;
		}
		set
		{
			_Equip_Script = value;
			gdata["Equip_Script"] = value;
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

	public string Itemclass
	{
		get
		{
			gdata["Itemclass"] = _Itemclass;
			return _Itemclass;
		}
		set
		{
			_Itemclass = value;
			gdata["Itemclass"] = value;
		}
	}

	public List<string> EquipSkill
	{
		get
		{
			gdata["EquipSkill"] = _EquipSkill;
			return _EquipSkill;
		}
		set
		{
			_EquipSkill = value;
			gdata["EquipSkill"] = value;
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

	internal override string GetSchema()
	{
		return "Item_Equip";
	}
}
