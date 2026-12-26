using UnityEngine;

namespace TileTypes;

[SerializeField]
public class BlockEvent : TileType
{
	public override Color DebugColor()
	{
		return Color.black;
	}

	public BlockEvent()
	{
		MonsterEvent = true;
		Wall = true;
		DontDelete = true;
		NeedSpace = 1;
		SpriteType = TILESPRITE.EVENT;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num3;
		int num4;
		int num5;
		while (true)
		{
			int num2 = 0;
			if (num >= 50)
			{
				num2 = num / 50;
			}
			num3 = Random.Range(BorderSize, Map.MapObject.GetLength(0) - BorderSize);
			num4 = Random.Range(BorderSize, Map.MapObject.GetLength(1) - BorderSize);
			bool flag = false;
			num5 = (int)(Map.Size.x * Map.Size.y / 200f);
			if (num5 <= 2)
			{
				num5 = 3;
			}
			num5 -= num2;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is BlockEvent || Map.EventTileList[i].Info.Type is Start)
				{
					num5 = (Map.MapObject.GetLength(0) + Map.MapObject.GetLength(1)) / 9;
					num5 -= num2;
				}
				if (MapTile.Distance(new Vector2(num3, num4), Map.EventTileList[i].Info.Pos) <= num5)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			num++;
		}
		_ = (int)((float)num5 * 0.55f);
		_ = 4;
		return new Vector2(num3, num4);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new BlockEvent();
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
