using UnityEngine;

namespace GameDataEditor;

public static class VectorExtensions
{
	public static bool NearlyEqual(this Vector3 variable, Vector3 other)
	{
		if (variable.x.NearlyEqual(other.x) && variable.y.NearlyEqual(other.y))
		{
			return variable.z.NearlyEqual(other.z);
		}
		return false;
	}
}
