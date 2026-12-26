using System.Xml.Serialization;
using GameDataEditor;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class ItemEvent : TileType
{
	[XmlIgnore]
	public GDEFieldObjectData FieldData;

	[XmlIgnore]
	public bool ForceEnemy;

	[XmlIgnore]
	public bool ForceLock;

	[XmlIgnore]
	public GDEEnemyQueueData Queue;

	[XmlIgnore]
	public ItemBase EquipReward;

	public ItemEvent()
	{
		MonsterEvent = true;
		Wall = true;
		DontDelete = true;
		NeedSpace = 1;
		SpriteType = TILESPRITE.TREASURE;
	}

	public override Color DebugColor()
	{
		return Color.yellow;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num3;
		int num4;
		while (true)
		{
			int num2 = 0;
			if (num >= 50)
			{
				num2 = num / 50;
			}
			num3 = Random.Range(BorderSize + 1, Map.MapObject.GetLength(0) - (BorderSize + 1));
			num4 = Random.Range(7, Map.MapObject.GetLength(1) - 5);
			Vector2 start = new Vector2(num3, num4);
			bool flag = false;
			int num5 = 5;
			num5 -= num2;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is Start)
				{
					num5 = (Map.MapObject.GetLength(0) + Map.MapObject.GetLength(1)) / 5;
					num5 -= num2;
				}
				if (MapTile.Distance(start, Map.EventTileList[i].Info.Pos) <= num5)
				{
					flag = true;
				}
			}
			num5 -= num2;
			if (!flag)
			{
				break;
			}
			num++;
		}
		return new Vector2(num3, num4);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new ItemEvent();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override void EventWall(ref HexMap Map, Vector2 Pos)
	{
		foreach (Vector2 item in MapTile.MapRange(Pos, 1, Map.Size))
		{
			if (!(Map.MapObject[(int)item.x, (int)item.y].Info.Type is Border) && item == MapTile.Neighbor(Pos, Direction.North) && !Map.MapObject[(int)item.x, (int)item.y].Info.Type.DontDelete)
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
