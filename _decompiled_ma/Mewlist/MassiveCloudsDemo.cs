using UnityEngine;

namespace Mewlist;

public class MassiveCloudsDemo : MonoBehaviour
{
	[SerializeField]
	private Transform TargetCamera;

	[SerializeField]
	private float a;

	[SerializeField]
	private float b;

	[SerializeField]
	private float c;

	[SerializeField]
	private float Ground = 51f;

	[SerializeField]
	private float range = 100f;

	[SerializeField]
	private float velocity = 1f;

	[SerializeField]
	private float height = 100f;

	private Vector3 Lissajous(float t)
	{
		return new Vector3(range * Mathf.Cos(a * t), Ground + height * (1f + Mathf.Sin(c * t + 0.1f)) * 0.5f, range * Mathf.Sin(b * t));
	}

	private void Update()
	{
		float time = Time.time;
		TargetCamera.transform.position = Lissajous(time * velocity);
		Vector3 vector = Lissajous(time * velocity - 0.2f);
		Vector3 vector2 = TargetCamera.transform.position - vector;
		TargetCamera.transform.LookAt(TargetCamera.transform.position + vector2.normalized);
	}
}
