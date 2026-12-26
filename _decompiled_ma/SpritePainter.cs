using UnityEngine;

public class SpritePainter : MonoBehaviour
{
	public Sprite[] Sprites;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.J))
		{
			for (int i = 0; i < 30; i++)
			{
				Object.Instantiate((GameObject)Resources.Load("Prefebs/DefultObject"), FieldSystem.instance.Player.transform.position + (Vector3)(Random.insideUnitCircle * 1.3f), Quaternion.identity).GetComponent<SpriteRenderer>().sprite = Sprites[Random.Range(0, Sprites.Length)];
			}
		}
	}
}
