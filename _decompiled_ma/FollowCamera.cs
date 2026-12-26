using UnityEngine;

public class FollowCamera : MonoBehaviour
{
	[SerializeField]
	private Transform follow;

	[SerializeField]
	private bool lockPitch = true;

	private Vector3 velocity = Vector3.zero;

	private void Start()
	{
	}

	private void Update()
	{
		Vector3 vector = follow.position - base.transform.position;
		Vector3 target = follow.position - vector.normalized * 6f;
		Vector3 a = base.transform.position + base.transform.forward * 5f;
		Vector3 b = follow.position + follow.forward * 5f;
		if (lockPitch)
		{
			b.y = base.transform.position.y;
		}
		base.transform.LookAt(Vector3.Lerp(a, b, 0.1f * Time.deltaTime));
		base.transform.position = Vector3.SmoothDamp(base.transform.position, target, ref velocity, 1f);
	}
}
