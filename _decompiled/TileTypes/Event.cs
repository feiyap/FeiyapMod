using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;
using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Event : TileType
{
	[XmlIgnore]
	public GDEFieldObjectData EventObject;

	[XmlIgnore]
	public List<ItemBase> PlusReward = new List<ItemBase>();

	public Event()
	{
		SpriteType = TILESPRITE.EVENT;
	}

	public override Color DebugColor()
	{
		return Color.red;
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
			if (num5 <= 1)
			{
				num5 = 2;
			}
			num5 -= num2;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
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
		int num6 = (int)((float)num5 * 0.55f);
		if (num6 >= 4)
		{
			num6 = 4;
		}
		return TileType.PosFinder(Map, new Vector2(num3, num4), num6);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Event();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
