using UnityEngine;

public class FadeScript : MonoBehaviour
{
	public bool Fade;

	public float Alpha;

	public float FadeFrame;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (Fade)
		{
			Alpha += 1f / FadeFrame;
			if (Alpha >= 1f)
			{
				Alpha = 1f;
			}
		}
		else
		{
			Alpha -= 1f / FadeFrame;
			if (Alpha <= 0f)
			{
				Alpha = 0f;
			}
		}
	}
}
