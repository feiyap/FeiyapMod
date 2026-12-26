using System;

namespace Dialogical;

public static class Helpers
{
	private static Random _random = new Random();

	public static long GetRandomLong()
	{
		return (long)(_random.NextDouble() * 9.223372036854776E+18);
	}

	public static bool ContainsAny(this string original, string ofThese)
	{
		return original.IndexOfAny(ofThese.ToCharArray()) != -1;
	}
}
