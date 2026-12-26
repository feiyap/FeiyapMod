using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
	public float Speed = 4f;

	public Vector3 RotateAbout = Vector3.up;

	private void Update()
	{
		base.transform.Rotate(RotateAbout.normalized, Speed * Time.deltaTime);
	}
}
