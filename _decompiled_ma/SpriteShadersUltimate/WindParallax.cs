using UnityEngine;

namespace SpriteShadersUltimate;

public class WindParallax : MonoBehaviour
{
	private float originalXPosition;

	private void Awake()
	{
		originalXPosition = base.transform.position.x;
	}

	private void Start()
	{
		GetComponent<Renderer>().material.SetFloat("_WindXPosition", originalXPosition);
	}
}
