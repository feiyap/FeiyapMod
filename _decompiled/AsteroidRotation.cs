using UnityEngine;

public class AsteroidRotation : MonoBehaviour
{
	public Vector3 Rot;

	private void Update()
	{
		base.transform.Rotate(Rot * Time.deltaTime);
	}
}
