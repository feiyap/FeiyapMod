using UnityEngine;

namespace TileTypes_Iso;

public class Block : TileType_Iso
{
	public Block()
	{
		Wall = true;
		FogWall = true;
	}

	public override Color DebugColor()
	{
		return Color.gray;
	}
}
