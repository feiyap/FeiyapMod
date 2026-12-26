namespace ChronoArkMod.Template;

public abstract class CustomSkillKeywordGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private string _Desc = "";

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

	internal override string GetSchema()
	{
		return "SkillKeyword";
	}
}
