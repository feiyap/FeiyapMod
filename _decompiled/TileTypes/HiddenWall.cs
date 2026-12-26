using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class HiddenWall : TileType
{
	public bool IsUnlocked;

	public bool IsView;

	public bool Used;

	public HiddenWall()
	{
		Wall = true;
		DontDelete = true;
		SpriteType = TILESPRITE.LIGHT;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new HiddenWall();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}

	public override Vector2 PosSet(HexMap Map)
	{
		List<MapTile> list = new List<MapTile>();
		List<MapTile> list2 = new List<MapTile>();
		foreach (MapTile eventTile in Map.EventTileList)
		{
			list2.InsertRandom(RandomClassKey.Map, eventTile);
		}
		foreach (MapTile item in list2)
		{
			foreach (Vector2 item2 in MapTile.MapRange(item.Cube, 1, Map.Size))
			{
				if (Map.MapObject[(int)item2.x, (int)item2.y].Info.Type is Block && !Map.MapObject[(int)item2.x, (int)item2.y].Info.Type.DontDelete)
				{
					list.Add(Map.MapObject[(int)item2.x, (int)item2.y]);
				}
			}
		}
		if (list.Count == 0)
		{
			Debug.Log("비밀벽못만듬");
			return Vector2.zero;
		}
		try
		{
			list.Sort(delegate(MapTile A, MapTile B)
			{
				int num = 0;
				int num2 = 0;
				foreach (Vector2 item3 in MapTile.MapRange(A.Cube, 1, Map.Size))
				{
					if (Map.MapObject[(int)item3.x, (int)item3.y] != null && !Map.MapObject[(int)item3.x, (int)item3.y].Info.Type.Wall)
					{
						num++;
					}
				}
				foreach (Vector2 item4 in MapTile.MapRange(B.Cube, 1, Map.Size))
				{
					if (Map.MapObject[(int)item4.x, (int)item4.y] != null && !Map.MapObject[(int)item4.x, (int)item4.y].Info.Type.Wall)
					{
						num2++;
					}
				}
				if (num > num2)
				{
					return 1;
				}
				return (num < num2) ? (-1) : 0;
			});
			return list.Last().Pos;
		}
		catch
		{
			Debug.Log("error 비밀벽못만듬");
			return Vector2.zero;
		}
	}
}
