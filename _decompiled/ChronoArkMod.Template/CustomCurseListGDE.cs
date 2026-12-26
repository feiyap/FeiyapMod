namespace ChronoArkMod.Template;

public abstract class CustomCurseListGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private bool _Special;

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

	public bool Special
	{
		get
		{
			gdata["Special"] = _Special;
			return _Special;
		}
		set
		{
			_Special = value;
			gdata["Special"] = value;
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
		return "CurseList";
	}
}
