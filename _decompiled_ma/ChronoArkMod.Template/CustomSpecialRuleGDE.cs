using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomSpecialRuleGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private string _Desc = "";

	private string _Icon = "";

	private int _Difficulty;

	private string _SimpleText = "";

	private List<string> _Reward = new List<string>();

	private List<int> _RewardCount = new List<int>();

	private bool _Except;

	private string _SubClassName = "";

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

	public string Icon
	{
		get
		{
			gdata["Icon"] = _Icon;
			return _Icon;
		}
		set
		{
			_Icon = value;
			gdata["Icon"] = value;
		}
	}

	public int Difficulty
	{
		get
		{
			gdata["Difficulty"] = _Difficulty;
			return _Difficulty;
		}
		set
		{
			_Difficulty = value;
			gdata["Difficulty"] = value;
		}
	}

	public string SimpleText
	{
		get
		{
			gdata["SimpleText"] = _SimpleText;
			return _SimpleText;
		}
		set
		{
			_SimpleText = value;
			gdata["SimpleText"] = value;
		}
	}

	public List<string> Reward
	{
		get
		{
			gdata["Reward"] = _Reward;
			return _Reward;
		}
		set
		{
			_Reward = value;
			gdata["Reward"] = value;
		}
	}

	public List<int> RewardCount
	{
		get
		{
			gdata["RewardCount"] = _RewardCount;
			return _RewardCount;
		}
		set
		{
			_RewardCount = value;
			gdata["RewardCount"] = value;
		}
	}

	public bool Except
	{
		get
		{
			gdata["Except"] = _Except;
			return _Except;
		}
		set
		{
			_Except = value;
			gdata["Except"] = value;
		}
	}

	public string SubClassName
	{
		get
		{
			gdata["SubClassName"] = _SubClassName;
			return _SubClassName;
		}
		set
		{
			_SubClassName = value;
			gdata["SubClassName"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "SpecialRule";
	}
}
