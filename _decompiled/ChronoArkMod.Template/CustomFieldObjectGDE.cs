namespace ChronoArkMod.Template;

public abstract class CustomFieldObjectGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Object = "";

	private string _Name = "";

	private bool _Rare;

	private string _Desc = "";

	private string _Object2 = "";

	private string _Script = "";

	private string _Object3 = "";

	private string _Object4 = "";

	public string Object
	{
		get
		{
			gdata["Object"] = _Object;
			return _Object;
		}
		set
		{
			_Object = value;
			gdata["Object"] = value;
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

	public bool Rare
	{
		get
		{
			gdata["Rare"] = _Rare;
			return _Rare;
		}
		set
		{
			_Rare = value;
			gdata["Rare"] = value;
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

	public string Object2
	{
		get
		{
			gdata["Object2"] = _Object2;
			return _Object2;
		}
		set
		{
			_Object2 = value;
			gdata["Object2"] = value;
		}
	}

	public string Script
	{
		get
		{
			gdata["Script"] = _Script;
			return _Script;
		}
		set
		{
			_Script = value;
			gdata["Script"] = value;
		}
	}

	public string Object3
	{
		get
		{
			gdata["Object3"] = _Object3;
			return _Object3;
		}
		set
		{
			_Object3 = value;
			gdata["Object3"] = value;
		}
	}

	public string Object4
	{
		get
		{
			gdata["Object4"] = _Object4;
			return _Object4;
		}
		set
		{
			_Object4 = value;
			gdata["Object4"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "FieldObject";
	}
}
