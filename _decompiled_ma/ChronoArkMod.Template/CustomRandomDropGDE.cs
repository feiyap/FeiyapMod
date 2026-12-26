namespace ChronoArkMod.Template;

public abstract class CustomRandomDropGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private int _Common;

	private int _UnCommon;

	private int _Rare;

	private int _Unique;

	private int _Legendary;

	private int _NoItem;

	public int Common
	{
		get
		{
			gdata["Common"] = _Common;
			return _Common;
		}
		set
		{
			_Common = value;
			gdata["Common"] = value;
		}
	}

	public int UnCommon
	{
		get
		{
			gdata["UnCommon"] = _UnCommon;
			return _UnCommon;
		}
		set
		{
			_UnCommon = value;
			gdata["UnCommon"] = value;
		}
	}

	public int Rare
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

	public int Unique
	{
		get
		{
			gdata["Unique"] = _Unique;
			return _Unique;
		}
		set
		{
			_Unique = value;
			gdata["Unique"] = value;
		}
	}

	public int Legendary
	{
		get
		{
			gdata["Legendary"] = _Legendary;
			return _Legendary;
		}
		set
		{
			_Legendary = value;
			gdata["Legendary"] = value;
		}
	}

	public int NoItem
	{
		get
		{
			gdata["NoItem"] = _NoItem;
			return _NoItem;
		}
		set
		{
			_NoItem = value;
			gdata["NoItem"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "RandomDrop";
	}
}
