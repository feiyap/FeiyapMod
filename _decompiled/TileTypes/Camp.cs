using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Camp : TileType
{
	public Camp()
	{
		Wall = false;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Block();
	}
}
