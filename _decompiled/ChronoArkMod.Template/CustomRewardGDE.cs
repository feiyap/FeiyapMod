using System.Collections.Generic;
using UnityEngine;

namespace ChronoArkMod.Template;

public abstract class CustomRewardGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private Vector3 _Soul;

	private Vector3 _Gold;

	private string _Consume = "null";

	private int _Passive;

	private Vector2 _ItemNum;

	private Vector3 _Crystal;

	private int _Active;

	private Vector3 _ItemKey;

	private Vector3 _Heal;

	private List<string> _Item_Consume = new List<string>();

	private List<string> _Item_Passive = new List<string>();

	private List<string> _Item_Equip = new List<string>();

	private Vector3 _TimeMoney;

	private string _Equip = "null";

	private int _PublicSkill;

	private string _Item_PublicSkill = "null";

	private int _Scroll;

	private List<string> _Reward_Extended = new List<string>();

	private int _Potions;

	public Vector3 Soul
	{
		get
		{
			gdata["Soul"] = _Soul;
			return _Soul;
		}
		set
		{
			_Soul = value;
			gdata["Soul"] = value;
		}
	}

	public Vector3 Gold
	{
		get
		{
			gdata["Gold"] = _Gold;
			return _Gold;
		}
		set
		{
			_Gold = value;
			gdata["Gold"] = value;
		}
	}

	public string Consume
	{
		get
		{
			gdata["Consume"] = _Consume;
			return _Consume;
		}
		set
		{
			_Consume = value;
			gdata["Consume"] = value;
		}
	}

	public int Passive
	{
		get
		{
			gdata["Passive"] = _Passive;
			return _Passive;
		}
		set
		{
			_Passive = value;
			gdata["Passive"] = value;
		}
	}

	public Vector2 ItemNum
	{
		get
		{
			gdata["ItemNum"] = _ItemNum;
			return _ItemNum;
		}
		set
		{
			_ItemNum = value;
			gdata["ItemNum"] = value;
		}
	}

	public Vector3 Crystal
	{
		get
		{
			gdata["Crystal"] = _Crystal;
			return _Crystal;
		}
		set
		{
			_Crystal = value;
			gdata["Crystal"] = value;
		}
	}

	public int Active
	{
		get
		{
			gdata["Active"] = _Active;
			return _Active;
		}
		set
		{
			_Active = value;
			gdata["Active"] = value;
		}
	}

	public Vector3 ItemKey
	{
		get
		{
			gdata["ItemKey"] = _ItemKey;
			return _ItemKey;
		}
		set
		{
			_ItemKey = value;
			gdata["ItemKey"] = value;
		}
	}

	public Vector3 Heal
	{
		get
		{
			gdata["Heal"] = _Heal;
			return _Heal;
		}
		set
		{
			_Heal = value;
			gdata["Heal"] = value;
		}
	}

	public List<string> Item_Consume
	{
		get
		{
			gdata["Item_Consume"] = _Item_Consume;
			return _Item_Consume;
		}
		set
		{
			_Item_Consume = value;
			gdata["Item_Consume"] = value;
		}
	}

	public List<string> Item_Passive
	{
		get
		{
			gdata["Item_Passive"] = _Item_Passive;
			return _Item_Passive;
		}
		set
		{
			_Item_Passive = value;
			gdata["Item_Passive"] = value;
		}
	}

	public List<string> Item_Equip
	{
		get
		{
			gdata["Item_Equip"] = _Item_Equip;
			return _Item_Equip;
		}
		set
		{
			_Item_Equip = value;
			gdata["Item_Equip"] = value;
		}
	}

	public Vector3 TimeMoney
	{
		get
		{
			gdata["TimeMoney"] = _TimeMoney;
			return _TimeMoney;
		}
		set
		{
			_TimeMoney = value;
			gdata["TimeMoney"] = value;
		}
	}

	public string Equip
	{
		get
		{
			gdata["Equip"] = _Equip;
			return _Equip;
		}
		set
		{
			_Equip = value;
			gdata["Equip"] = value;
		}
	}

	public int PublicSkill
	{
		get
		{
			gdata["PublicSkill"] = _PublicSkill;
			return _PublicSkill;
		}
		set
		{
			_PublicSkill = value;
			gdata["PublicSkill"] = value;
		}
	}

	public string Item_PublicSkill
	{
		get
		{
			gdata["Item_PublicSkill"] = _Item_PublicSkill;
			return _Item_PublicSkill;
		}
		set
		{
			_Item_PublicSkill = value;
			gdata["Item_PublicSkill"] = value;
		}
	}

	public int Scroll
	{
		get
		{
			gdata["Scroll"] = _Scroll;
			return _Scroll;
		}
		set
		{
			_Scroll = value;
			gdata["Scroll"] = value;
		}
	}

	public List<string> Reward_Extended
	{
		get
		{
			gdata["Reward_Extended"] = _Reward_Extended;
			return _Reward_Extended;
		}
		set
		{
			_Reward_Extended = value;
			gdata["Reward_Extended"] = value;
		}
	}

	public int Potions
	{
		get
		{
			gdata["Potions"] = _Potions;
			return _Potions;
		}
		set
		{
			_Potions = value;
			gdata["Potions"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Reward";
	}
}
