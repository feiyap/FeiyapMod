using System.Collections.Generic;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class MiniBoss : Boss
{
	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Pos = MapTile.Neighbor(Pos, Direction.SouthEast);
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new MiniBoss();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override void EventWall(ref HexMap Map, Vector2 Pos)
	{
		List<Vector2> list = MapTile.MapRange(Pos, 2, Map.Size);
		List<Vector2> list2 = MapTile.MapRange(Pos, 1, Map.Size);
		Vector2 vector = Pos;
		foreach (Vector2 item in list)
		{
			if (!(Map.MapObject[(int)item.x, (int)item.y].Info.Type is Border))
			{
				Map.MapObject[(int)item.x, (int)item.y].Info.Type = new Block();
				Map.MapObject[(int)item.x, (int)item.y].Info.Type.DontDelete = true;
			}
		}
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		vector = MapTile.Neighbor(Pos, Direction.SouthEast);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		vector = MapTile.Neighbor(Pos, Direction.South);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		vector = MapTile.Neighbor(Pos, Direction.SouthWest);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		foreach (Vector2 item2 in list2)
		{
			Map.MapObject[(int)item2.x, (int)item2.y].Info.Type.DontDelete = true;
		}
		vector = Pos - new Vector2(2f, 0f);
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type = new TeleportTile();
		Map.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete = true;
		Map.EventTileList.Add(Map.MapObject[(int)vector.x, (int)vector.y]);
	}
}
