using UnityEngine;

namespace TileTypes;

[SerializeField]
public class GrandCasino : BlockEvent
{
	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new GrandCasino();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
