using TileTypes_Iso;
using UnityEngine;

public class IsoMap
{
	public MapTile_Iso[,] MapObject;

	public Vector2 Size => new Vector2(MapObject.GetLength(0), MapObject.GetLength(1));

	public Rect rect => new Rect(0f, 0f, MapObject[MapObject.GetLength(0) - 1, 0].TileObject.transform.position.x, MapObject[0, MapObject.GetLength(1) - 1].TileObject.transform.position.y);

	public void Set()
	{
		for (int i = 0; i < MapObject.GetLength(0); i++)
		{
			for (int j = 0; j < MapObject.GetLength(1); j++)
			{
				if (MapObject[i, j].Info.Type.Wall)
				{
					MapObject[i, j].TileObject.GetComponent<Collider2D>().isTrigger = false;
				}
			}
		}
	}

	public static IsoMap HexToIso(HexMap HexMapData)
	{
		IsoMap Map = new IsoMap();
		int num = (int)(HexMapData.Size.x * 5f);
		int num2 = (int)HexMapData.Size.y * 3;
		Map.MapObject = new MapTile_Iso[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Map.MapObject[i, j] = new MapTile_Iso();
				Map.MapObject[i, j].Init(new Vector2(i, j), Map);
			}
		}
		for (int k = 0; (float)k < HexMapData.Size.x; k++)
		{
			for (int l = 0; (float)l < HexMapData.Size.y; l++)
			{
				HexMapData.MapObject[k, l].SetIsoTile(Map);
				Vector2 vector = HexToIsoPos(new Vector2(k, l));
				if (HexMapData.MapObject[k, l].Info.Type.Wall)
				{
					for (int m = 0; m < HexMapData.MapObject[k, l].MyTiles.Count; m++)
					{
						InputType(ref Map, (int)HexMapData.MapObject[k, l].MyTiles[m].Pos.x, (int)HexMapData.MapObject[k, l].MyTiles[m].Pos.y, new Block());
					}
					if (k % 2 == 0)
					{
						if ((float)(l + 1) < HexMapData.Size.y && HexMapData.MapObject[k, l + 1].Info.Type.Wall)
						{
							InputType(ref Map, (int)vector.x + 1, (int)vector.y + 1, new Block());
							InputType(ref Map, (int)vector.x + 5, (int)vector.y + 1, new Block());
						}
					}
					else if ((float)(l + 1) < HexMapData.Size.y && HexMapData.MapObject[k, l + 1].Info.Type.Wall)
					{
						InputType(ref Map, (int)vector.x + 1, (int)vector.y + 2, new Block());
						InputType(ref Map, (int)vector.x + 5, (int)vector.y + 2, new Block());
					}
				}
				for (int n = 0; n < HexMapData.MapObject[k, l].MyTiles.Count; n++)
				{
					HexMapData.MapObject[k, l].MyTiles[n].MainHexTile = HexMapData.MapObject[k, l];
				}
			}
		}
		return Map;
	}

	public static Vector2 HexToIsoPos(Vector2 Pos)
	{
		Vector2 result = new Vector2(Pos.x * 5f, Pos.y * 3f);
		if (Pos.x % 2f == 1f)
		{
			result.y += 1f;
		}
		return result;
	}

	public MapTile_Iso HexPosToIso(Vector2 Pos)
	{
		Vector2 vector = HexToIsoPos(Pos);
		return MapObject[(int)vector.x, (int)vector.y];
	}

	public static void InputType(ref IsoMap Map, int x, int y, TileType_Iso Type)
	{
		if (x >= 0 && !((float)x >= Map.Size.x) && y >= 0 && !((float)y >= Map.Size.y) && Map.MapObject[x, y] != null)
		{
			Map.MapObject[x, y].Info.Type = Type;
		}
	}

	public static void InputType(ref IsoMap Map, Vector2 vector, TileType_Iso Type)
	{
		InputType(ref Map, (int)vector.x, (int)vector.y, Type);
	}
}
