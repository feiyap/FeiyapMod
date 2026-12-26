using System;

namespace GameDataEditor;

public static class ArrayExtensions
{
	public static bool IsValidIndex(this Array variable, int index)
	{
		if (index > -1 && variable != null)
		{
			return index < variable.Length;
		}
		return false;
	}
}
