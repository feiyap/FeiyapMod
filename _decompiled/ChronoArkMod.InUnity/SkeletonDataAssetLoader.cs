using System.Linq;
using Spine.Unity;
using UnityEngine;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class SkeletonDataAssetLoader : ChronoArkAssetLoader
{
	public string dataname;

	public SkeletonDataAsset dataAsset;

	public override void Load()
	{
		SkeletonDataAsset();
	}

	public void SkeletonDataAsset()
	{
		if (dataAsset == null)
		{
			if (!string.IsNullOrEmpty(dataname))
			{
				SkeletonDataAsset skeletonDataAsset = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<SkeletonAnimation>()).FirstOrDefault((SkeletonAnimation r) => r.skeletonDataAsset?.name == dataname)?.skeletonDataAsset;
				GetComponent<SkeletonAnimation>().skeletonDataAsset = skeletonDataAsset;
				GetComponent<SkeletonAnimation>().Initialize(overwrite: true);
			}
		}
		else
		{
			GetComponent<SkeletonAnimation>().skeletonDataAsset = dataAsset;
		}
	}
}
