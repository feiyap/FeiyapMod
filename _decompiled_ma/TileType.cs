using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

[SerializeField]
public class TileType
{
	public bool Wall;

	public bool FakeWall;

	public bool DontDelete;

	public bool FogWall;

	public bool MonsterEvent;

	[XmlIgnore]
	public TILESPRITE SpriteType;

	public int BorderSize = 3;

	public bool Eventend;

	public int NeedSpace;

	public virtual Color DebugColor()
	{
		return Color.black;
	}

	public virtual Vector2 PosSet(HexMap Map)
	{
		return Vector2.zero;
	}

	public virtual void Add(ref HexMap Map, Vector2 Pos)
	{
	}

	public virtual void EventWall(ref HexMap Map, Vector2 Pos)
	{
	}

	public static Vector2 PosFinder(HexMap Map, Vector2 MyPos, int Range)
	{
		List<Vector2> list = MapTile.MapRange(MyPos, Range, Map.Size);
		int num = 0;
		Vector2 result = MyPos;
		for (int i = 0; i < list.Count; i++)
		{
			int num2 = Map.MapObject[(int)MyPos.x, (int)MyPos.y].WallFinder(list[i]);
			if (!Map.MapObject[(int)list[i].x, (int)list[i].y].Info.Type.DontDelete && num <= num2)
			{
				num = num2;
				result = list[i];
			}
		}
		return result;
	}
}
