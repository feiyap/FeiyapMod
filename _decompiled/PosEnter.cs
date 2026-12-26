using UnityEngine;

public class PosEnter : MonoBehaviour
{
	public HexTile Hex;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag == "PlayerC" && !Hex.Tile.Info.Type.FogWall)
		{
			StageSystem.instance.PlayerPos = Hex.Tile.Pos;
			StageSystem.instance.UpdateMove();
		}
	}
}
