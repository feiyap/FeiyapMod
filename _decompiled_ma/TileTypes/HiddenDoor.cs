using System.Collections.Generic;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class HiddenDoor : TileType
{
	public HiddenDoor()
	{
		Wall = false;
		DontDelete = true;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new HiddenDoor();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override Vector2 PosSet(HexMap Map)
	{
		MapTile mapTile = null;
		MapTile mapTile2 = null;
		foreach (MapTile eventTile in Map.EventTileList)
		{
			if (eventTile.Info.Type is Start)
			{
				mapTile = eventTile;
			}
			if (eventTile.Info.Type is MiniBoss)
			{
				mapTile2 = eventTile;
			}
		}
		AStar aStar = new AStar();
		aStar.Start(mapTile.Pos, mapTile2.Pos, Map.MapObject);
		List<Vector2> list = new List<Vector2>();
		while (!aStar.Finded)
		{
			aStar.Update(Map.MapObject);
		}
		Node node = aStar.NowNode;
		while (node.Parent != null)
		{
			list.Add(node.Pos);
			node = node.Parent;
		}
		List<Vector2> list2 = new List<Vector2>();
		foreach (Vector2 item in list)
		{
			if ((Map.MapObject[(int)item.x, (int)item.y].Info.Type is Road || Map.MapObject[(int)item.x, (int)item.y].Info.Type is DebugRoad) && !Map.MapObject[(int)item.x, (int)item.y].NeighborTile(Direction.South).Info.Type.Wall)
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			foreach (Vector2 item2 in list)
			{
				if ((Map.MapObject[(int)item2.x, (int)item2.y].Info.Type is Road || Map.MapObject[(int)item2.x, (int)item2.y].Info.Type is DebugRoad) && Map.MapObject[(int)item2.x, (int)item2.y].NeighborTile(Direction.South).Info.Type is Block)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count == 0)
			{
				return new Vector2(mapTile.Pos.x + 1f, mapTile.Pos.y);
			}
			Vector2 result = list2.Random(RandomClassKey.Map);
			Map.MapObject[(int)result.x, (int)result.y].NeighborTile(Direction.South).Info.Type = new Road();
			return result;
		}
		return list2.Random(RandomClassKey.Map);
	}
}
