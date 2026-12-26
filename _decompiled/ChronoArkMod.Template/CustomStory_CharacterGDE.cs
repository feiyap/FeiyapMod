namespace ChronoArkMod.Template;

public abstract class CustomStory_CharacterGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Name = "";

	private string _Birthday = "";

	private string _Height = "";

	private string _Age = "";

	private string _Hobby = "";

	private string _Position = "";

	private string _Comment = "";

	private string _Department = "null";

	private string _EngName = "";

	private string _IDCard = "";

	private string _Select = "";

	private bool _Public;

	private bool _Phoenix;

	private string _Comment_Writer = "";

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

	public string Birthday
	{
		get
		{
			gdata["Birthday"] = _Birthday;
			return _Birthday;
		}
		set
		{
			_Birthday = value;
			gdata["Birthday"] = value;
		}
	}

	public string Height
	{
		get
		{
			gdata["Height"] = _Height;
			return _Height;
		}
		set
		{
			_Height = value;
			gdata["Height"] = value;
		}
	}

	public string Age
	{
		get
		{
			gdata["Age"] = _Age;
			return _Age;
		}
		set
		{
			_Age = value;
			gdata["Age"] = value;
		}
	}

	public string Hobby
	{
		get
		{
			gdata["Hobby"] = _Hobby;
			return _Hobby;
		}
		set
		{
			_Hobby = value;
			gdata["Hobby"] = value;
		}
	}

	public string Position
	{
		get
		{
			gdata["Position"] = _Position;
			return _Position;
		}
		set
		{
			_Position = value;
			gdata["Position"] = value;
		}
	}

	public string Comment
	{
		get
		{
			gdata["Comment"] = _Comment;
			return _Comment;
		}
		set
		{
			_Comment = value;
			gdata["Comment"] = value;
		}
	}

	public string Department
	{
		get
		{
			gdata["Department"] = _Department;
			return _Department;
		}
		set
		{
			_Department = value;
			gdata["Department"] = value;
		}
	}

	public string EngName
	{
		get
		{
			gdata["EngName"] = _EngName;
			return _EngName;
		}
		set
		{
			_EngName = value;
			gdata["EngName"] = value;
		}
	}

	public string IDCard
	{
		get
		{
			gdata["IDCard"] = _IDCard;
			return _IDCard;
		}
		set
		{
			_IDCard = value;
			gdata["IDCard"] = value;
		}
	}

	public string Select
	{
		get
		{
			gdata["Select"] = _Select;
			return _Select;
		}
		set
		{
			_Select = value;
			gdata["Select"] = value;
		}
	}

	public bool Public
	{
		get
		{
			gdata["Public"] = _Public;
			return _Public;
		}
		set
		{
			_Public = value;
			gdata["Public"] = value;
		}
	}

	public bool Phoenix
	{
		get
		{
			gdata["Phoenix"] = _Phoenix;
			return _Phoenix;
		}
		set
		{
			_Phoenix = value;
			gdata["Phoenix"] = value;
		}
	}

	public string Comment_Writer
	{
		get
		{
			gdata["Comment_Writer"] = _Comment_Writer;
			return _Comment_Writer;
		}
		set
		{
			_Comment_Writer = value;
			gdata["Comment_Writer"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Story_Character";
	}
}
