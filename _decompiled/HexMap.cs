using System.Collections.Generic;
using GameDataEditor;
using TileTypes;
using UnityEngine;

public class HexMap
{
	public Camp MainCamp;

	public MapTile[,] MapObject;

	public List<MapTile> EventTileList = new List<MapTile>();

	public GDEStageData StageData;

	public bool DoorOpen;

	public Vector2 EncounterSize;

	public Vector2 Size => new Vector2(MapObject.GetLength(0), MapObject.GetLength(1));

	public MapTile StartTile
	{
		get
		{
			for (int i = 0; i < EventTileList.Count; i++)
			{
				if (EventTileList[i].Info.Type is Start || EventTileList[i].Info.Type is DemoEvent_Start)
				{
					return EventTileList[i];
				}
			}
			return null;
		}
	}

	public int PathDistance(Vector2 Start, Vector2 Dest)
	{
		AStar aStar = new AStar();
		aStar.SimpleStart(Start, Dest, MapObject);
		if (aStar.NowNode == null)
		{
			return -1;
		}
		return aStar.NowNode.Count();
	}

	public void Set()
	{
		for (int i = 0; i < MapObject.GetLength(0); i++)
		{
			for (int j = 0; j < MapObject.GetLength(1); j++)
			{
				MapObject[i, j].HexTileComponent.Init();
			}
		}
	}

	public void DebugSet()
	{
		for (int i = 0; i < MapObject.GetLength(0); i++)
		{
			for (int j = 0; j < MapObject.GetLength(1); j++)
			{
				MapObject[i, j].HexTileComponent.GetComponent<SpriteRenderer>().color = MapObject[i, j].Info.Type.DebugColor();
				MapObject[i, j].TileObject.transform.Find("DebugText").gameObject.SetActive(value: true);
				MapObject[i, j].TileObject.transform.Find("DebugText").GetComponent<TextMesh>().text = i + "," + j;
			}
		}
	}

	public static Vector2 IsoToHexPos(Vector2 Pos)
	{
		Vector2 result = new Vector2(Pos.x / 4f, Pos.y / 2f);
		if (Pos.x % 2f == 1f)
		{
			result.y -= 1f;
		}
		result.x -= 2f;
		return result;
	}

	public MapTile IsoPosToHex(Vector2 Pos)
	{
		Vector2 vector = IsoToHexPos(Pos);
		return MapObject[(int)vector.x, (int)vector.y];
	}
}
