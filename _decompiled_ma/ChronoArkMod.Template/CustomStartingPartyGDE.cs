namespace ChronoArkMod.Template;

public abstract class CustomStartingPartyGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _RefPreset = "null";

	private string _Name = "";

	private string _Des = "";

	public string RefPreset
	{
		get
		{
			gdata["RefPreset"] = _RefPreset;
			return _RefPreset;
		}
		set
		{
			_RefPreset = value;
			gdata["RefPreset"] = value;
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

	public string Des
	{
		get
		{
			gdata["Des"] = _Des;
			return _Des;
		}
		set
		{
			_Des = value;
			gdata["Des"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "StartingParty";
	}
}
