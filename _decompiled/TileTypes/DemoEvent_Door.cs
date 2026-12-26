using UnityEngine;

namespace TileTypes;

[SerializeField]
public class DemoEvent_Door : TileType
{
	public DemoEvent_Door()
	{
		SpriteType = TILESPRITE.START;
	}
}
