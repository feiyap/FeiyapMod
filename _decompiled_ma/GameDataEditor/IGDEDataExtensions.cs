using System.Collections.Generic;

namespace GameDataEditor;

public static class IGDEDataExtensions
{
	public static string SchemaName<T>(this T variable) where T : IGDEData
	{
		string text = typeof(T).ToString();
		text = text.Replace("GameDataEditor.", string.Empty);
		return text.Substring(3, text.Length - 7);
	}

	public static string SchemaName<T>(this List<T> variable) where T : IGDEData
	{
		string text = typeof(T).ToString();
		text = text.Replace("GameDataEditor.", string.Empty);
		return text.Substring(3, text.Length - 7);
	}

	public static string SchemaName<T>(this List<List<T>> variable) where T : IGDEData
	{
		string text = typeof(T).ToString();
		text = text.Replace("GameDataEditor.", string.Empty);
		return text.Substring(3, text.Length - 7);
	}
}
