using UnityEngine;

public class SimpleCameraRotator : MonoBehaviour
{
	public float rotationSpeed = -15f;

	private void Update()
	{
		base.gameObject.transform.Rotate(0f, Time.deltaTime * rotationSpeed, 0f);
	}
}
