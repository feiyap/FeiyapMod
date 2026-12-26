using UnityEngine;

public class CameraFind : MonoBehaviour
{
	private void Start()
	{
		GetComponent<Canvas>().worldCamera = Camera.main;
	}

	private void Update()
	{
	}
}
