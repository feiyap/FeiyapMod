using System.Collections.Generic;

namespace ChronoArkMod;

public abstract class CustomSchemaGDE : CustomGDE
{
	public virtual Dictionary<string, object> Gdata
	{
		get
		{
			return gdata;
		}
		set
		{
			gdata = value;
		}
	}

	public abstract string GetSchema_Custom();

	internal override string GetSchema()
	{
		return GetSchema_Custom();
	}
}
