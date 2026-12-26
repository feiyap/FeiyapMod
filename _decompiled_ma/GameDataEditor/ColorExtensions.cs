using System.Globalization;
using UnityEngine;

namespace GameDataEditor;

public static class ColorExtensions
{
	public static string ToHexString(this Color32 color)
	{
		return string.Format("#{0}{1}{2}", color.r.ToString("x2"), color.g.ToString("x2"), color.b.ToString("x2"));
	}

	public static Color ToColor(this string hex)
	{
		return hex.ToColor32();
	}

	public static Color32 ToColor32(this string hex)
	{
		if (string.IsNullOrEmpty(hex))
		{
			return default(Color32);
		}
		hex = hex.Replace("#", "");
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		return new Color32(r, g, b, 1);
	}

	public static bool NearlyEqual(this Color variable, Color other)
	{
		if (variable.r.NearlyEqual(other.r) && variable.g.NearlyEqual(other.g) && variable.b.NearlyEqual(other.b))
		{
			return variable.a.NearlyEqual(other.a);
		}
		return false;
	}
}
