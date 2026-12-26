using System.Collections.Generic;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class ChainEvent : TileType
{
	public List<Vector2Int> MainEvOb = new List<Vector2Int>();

	public ChainEvent()
	{
		Wall = false;
		DontDelete = true;
		NeedSpace = 2;
		SpriteType = TILESPRITE.NULL;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		BlockEvent blockEvent = new BlockEvent();
		Vector2 pos = MapTile.Neighbor(Pos, Direction.NorthEast);
		blockEvent.Add(ref Map, pos);
		list.Add(new Vector2Int((int)pos.x, (int)pos.y));
		pos = MapTile.Neighbor(Pos, Direction.NorthWest);
		blockEvent.Add(ref Map, pos);
		list.Add(new Vector2Int((int)pos.x, (int)pos.y));
		pos = MapTile.Neighbor(Pos, Direction.SouthEast);
		Map.MapObject[(int)pos.x, (int)pos.y].Info.Type = new Road();
		Map.MapObject[(int)pos.x, (int)pos.y].Info.Type.DontDelete = true;
		pos = MapTile.Neighbor(Pos, Direction.SouthWest);
		Map.MapObject[(int)pos.x, (int)pos.y].Info.Type = new Road();
		Map.MapObject[(int)pos.x, (int)pos.y].Info.Type.DontDelete = true;
		ChainEvent chainEvent = new ChainEvent();
		chainEvent.MainEvOb = list;
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = chainEvent;
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type.DontDelete = true;
	}
}
