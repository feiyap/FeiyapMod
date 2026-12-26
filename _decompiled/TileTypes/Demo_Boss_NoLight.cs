using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Demo_Boss_NoLight : TileType
{
	public Demo_Boss_NoLight()
	{
		FogWall = true;
	}
}
