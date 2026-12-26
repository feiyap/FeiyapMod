using UnityEngine;

namespace TileTypes;

[SerializeField]
public class LightTile : TileType
{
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
			num4 = 0;
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is LightTile)
				{
					num4 = 6;
				}
				if (Map.EventTileList[i].Info.Type is Start)
				{
					num4 = 1;
				}
				if (MapTile.Distance(new Vector2(num2, num3), Map.EventTileList[i].Info.Pos) <= num4)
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

	public LightTile()
	{
		SpriteType = TILESPRITE.LIGHT;
		DontDelete = true;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new LightTile();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
