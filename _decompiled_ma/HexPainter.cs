using UnityEngine;

public class HexPainter : MonoBehaviour
{
	public SpritePainter Painter;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Paint()
	{
		for (int i = 0; i < 30; i++)
		{
			Object.Instantiate((GameObject)Resources.Load("Prefebs/DefultObject"), Random.insideUnitCircle * 1.3f, Quaternion.identity).GetComponent<SpriteRenderer>().sprite = Painter.Sprites[Random.Range(0, Painter.Sprites.Length)];
		}
	}
}
