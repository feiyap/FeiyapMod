using UnityEngine;

namespace TileTypes;

public class Stage6ChestKey : TileType
{
	public Stage6ChestKey()
	{
		Wall = false;
		DontDelete = true;
		SpriteType = TILESPRITE.EVENT;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Stage6ChestKey();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override void EventWall(ref HexMap Map, Vector2 Pos)
	{
		foreach (Vector2 item in MapTile.MapRange(Pos, 1, Map.Size))
		{
			if (!(Map.MapObject[(int)item.x, (int)item.y].Info.Type is Border) && (item == MapTile.Neighbor(Pos, Direction.North) || item == MapTile.Neighbor(Pos, Direction.NorthEast) || item == MapTile.Neighbor(Pos, Direction.NorthWest)) && !Map.MapObject[(int)item.x, (int)item.y].Info.Type.DontDelete)
			{
				Map.MapObject[(int)item.x, (int)item.y].Info.Type = new Block();
				if (item == MapTile.Neighbor(Pos, Direction.North))
				{
					Map.MapObject[(int)item.x, (int)item.y].Info.Type.DontDelete = true;
				}
			}
		}
		Vector2 vector = MapTile.Neighbor(Pos, Direction.SouthEast);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		vector = MapTile.Neighbor(Pos, Direction.South);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		vector = MapTile.Neighbor(Pos, Direction.SouthWest);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
	}
}
