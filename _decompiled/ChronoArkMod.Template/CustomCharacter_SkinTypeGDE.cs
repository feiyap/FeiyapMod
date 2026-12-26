namespace ChronoArkMod.Template;

public abstract class CustomCharacter_SkinTypeGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private int _Order;

	public int Order
	{
		get
		{
			gdata["Order"] = _Order;
			return _Order;
		}
		set
		{
			_Order = value;
			gdata["Order"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Character_SkinType";
	}
}
