namespace ChronoArkMod.Template;

public abstract class CustomGameobjectDatasGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Gameobject = "";

	public string Gameobject
	{
		get
		{
			gdata["Gameobject"] = _Gameobject;
			return _Gameobject;
		}
		set
		{
			_Gameobject = value;
			gdata["Gameobject"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "GameobjectDatas";
	}
}
