using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Store : ItemEvent
{
	public Store()
	{
		MonsterEvent = true;
		SpriteType = TILESPRITE.STORE;
	}

	public override Color DebugColor()
	{
		return Color.red;
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Store();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
