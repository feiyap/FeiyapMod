using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Reverofoblivion : BlockEvent
{
	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Reverofoblivion();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
