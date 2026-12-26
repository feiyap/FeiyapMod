using UnityEngine;

namespace TileTypes;

[SerializeField]
public class DebugRoad : TileType
{
	public override Color DebugColor()
	{
		return Color.cyan;
	}
}
