namespace ChronoArkMod.Template;

public abstract class CustomSkillUpgradeGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Desc = "";

	private string _Class = "";

	private string _Character = "";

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

	public string Class
	{
		get
		{
			gdata["Class"] = _Class;
			return _Class;
		}
		set
		{
			_Class = value;
			gdata["Class"] = value;
		}
	}

	public string Character
	{
		get
		{
			gdata["Character"] = _Character;
			return _Character;
		}
		set
		{
			_Character = value;
			gdata["Character"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "SkillUpgrade";
	}
}
