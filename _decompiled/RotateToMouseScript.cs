using System.Collections;
using UnityEngine;

public class RotateToMouseScript : MonoBehaviour
{
	public float maximumLenght;

	private bool use2D;

	private Ray rayMouse;

	private Vector3 pos;

	private Vector3 direction;

	private Quaternion rotation;

	private Camera cam;

	private WaitForSeconds updateTime = new WaitForSeconds(0.01f);

	public void StartUpdateRay()
	{
		StartCoroutine(UpdateRay());
	}

	private IEnumerator UpdateRay()
	{
		if (cam != null)
		{
			if (use2D)
			{
				Vector2 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition) - base.transform.position;
				float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
				if (num > 180f)
				{
					num -= 360f;
				}
				rotation.eulerAngles = new Vector3(0f - num, 90f, 0f);
				base.transform.rotation = rotation;
			}
			else
			{
				Vector3 mousePosition = Input.mousePosition;
				rayMouse = cam.ScreenPointToRay(mousePosition);
				if (Physics.Raycast(rayMouse.origin, rayMouse.direction, out var hitInfo, maximumLenght))
				{
					RotateToMouse(base.gameObject, hitInfo.point);
				}
				else
				{
					Vector3 point = rayMouse.GetPoint(maximumLenght);
					RotateToMouse(base.gameObject, point);
				}
			}
			yield return updateTime;
			StartCoroutine(UpdateRay());
		}
		else
		{
			Debug.Log("Camera not set");
		}
	}

	private void RotateToMouse(GameObject obj, Vector3 destination)
	{
		direction = destination - obj.transform.position;
		rotation = Quaternion.LookRotation(direction);
		obj.transform.localRotation = Quaternion.Lerp(obj.transform.rotation, rotation, 1f);
	}

	public void Set2D(bool state)
	{
		use2D = state;
	}

	public void SetCamera(Camera camera)
	{
		cam = camera;
	}

	public Vector3 GetDirection()
	{
		return direction;
	}

	public Quaternion GetRotation()
	{
		return rotation;
	}
}
