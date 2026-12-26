using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Objective : TileType
{
	public override Color DebugColor()
	{
		return Color.yellow;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = 0;
		int num2 = 0;
		int num3;
		int num4;
		while (true)
		{
			if (num >= 20)
			{
				num2 = num / 20;
			}
			num3 = Random.Range(BorderSize, Map.MapObject.GetLength(0) - BorderSize);
			num4 = Random.Range(BorderSize, Map.MapObject.GetLength(1) - BorderSize);
			bool flag = false;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				int num5 = 3;
				if (Map.EventTileList[i].Info.Type is Objective || Map.EventTileList[i].Info.Type is Start)
				{
					num5 = (Map.MapObject.GetLength(0) + Map.MapObject.GetLength(1)) / 5;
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
		return new Vector2(num3, num4);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Objective();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
