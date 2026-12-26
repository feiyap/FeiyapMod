using UnityEngine;

public class ShooterController : MonoBehaviour
{
	public GameObject projectile;

	public float rotationSpeed = 15f;

	private Vector3 mouseWorldPosition;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Object.Instantiate(projectile, base.gameObject.transform.position, base.gameObject.transform.rotation);
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			mouseWorldPosition = hitInfo.point;
		}
		Quaternion b = Quaternion.LookRotation(mouseWorldPosition - base.transform.position);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, rotationSpeed * Time.deltaTime);
	}
}
