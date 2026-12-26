using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Tutorial_Tent : TileType
{
	public Tutorial_Tent()
	{
		SpriteType = TILESPRITE.EVENT;
	}
}
