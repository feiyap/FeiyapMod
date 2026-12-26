using UnityEngine;

namespace TileTypes;

[SerializeField]
public class FirstChest : TileType
{
	public override Vector2 PosSet(HexMap Map)
	{
		return new Vector2(Map.StartTile.Pos.x + 1f, Map.StartTile.Pos.y);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new FirstChest();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
