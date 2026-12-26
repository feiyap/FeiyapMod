using UnityEngine;

namespace TileTypes_Iso;

public class Border : TileType_Iso
{
	public Border()
	{
		DontDelete = true;
		Wall = true;
		FogWall = true;
	}

	public override Color DebugColor()
	{
		return Color.black;
	}
}
