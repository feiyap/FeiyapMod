using UnityEngine;

public static class ExtensionMethods
{
	public static void DestroyChildren(this Transform root)
	{
		foreach (Transform item in root)
		{
			Object.Destroy(item.gameObject);
		}
	}
}
