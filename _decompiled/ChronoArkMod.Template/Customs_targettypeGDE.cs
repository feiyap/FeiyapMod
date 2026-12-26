namespace ChronoArkMod.Template;

public abstract class Customs_targettypeGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private bool _EXIT;

	public bool EXIT
	{
		get
		{
			gdata["EXIT"] = _EXIT;
			return _EXIT;
		}
		set
		{
			_EXIT = value;
			gdata["EXIT"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "s_targettype";
	}
}
