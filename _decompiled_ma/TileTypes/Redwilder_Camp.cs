using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Redwilder_Camp : TileType
{
	public Redwilder_Camp()
	{
		Wall = false;
		DontDelete = true;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Redwilder_Camp();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
