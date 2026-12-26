using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class StageIsoTile : MonoBehaviour
{
	public List<Sprite> Base = new List<Sprite>();

	public List<Sprite> BaseToBlock = new List<Sprite>();

	public List<Sprite> Block = new List<Sprite>();

	public List<Sprite> TileDeco = new List<Sprite>();

	public List<Sprite> BlockObject = new List<Sprite>();

	public List<Sprite> BlockObject_Low = new List<Sprite>();

	public List<Sprite> PassObject = new List<Sprite>();

	public List<Sprite> TopBlock = new List<Sprite>();

	public List<Sprite> TileOption = new List<Sprite>();

	public List<Sprite> BlockOption = new List<Sprite>();

	public List<Sprite> BlockNonRand = new List<Sprite>();

	public List<Sprite> WeekSkew = new List<Sprite>();

	public List<Sprite> StrongSkew = new List<Sprite>();

	public List<Sprite> GhostDeco = new List<Sprite>();

	public Sprite Flower;

	public GameObject GhostParticle;

	public GameObject BossParticle;

	public Sprite ScrollFront;

	public Sprite ReturnSprite(int Bit, MapTile_Iso Tile)
	{
		switch (Bit)
		{
		case 26:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.SouthEast;
			return BaseToBlock[0];
		case 88:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.NorthWest;
			return BaseToBlock[1];
		case 74:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.NorthEast;
			return BaseToBlock[2];
		case 82:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.SouthWest;
			return BaseToBlock[3];
		case 223:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.South;
			return BaseToBlock[4];
		case 251:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.North;
			return BaseToBlock[5];
		case 254:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.West;
			return BaseToBlock[6];
		case 127:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.East;
			return BaseToBlock[7];
		case 72:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.North;
			return BaseToBlock[8];
		case 18:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.South;
			return BaseToBlock[9];
		case 10:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.East;
			return BaseToBlock[10];
		case 80:
			Tile.Edge = true;
			Tile.BlockDirection = Direction.West;
			return BaseToBlock[11];
		default:
			Tile.SuperBlock = true;
			return Block.Random();
		}
	}
}
