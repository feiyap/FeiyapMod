using System.Collections.Generic;
using TileTypes;
using UnityEngine;

public class MapTile
{
	public HexMap MyMap;

	public GameObject TileObject;

	public TileInfo Info;

	public Collider2D PosEnter;

	public HexTile HexTileComponent;

	public GameObject MonsterEffect;

	public EventObject TileEventObject;

	public Data_MapTileData SaveMapTileData;

	public List<MapTile_Iso> MyTiles;

	public Vector2 Pos => Info.Pos;

	public Vector3 Cube => VecToCube(Pos);

	public MapTile NeighborTile(Direction direction)
	{
		Vector2 vector = Neighbor(Pos, direction);
		if (vector.x >= MyMap.Size.x || vector.x < 0f || vector.y >= MyMap.Size.y || vector.y < 0f)
		{
			return new MapTile();
		}
		if (MyMap.MapObject[(int)vector.x, (int)vector.y] != null)
		{
			return MyMap.MapObject[(int)vector.x, (int)vector.y];
		}
		return new MapTile();
	}

	public void SetIsoTile(IsoMap Map)
	{
		MyTiles = new List<MapTile_Iso>();
		Vector2 vector = IsoMap.HexToIsoPos(Pos);
		if (Pos.x % 2f == 0f)
		{
			for (int i = 2; i <= 4; i++)
			{
				IsoCheck(Map, (int)vector.x + i, (int)vector.y + 1);
			}
			for (int j = 0; j <= 6; j++)
			{
				IsoCheck(Map, (int)vector.x + j, (int)vector.y);
			}
			for (int k = 1; k <= 5; k++)
			{
				IsoCheck(Map, (int)vector.x + k, (int)vector.y - 1);
			}
			IsoCheck(Map, (int)vector.x + 3, (int)vector.y - 2);
		}
		else
		{
			for (int l = 2; l <= 4; l++)
			{
				IsoCheck(Map, (int)vector.x + l, (int)vector.y - 1);
			}
			for (int m = 0; m <= 6; m++)
			{
				IsoCheck(Map, (int)vector.x + m, (int)vector.y);
			}
			for (int n = 1; n <= 5; n++)
			{
				IsoCheck(Map, (int)vector.x + n, (int)vector.y + 1);
			}
			IsoCheck(Map, (int)vector.x + 3, (int)vector.y + 2);
		}
	}

	public void IsoCheck(IsoMap Map, int x, int y)
	{
		if (x >= 0 && !((float)x >= Map.Size.x) && y >= 0 && !((float)y >= Map.Size.y))
		{
			MyTiles.Add(Map.MapObject[x, y]);
		}
	}

	public int WallFinder(Vector2 Pos)
	{
		List<Vector2> list = MapRange(Pos, 1, MyMap.Size);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (MyMap.MapObject[(int)list[i].x, (int)list[i].y].Info.Type is Block || MyMap.MapObject[(int)list[i].x, (int)list[i].y].Info.Type is Border)
			{
				num++;
			}
		}
		return num;
	}

	public static Vector2 Neighbor(Vector2 Tile, Direction direction)
	{
		if (Tile.x % 2f == 1f)
		{
			switch (direction)
			{
			case Direction.North:
				Tile.y += 1f;
				break;
			case Direction.NorthEast:
				Tile.x += 1f;
				Tile.y += 1f;
				break;
			case Direction.NorthWest:
				Tile.x -= 1f;
				Tile.y += 1f;
				break;
			case Direction.South:
				Tile.y -= 1f;
				break;
			case Direction.SouthEast:
				Tile.x += 1f;
				break;
			case Direction.SouthWest:
				Tile.x -= 1f;
				break;
			}
		}
		else
		{
			switch (direction)
			{
			case Direction.North:
				Tile.y += 1f;
				break;
			case Direction.NorthEast:
				Tile.x += 1f;
				break;
			case Direction.NorthWest:
				Tile.x -= 1f;
				break;
			case Direction.South:
				Tile.y -= 1f;
				break;
			case Direction.SouthEast:
				Tile.x += 1f;
				Tile.y -= 1f;
				break;
			case Direction.SouthWest:
				Tile.x -= 1f;
				Tile.y -= 1f;
				break;
			}
		}
		return Tile;
	}

	public void Init(Vector2 Pos, HexMap Map)
	{
		MyMap = Map;
		Info = new TileInfo();
		Info.Pos = Pos;
	}

	public void Create(GameObject Ob, Transform Parent)
	{
		TileObject = Ob;
		Ob.transform.SetParent(Parent);
		HexTileComponent = Ob.GetComponent<HexTile>();
		HexTileComponent.Tile = this;
	}

	public static int Distance(Vector2 Start, Vector2 Dest)
	{
		Vector3 vector = VecToCube(Start);
		Vector3 vector2 = VecToCube(Dest);
		return (int)Mathf.Max(Mathf.Abs(vector.x - vector2.x), Mathf.Abs(vector.y - vector2.y), Mathf.Abs(vector.z - vector2.z));
	}

	public static Vector3 VecToCube(Vector2 vec)
	{
		Vector3 zero = Vector3.zero;
		zero.x = vec.x;
		zero.z = vec.y - (vec.x - (float)((int)vec.x & 1)) / 2f;
		zero.y = 0f - zero.x - zero.z;
		return zero;
	}

	public static Vector2 CubeToVec(Vector3 Cube)
	{
		return CubeToVec(Cube.x, Cube.y, Cube.z);
	}

	public static Vector2 CubeToVec(float x, float y, float z)
	{
		Vector2 zero = Vector2.zero;
		zero.x = x;
		zero.y = z + (x - (float)((int)x & 1)) / 2f;
		return zero;
	}

	public static List<Vector2> GetRange(Vector3 CenterCube, int range)
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = (int)CenterCube.x - range; i <= range + (int)CenterCube.x; i++)
		{
			for (int j = (int)CenterCube.y - range; j <= range + (int)CenterCube.y; j++)
			{
				for (int k = (int)CenterCube.z - range; k <= range + (int)CenterCube.z; k++)
				{
					if (i + j + k == 0)
					{
						list.Add(CubeToVec(i, j, k));
					}
				}
			}
		}
		return list;
	}

	public static List<Vector2> MapRange(Vector3 CenterCube, int range, Vector2 Size)
	{
		List<Vector2> range2 = GetRange(CenterCube, range);
		for (int i = 0; i < range2.Count; i++)
		{
			if (range2[i].x < 0f || range2[i].x >= Size.x || range2[i].y < 0f || range2[i].y >= Size.y)
			{
				range2.RemoveAt(i);
				i--;
			}
		}
		return range2;
	}

	public static List<Vector2> MapRange(Vector2 VectorPos, int range, Vector2 Size)
	{
		return MapRange(VecToCube(VectorPos), range, Size);
	}
}
