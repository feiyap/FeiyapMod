using UnityEngine;

public class MouseOrbit : MonoBehaviour
{
	private Vector3 rot;

	private void Update()
	{
		rot += new Vector3(0f - Input.GetAxis("Mouse Y"), Input.GetAxis("Mouse X"), 0f);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.Euler(rot), Time.deltaTime * 5f);
	}
}
