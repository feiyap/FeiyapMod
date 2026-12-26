namespace ChronoArkMod.Template;

public abstract class CustomItem_PotionsGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private bool _Lock;

	private string _BattleUse = "null";

	private string _image = "";

	private string _name = "";

	private string _Description = "";

	private int _PotionValue;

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

	public string BattleUse
	{
		get
		{
			gdata["BattleUse"] = _BattleUse;
			return _BattleUse;
		}
		set
		{
			_BattleUse = value;
			gdata["BattleUse"] = value;
		}
	}

	public string image
	{
		get
		{
			gdata["image"] = _image;
			return _image;
		}
		set
		{
			_image = value;
			gdata["image"] = value;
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

	public int PotionValue
	{
		get
		{
			gdata["PotionValue"] = _PotionValue;
			return _PotionValue;
		}
		set
		{
			_PotionValue = value;
			gdata["PotionValue"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Item_Potions";
	}
}
