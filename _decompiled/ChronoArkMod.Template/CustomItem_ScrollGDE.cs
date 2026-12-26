namespace ChronoArkMod.Template;

public abstract class CustomItem_ScrollGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private bool _Lock;

	private string _name = "";

	private string _Description = "";

	private string _SubClassName = "";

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
		return "Item_Scroll";
	}
}
