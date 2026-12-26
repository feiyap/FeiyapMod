using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Road : TileType
{
	public override Color DebugColor()
	{
		return Color.white;
	}
}
