using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Start : TileType
{
	public Start()
	{
		SpriteType = TILESPRITE.START;
	}

	public override Color DebugColor()
	{
		return Color.blue;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = Random.Range(BorderSize, 5);
		int num2 = Random.Range(BorderSize, (int)Map.Size.y - BorderSize - 2);
		return new Vector2(num, num2);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		foreach (Vector2 item in MapTile.MapRange(Pos, 1, Map.Size))
		{
			if (Map.MapObject[(int)item.x, (int)item.y].Info.Type is Block)
			{
				Map.MapObject[(int)item.x, (int)item.y].Info.Type = new DebugRoad();
			}
		}
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Start();
		Map.EventTileList.Add(Map.MapObject[(int)Pos.x, (int)Pos.y]);
	}
}
