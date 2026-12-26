using UnityEngine;

public class PlayerAniMove : MonoBehaviour
{
	public bool Up;

	private Vector2 Movevec = Vector2.zero;

	public int Speed = 100;

	public GameObject Sprite;

	private void Start()
	{
	}

	private void Update()
	{
		Movevec = Vector2.zero;
		if (Up)
		{
			Movevec += Vector2.up * Speed;
		}
		if (!GetComponent<PlayerController>().enabled)
		{
			if (Movevec.x != 0f || Movevec.y != 0f)
			{
				Sprite.GetComponent<Animator>().Play("P_Walk");
			}
			else
			{
				Sprite.GetComponent<Animator>().Play("P_Idle");
			}
		}
	}

	private void FixedUpdate()
	{
	}
}
