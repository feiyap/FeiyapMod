namespace ChronoArkMod.Template;

public abstract class CustomItem_FriendshipGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _name = "";

	private string _Description = "";

	private string _Icon = "";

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
		return "Item_Friendship";
	}
}
