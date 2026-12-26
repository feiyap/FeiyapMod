using GameDataEditor;
using TileTypes_Iso;
using UnityEngine;

public class MapTile_Iso
{
	public IsoMap MyMap;

	public GameObject TileObject;

	public TileInfo_Iso Info;

	public IsoTile TileComponent;

	public MapTile MainHexTile;

	public GameObject DecoObject;

	public bool Edge;

	public bool SuperBlock;

	public bool BlockOptionflag;

	public bool flipflag;

	public bool NoDeco;

	public bool Fakewall;

	public Direction BlockDirection = Direction.East;

	public Vector2 Pos
	{
		get
		{
			if (Info == null)
			{
				return Vector2.zero;
			}
			return Info.Pos;
		}
	}

	public void Init(Vector2 Pos, IsoMap Map)
	{
		Info = new TileInfo_Iso();
		Info.Pos = Pos;
		Info.Type = new Road();
		MyMap = Map;
	}

	public void Create(GameObject Ob)
	{
		TileObject = Ob;
		Ob.transform.SetParent(StageSystem.instance.StageMapObject.transform);
		TileComponent = Ob.GetComponent<IsoTile>();
		TileComponent.Tile = this;
	}

	public void SpriteSet(StageIsoTile Tiles)
	{
		TileComponent.Wall = Info.Type.Wall;
		if (Pos.x >= MyMap.Size.x - 2f || Pos.x <= 1f || Pos.y >= MyMap.Size.y - 1f || Pos.y <= 0f)
		{
			return;
		}
		if (Info.Type.Wall)
		{
			int num = 0;
			if (NeighborTile(Direction.NorthWest).Info.Type.Wall)
			{
				num += 2;
			}
			if (NeighborTile(Direction.NorthEast).Info.Type.Wall)
			{
				num += 16;
			}
			if (NeighborTile(Direction.SouthEast).Info.Type.Wall)
			{
				num += 64;
			}
			if (NeighborTile(Direction.SouthWest).Info.Type.Wall)
			{
				num += 8;
			}
			if (num == 90)
			{
				if (NeighborTile(Direction.West).Info.Type.Wall)
				{
					num++;
				}
				if (NeighborTile(Direction.North).Info.Type.Wall)
				{
					num += 4;
				}
				if (NeighborTile(Direction.East).Info.Type.Wall)
				{
					num += 128;
				}
				if (NeighborTile(Direction.South).Info.Type.Wall)
				{
					num += 32;
				}
			}
			TileObject.GetComponent<SpriteRenderer>().sprite = Tiles.ReturnSprite(num, this);
		}
		else
		{
			TileObject.GetComponent<SpriteRenderer>().sprite = Tiles.Base.Random();
		}
	}

	public MapTile_Iso NeighborTile(Direction direction)
	{
		Vector2 vector = Neighbor(Pos, direction);
		if (vector.x >= MyMap.Size.x || vector.x < 0f || vector.y >= MyMap.Size.y || vector.y < 0f)
		{
			return new MapTile_Iso();
		}
		if (MyMap.MapObject[(int)vector.x, (int)vector.y] != null)
		{
			return MyMap.MapObject[(int)vector.x, (int)vector.y];
		}
		return new MapTile_Iso();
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
			case Direction.East:
				Tile.x += 2f;
				break;
			case Direction.West:
				Tile.x -= 2f;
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
			case Direction.East:
				Tile.x += 2f;
				break;
			case Direction.West:
				Tile.x -= 2f;
				break;
			}
		}
		return Tile;
	}
}
