using UnityEngine;

namespace TileTypes;

[SerializeField]
public class FakeWall : TileType
{
	public FakeWall()
	{
		FakeWall = true;
		Wall = true;
	}

	public override Color DebugColor()
	{
		return Color.white;
	}
}
