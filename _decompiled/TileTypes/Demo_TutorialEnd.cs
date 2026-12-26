using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Demo_TutorialEnd : TileType
{
	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Demo_TutorialEnd();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
