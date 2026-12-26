using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Monster : TileType
{
	[XmlIgnore]
	public GDEEnemyQueueData Queue;

	[XmlIgnore]
	public List<List<Vector2>> PosLIstPass;

	[XmlIgnore]
	public bool Cursed;

	public Monster()
	{
		SpriteType = TILESPRITE.BATTLE;
		NeedSpace = 1;
	}

	public override Color DebugColor()
	{
		return Color.green;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num2 = 0;
		while (true)
		{
			AStar aStar = new AStar();
			int num3 = Random.Range(BorderSize, Map.MapObject.GetLength(0) - BorderSize);
			int num4 = Random.Range(BorderSize, Map.MapObject.GetLength(1) - BorderSize);
			if (!(Map.MapObject[num3, num4].Info.Type is Road) && !(Map.MapObject[num3, num4].Info.Type is DebugRoad))
			{
				continue;
			}
			bool flag = false;
			foreach (MapTile eventTile in Map.EventTileList)
			{
				if (!(eventTile.Info.Type is Monster) && !(eventTile.Info.Type is TeleportTile))
				{
					foreach (MapTile eventTile2 in Map.EventTileList)
					{
						if (eventTile2.Info.Type is Monster || eventTile2.Info.Type is TeleportTile)
						{
							continue;
						}
						aStar.SimpleStart(eventTile.Pos, eventTile2.Pos, Map.MapObject);
						if (aStar.NowNode != null)
						{
							if (num2 >= 400)
							{
								return Vector2.zero;
							}
							Map.MapObject[num3, num4].Info.Type.Wall = true;
							aStar.SimpleStart(eventTile.Pos, eventTile2.Pos, Map.MapObject);
							if (aStar.NowNode == null)
							{
								flag = true;
								break;
							}
							Map.MapObject[num3, num4].Info.Type.Wall = false;
							num2++;
						}
					}
				}
				Map.MapObject[num3, num4].Info.Type.Wall = false;
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			List<List<Vector2>> list = new List<List<Vector2>>();
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is Monster || Map.EventTileList[i].Info.Type is TeleportTile)
				{
					continue;
				}
				aStar.SimpleStart(Map.EventTileList[i].Pos, new Vector2(num3, num4), Map.MapObject);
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
					PosLIstPass = list;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			int num5 = 0;
			if (num >= 6)
			{
				num5 = num / 6;
			}
			bool flag4 = false;
			for (int m = 0; m < Map.EventTileList.Count; m++)
			{
				int num6 = 1 - num5;
				if (Map.EventTileList[m].Info.Type is Monster)
				{
					num6 = 1;
				}
				if (Map.EventTileList[m].Info.Type is Store || Map.EventTileList[m].Info.Type is ItemEvent || Map.EventTileList[m].Info.Type is BlockEvent)
				{
					num6 = 1 - num5;
				}
				if (Map.EventTileList[m].Info.Type is Boss)
				{
					num6 = 2;
				}
				if (Map.EventTileList[m].Info.Type is Start)
				{
					num6 = 3;
				}
				if (num6 <= 0)
				{
					num6 = 0;
				}
				if (MapTile.Distance(new Vector2(num3, num4), Map.EventTileList[m].Info.Pos) <= num6)
				{
					flag4 = true;
				}
			}
			if (!flag4)
			{
				return new Vector2(num3, num4);
			}
			num++;
			if (num >= 90)
			{
				break;
			}
		}
		Debug.Log("몬스터 배치 실패 (너무 좁음)");
		return Vector2.zero;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Monster();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
