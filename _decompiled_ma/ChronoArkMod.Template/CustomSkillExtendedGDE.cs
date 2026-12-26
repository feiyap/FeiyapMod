namespace ChronoArkMod.Template;

public abstract class CustomSkillExtendedGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Image = "";

	private string _Des = "";

	private string _ClassName = "";

	private string _Particle = "";

	private bool _AlwaysParticle;

	private string _IsIcon = "";

	private string _Name = "";

	private bool _Debuff;

	private bool _IsOnesInit;

	private bool _Drop;

	private string _EnforceString = "";

	private string _NeedCharacter = "";

	public string Image
	{
		get
		{
			gdata["Image"] = _Image;
			return _Image;
		}
		set
		{
			_Image = value;
			gdata["Image"] = value;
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

	public string Particle
	{
		get
		{
			gdata["Particle"] = _Particle;
			return _Particle;
		}
		set
		{
			_Particle = value;
			gdata["Particle"] = value;
		}
	}

	public bool AlwaysParticle
	{
		get
		{
			gdata["AlwaysParticle"] = _AlwaysParticle;
			return _AlwaysParticle;
		}
		set
		{
			_AlwaysParticle = value;
			gdata["AlwaysParticle"] = value;
		}
	}

	public string IsIcon
	{
		get
		{
			gdata["IsIcon"] = _IsIcon;
			return _IsIcon;
		}
		set
		{
			_IsIcon = value;
			gdata["IsIcon"] = value;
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

	public bool Debuff
	{
		get
		{
			gdata["Debuff"] = _Debuff;
			return _Debuff;
		}
		set
		{
			_Debuff = value;
			gdata["Debuff"] = value;
		}
	}

	public bool IsOnesInit
	{
		get
		{
			gdata["IsOnesInit"] = _IsOnesInit;
			return _IsOnesInit;
		}
		set
		{
			_IsOnesInit = value;
			gdata["IsOnesInit"] = value;
		}
	}

	public bool Drop
	{
		get
		{
			gdata["Drop"] = _Drop;
			return _Drop;
		}
		set
		{
			_Drop = value;
			gdata["Drop"] = value;
		}
	}

	public string EnforceString
	{
		get
		{
			gdata["EnforceString"] = _EnforceString;
			return _EnforceString;
		}
		set
		{
			_EnforceString = value;
			gdata["EnforceString"] = value;
		}
	}

	public string NeedCharacter
	{
		get
		{
			gdata["NeedCharacter"] = _NeedCharacter;
			return _NeedCharacter;
		}
		set
		{
			_NeedCharacter = value;
			gdata["NeedCharacter"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "SkillExtended";
	}
}
