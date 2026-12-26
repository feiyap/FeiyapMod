using UnityEngine;

public class FogEffect : MonoBehaviour
{
	private Animation ani;

	private void OnBecameInvisible()
	{
		ani.enabled = false;
	}

	private void OnBecameVisible()
	{
		ani.enabled = true;
	}
}
