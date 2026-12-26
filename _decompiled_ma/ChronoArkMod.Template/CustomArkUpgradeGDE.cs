namespace ChronoArkMod.Template;

public abstract class CustomArkUpgradeGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private int _Price;

	private int _LockNum;

	private string _Desc = "";

	private string _Name = "";

	private string _Icon = "";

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

	public int LockNum
	{
		get
		{
			gdata["LockNum"] = _LockNum;
			return _LockNum;
		}
		set
		{
			_LockNum = value;
			gdata["LockNum"] = value;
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

	internal override string GetSchema()
	{
		return "ArkUpgrade";
	}
}
