namespace ChronoArkMod.Template;

public abstract class CustomEnchantListGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private string _ClassName = "";

	private bool _CurseOption;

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

	public string ClassName
	{
		get
		{
			gdata["ClassName"] = _ClassName;
			return _ClassName;
		}
		set
		{
			_ClassName = value;
			gdata["ClassName"] = value;
		}
	}

	public bool CurseOption
	{
		get
		{
			gdata["CurseOption"] = _CurseOption;
			return _CurseOption;
		}
		set
		{
			_CurseOption = value;
			gdata["CurseOption"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "EnchantList";
	}
}
