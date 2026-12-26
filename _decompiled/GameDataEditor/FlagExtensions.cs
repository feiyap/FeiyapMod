using System;
using System.Collections.Generic;

namespace GameDataEditor;

public static class FlagExtensions
{
	public static bool IsSet(this Enum variable, Enum flag)
	{
		ulong num = Convert.ToUInt64(variable);
		ulong num2 = Convert.ToUInt64(flag);
		return (num & num2) == num2;
	}

	public static bool NullOrEmpty<T>(this List<T> list)
	{
		if (list == null)
		{
			return true;
		}
		if (list.Count == 0)
		{
			return true;
		}
		foreach (T item in list)
		{
			if (!item.Equals(null))
			{
				return false;
			}
		}
		return true;
	}
}
