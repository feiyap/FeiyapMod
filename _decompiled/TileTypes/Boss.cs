using System.Collections.Generic;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Boss : TileType
{
	public Boss()
	{
		DontDelete = true;
		NeedSpace = 3;
		SpriteType = TILESPRITE.BOSS;
	}

	public override Color DebugColor()
	{
		return Color.magenta;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num2 = 0;
		int num3;
		int num4;
		while (true)
		{
			if (num2 >= 50)
			{
				num = num2 / 50;
			}
			num3 = Random.Range(Map.MapObject.GetLength(0) - 6, Map.MapObject.GetLength(0) - (BorderSize + 1));
			num4 = Random.Range(7, Map.MapObject.GetLength(1) - 5);
			bool flag = false;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				int num5 = 3;
				num5 = ((!(Map.EventTileList[i].Info.Type is Start)) ? (num5 - num) : (1 + (Map.MapObject.GetLength(0) + Map.MapObject.GetLength(1)) / 7));
				if (MapTile.Distance(new Vector2(num3, num4), Map.EventTileList[i].Info.Pos) <= num5)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			num2++;
		}
		return new Vector2(num3, num4);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Boss();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override void EventWall(ref HexMap Map, Vector2 Pos)
	{
		List<Vector2> list = MapTile.MapRange(Pos, 2, Map.Size);
		List<Vector2> list2 = MapTile.MapRange(Pos, 1, Map.Size);
		foreach (Vector2 item in list)
		{
			if (!(Map.MapObject[(int)item.x, (int)item.y].Info.Type is Border))
			{
				Map.MapObject[(int)item.x, (int)item.y].Info.Type = new Block();
				Map.MapObject[(int)item.x, (int)item.y].Info.Type.DontDelete = true;
			}
		}
		foreach (Vector2 item2 in list2)
		{
			list.Remove(item2);
		}
		Vector2 tile = MapTile.Neighbor(Pos, Direction.SouthWest);
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type.DontDelete = false;
		tile = MapTile.Neighbor(tile, Direction.NorthWest);
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type.DontDelete = false;
		tile = MapTile.Neighbor(tile, Direction.SouthWest);
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type = new DebugRoad();
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type.DontDelete = false;
		foreach (Vector2 item3 in list2)
		{
			Map.MapObject[(int)item3.x, (int)item3.y].Info.Type = new DebugRoad();
			Map.MapObject[(int)item3.x, (int)item3.y].Info.Type.DontDelete = true;
		}
		tile = Pos - new Vector2(2f, 0f);
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type = new TeleportTile();
		Map.MapObject[(int)tile.x, (int)tile.y].Info.Type.DontDelete = true;
		Map.EventTileList.Add(Map.MapObject[(int)tile.x, (int)tile.y]);
	}
}
