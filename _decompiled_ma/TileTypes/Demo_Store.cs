using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Demo_Store : ItemEvent
{
	public Demo_Store()
	{
		SpriteType = TILESPRITE.EVENT;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Demo_Store();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
