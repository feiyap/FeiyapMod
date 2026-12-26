using UnityEngine;

public class HS_CameraController : MonoBehaviour
{
	public Transform Holder;

	public Vector3 cameraPos = new Vector3(0f, 0f, 0f);

	public float currDistance = 5f;

	public float xRotate = 250f;

	public float yRotate = 120f;

	public float yMinLimit = -20f;

	public float yMaxLimit = 80f;

	public float prevDistance;

	private float x;

	private float y;

	private RaycastHit hit;

	public LayerMask collidingLayers = -1;

	private float distanceHit;

	private void Start()
	{
		Vector3 eulerAngles = base.transform.eulerAngles;
		x = eulerAngles.y;
		y = eulerAngles.x;
	}

	private void LateUpdate()
	{
		if (currDistance < 2f)
		{
			currDistance = 2f;
		}
		Vector3 vector = Holder.position + new Vector3(0f, (distanceHit - 2f) / 3f + cameraPos[1], 0f);
		currDistance -= Input.GetAxis("Mouse ScrollWheel") * 2f;
		if ((bool)Holder)
		{
			Vector3 mousePosition = Input.mousePosition;
			float num = 1f;
			if (Screen.dpi < 1f)
			{
				num = 1f;
			}
			num = ((!(Screen.dpi < 200f)) ? (Screen.dpi / 200f) : 1f);
			if (mousePosition.x < 380f * num && (float)Screen.height - mousePosition.y < 250f * num)
			{
				return;
			}
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
			x += (float)((double)(Input.GetAxis("Mouse X") * xRotate) * 0.02);
			y -= (float)((double)(Input.GetAxis("Mouse Y") * yRotate) * 0.02);
			y = ClampAngle(y, yMinLimit, yMaxLimit);
			Quaternion quaternion = Quaternion.Euler(y, x, 0f);
			Vector3 vector2 = quaternion * new Vector3(0f, 0f, 0f - currDistance) + vector;
			if (Physics.Raycast(vector, vector2 - vector, out hit, (vector2 - vector).magnitude, collidingLayers))
			{
				base.transform.position = hit.point;
				distanceHit = Mathf.Clamp(Vector3.Distance(vector, hit.point), 4f, 600f);
			}
			else
			{
				base.transform.position = vector2;
				distanceHit = currDistance;
			}
			base.transform.rotation = quaternion;
		}
		else
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		if (prevDistance != currDistance)
		{
			prevDistance = currDistance;
			Quaternion quaternion2 = Quaternion.Euler(y, x, 0f);
			Vector3 position = quaternion2 * new Vector3(0f, 0f, 0f - currDistance) + vector;
			base.transform.rotation = quaternion2;
			base.transform.position = position;
		}
	}

	private static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
