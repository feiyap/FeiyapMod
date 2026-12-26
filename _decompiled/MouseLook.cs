using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MouseLook : MonoBehaviour
{
	public float speed = 1f;

	public float zoomSpeed = 1f;

	public bool invertY;

	private Camera cam;

	private Vector2 mouseStart;

	private Vector3 lookStart;

	private void Start()
	{
		cam = GetComponent<Camera>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			mouseStart = Input.mousePosition;
			lookStart = base.transform.rotation.eulerAngles;
		}
		if (Input.GetMouseButton(0))
		{
			base.transform.rotation = Quaternion.Euler((Input.mousePosition.y - mouseStart.y) * (float)((!invertY) ? 1 : (-1)) * speed * cam.fieldOfView + lookStart.x, (mouseStart.x - Input.mousePosition.x) * speed * cam.fieldOfView + lookStart.y, 0f);
		}
		if (Input.GetKey(KeyCode.W))
		{
			cam.fieldOfView *= 1f - zoomSpeed * Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.S))
		{
			cam.fieldOfView *= 1f + zoomSpeed * Time.deltaTime;
		}
	}
}
