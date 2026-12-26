using UnityEngine;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class BattleMapSkyBoxLoader : MaterialLoader
{
	public override void Load()
	{
		if (material2 == null)
		{
			material2 = GetMaterial();
			GetComponent<BattleMap>().SkyBox = material2;
		}
	}
}
