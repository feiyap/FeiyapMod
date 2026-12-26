using UnityEngine;
using UnityEngine.EventSystems;

public class MassiveCloudsCameraPad : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public Transform target;

	[Range(0.01f, 1f)]
	public float sensitivity = 1f;

	private float pitch = -16f;

	private float yaw = 90f;

	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	public void Start()
	{
		target.rotation = Quaternion.Euler(pitch, yaw, 0f);
	}

	public void OnDrag(PointerEventData eventData)
	{
		Vector2 delta = eventData.delta;
		pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -85f, 85f);
		yaw = Mathf.Repeat(yaw + delta.x * sensitivity, 360f);
		target.rotation = Quaternion.Euler(pitch, yaw, 0f);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}
}
