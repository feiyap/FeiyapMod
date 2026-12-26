using System;
using System.Collections.Generic;

namespace ChronoArkMod;

internal static class ListExtensions
{
	public static void ForEach<T>(this IEnumerable<T> ie, Action<T> action)
	{
		foreach (T item in ie)
		{
			action(item);
		}
	}
}
