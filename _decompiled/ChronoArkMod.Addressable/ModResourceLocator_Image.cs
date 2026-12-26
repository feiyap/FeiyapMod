using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace ChronoArkMod.Addressable;

public class ModResourceLocator_Image : IResourceLocator
{
	private string id;

	private int Seed;

	public string LocatorId => "ModResourceLocator_Image" + info.id;

	public virtual IEnumerable<object> Keys => new object[0];

	private ModInfo info => ModManager.getModInfo(id);

	public ModResourceLocator_Image(string id)
	{
		this.id = id;
		Seed = UnityEngine.Random.Range(0, int.MaxValue);
	}

	public bool Locate(object key, Type type, out IList<IResourceLocation> locations)
	{
		locations = new List<IResourceLocation>();
		if (key is string)
		{
			string text = (string)key;
			if ((type.IsAssignableFrom(typeof(Sprite)) || type.IsAssignableFrom(typeof(Texture2D))) && info.assetInfo.ModImageInfos.ContainsKey(text))
			{
				ResourceLocationBase resourceLocationBase = new ResourceLocationBase("ModImage", text + Seed, typeof(ModResourceProvider_Image).FullName + info.id, type);
				resourceLocationBase.Data = info.assetInfo.ModImageInfos[text];
				locations = new List<IResourceLocation> { resourceLocationBase };
				return true;
			}
		}
		return false;
	}
}
