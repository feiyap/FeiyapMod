using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomImageDatasGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private List<string> _Sprites = new List<string>();

	public List<string> Sprites
	{
		get
		{
			gdata["Sprites"] = _Sprites;
			return _Sprites;
		}
		set
		{
			_Sprites = value;
			gdata["Sprites"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "ImageDatas";
	}
}
