namespace ChronoArkMod;

public static class ModByCodes
{
	public static string ModKey<Mod, GDE>() where Mod : ModDefinition where GDE : CustomGDE
	{
		return Singleton<Mod>.Instance.ModKey<GDE>();
	}

	public static string ModKey<GDE>() where GDE : CustomGDE
	{
		return Singleton<GDE>.Instance.key;
	}
}
