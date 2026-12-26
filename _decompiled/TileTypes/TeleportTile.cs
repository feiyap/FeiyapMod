using System.Collections.Generic;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class TeleportTile : TileType
{
	public TeleportTile()
	{
		SpriteType = TILESPRITE.TELEPORT;
		DontDelete = true;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num2;
		int num3;
		int num4;
		while (true)
		{
			num2 = Random.Range(BorderSize, Map.MapObject.GetLength(0) - BorderSize);
			num3 = Random.Range(BorderSize, Map.MapObject.GetLength(1) - BorderSize);
			bool flag = false;
			if (!(Map.MapObject[num2, num3].Info.Type is Road) && !(Map.MapObject[num2, num3].Info.Type is DebugRoad))
			{
				continue;
			}
			num4 = 0;
			List<List<Vector2>> list = new List<List<Vector2>>();
			AStar aStar = new AStar();
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is Monster || Map.EventTileList[i].Info.Type is TeleportTile)
				{
					continue;
				}
				aStar.SimpleStart(Map.EventTileList[i].Pos, new Vector2(num2, num3), Map.MapObject);
				if (aStar.NowNode == null)
				{
					continue;
				}
				list.Add(new List<Vector2>());
				Node node = aStar.NowNode;
				while (true)
				{
					list[list.Count - 1].Add(node.Pos);
					if (node.Parent == null)
					{
						break;
					}
					node = node.Parent;
				}
			}
			bool flag2 = false;
			for (int j = 1; j < list.Count; j++)
			{
				bool flag3 = false;
				for (int k = 1; k < list[0].Count; k++)
				{
					for (int l = 1; l < list[j].Count; l++)
					{
						if (list[0][k] == list[j][l])
						{
							flag3 = true;
						}
					}
				}
				if (!flag3)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			for (int m = 0; m < Map.EventTileList.Count; m++)
			{
				if (Map.EventTileList[m].Info.Type is TeleportTile)
				{
					num4 = 6;
				}
				if (Map.EventTileList[m].Info.Type is Start)
				{
					num4 = 1;
				}
				if (MapTile.Distance(new Vector2(num2, num3), Map.EventTileList[m].Info.Pos) <= num4)
				{
					flag = true;
				}
				num4 = 0;
			}
			if (!flag)
			{
				break;
			}
			num++;
		}
		int num5 = (int)((float)num4 * 0.55f);
		if (num5 >= 4)
		{
			num5 = 4;
		}
		return TileType.PosFinder(Map, new Vector2(num2, num3), num5);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new TeleportTile();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
