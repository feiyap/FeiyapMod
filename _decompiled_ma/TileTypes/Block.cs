using UnityEngine;

namespace TileTypes;

[SerializeField]
public class Block : TileType
{
	public Block()
	{
		Wall = true;
		FogWall = true;
	}

	public override Color DebugColor()
	{
		return Color.gray;
	}

	public override Vector2 PosSet(HexMap Map)
	{
		int num = Random.Range(BorderSize - 1, Map.MapObject.GetLength(0) - (BorderSize - 1));
		int num2 = Random.Range(BorderSize - 1, Map.MapObject.GetLength(1) - (BorderSize - 1));
		return new Vector2(num, num2);
	}

	public override void Add(ref HexMap Map, Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Block();
	}
}
