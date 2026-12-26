using UnityEngine;

namespace ChronoArkMod.ModData;

public static class AssetManager
{
	public static Texture2D ModTexture2D(string key)
	{
		return AddressableLoadManager.LoadAsyncCompletion<Texture2D>(key, AddressableLoadManager.ManageType.None);
	}

	public static GameObject Load(string path)
	{
		return AddressableLoadManager.LoadAsyncCompletion<GameObject>(path, AddressableLoadManager.ManageType.None);
	}

	public static T LoadObject<T>(string path) where T : Object
	{
		return AddressableLoadManager.LoadAsyncCompletion<T>(path, AddressableLoadManager.ManageType.None);
	}

	public static Sprite ModSprite(string key)
	{
		return AddressableLoadManager.LoadAsyncCompletion<Sprite>(key, AddressableLoadManager.ManageType.None);
	}
}
