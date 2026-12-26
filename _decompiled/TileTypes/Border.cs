using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Border : TileType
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
