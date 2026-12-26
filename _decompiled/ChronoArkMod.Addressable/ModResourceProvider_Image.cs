using System;
using ChronoArkMod.ModData;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace ChronoArkMod.Addressable;

public class ModResourceProvider_Image : ResourceProviderBase
{
	private string id;

	public override string ProviderId => base.ProviderId + id;

	public ModResourceProvider_Image(string id)
	{
		this.id = id;
	}

	public override void Provide(ProvideHandle provideHandle)
	{
		if (provideHandle.Location.PrimaryKey == "null")
		{
			provideHandle.Complete<object>(null, status: true, null);
		}
		Sprite sprite = (provideHandle.Location.Data as ModAssetInfo.ModImageInfo).Get();
		if (sprite != null)
		{
			Type type = provideHandle.Type;
			if (type.IsAssignableFrom(typeof(Sprite)))
			{
				provideHandle.Complete(sprite, status: true, null);
			}
			else if (type.IsAssignableFrom(typeof(Texture2D)))
			{
				provideHandle.Complete(sprite.texture, status: true, null);
			}
			else
			{
				provideHandle.Complete<object>(null, status: false, new Exception((provideHandle.Location.Data as ModAssetInfo.ModImageInfo).ToString() + "Type Error"));
			}
		}
		else
		{
			provideHandle.Complete<object>(null, status: false, new Exception((provideHandle.Location.Data as ModAssetInfo.ModImageInfo).ToString() + "Load Error"));
		}
	}
}
