using UnityEngine;

public class AutoPilot : MonoBehaviour
{
	private class Chaos
	{
		private float t;

		public float Next
		{
			get
			{
				if (Mathf.Abs(t - 0.5f) < Mathf.Epsilon)
				{
					t = Random.Range(0f, 1f);
				}
				return t = (((double)t < 0.5) ? (t + 2f * t * t) : (t - 2f * (1f - t) * (1f - t)));
			}
		}

		public Chaos()
		{
			t = Random.Range(0f, 1f);
		}
	}

	[SerializeField]
	private float velocity;

	[SerializeField]
	private float height;

	private float t;

	private Vector3 target;

	private float targetVelocity;

	private Chaos velocityChaos;

	private Chaos pitchChaos;

	private Chaos VelocityChaos => velocityChaos ?? (velocityChaos = new Chaos());

	private Chaos PitchChaos => pitchChaos ?? (pitchChaos = new Chaos());

	private float Pitch
	{
		get
		{
			Vector3 forward = base.transform.forward;
			float num = Vector3.Angle(new Vector3(forward.x, 0f, forward.z), forward);
			if (forward.y > 0f)
			{
				num = 0f - num;
			}
			return num;
		}
	}

	private void Start()
	{
		targetVelocity = velocity;
	}

	private void Update()
	{
		t += Time.deltaTime;
		if (t >= 1f)
		{
			t -= 1f;
			OnStep();
		}
	}

	private void FixedUpdate()
	{
		Ray ray = new Ray(base.transform.position, Vector3.down);
		float pitch = Pitch;
		Vector2 vector = new Vector2(Mathf.Min(0f, -45f - pitch), Mathf.Max(0f, 45f - pitch));
		if (Physics.Raycast(ray, out var hitInfo, 20f) && hitInfo.distance < height + 10f)
		{
			float angle = Mathf.Clamp(Time.deltaTime * -100f * (height + 10f - hitInfo.distance), vector.x, vector.y);
			base.transform.RotateAround(base.transform.position, base.transform.right, angle);
		}
		if (base.transform.position.y < height + 10f)
		{
			float angle2 = Mathf.Clamp(Time.deltaTime * -100f * (height + 10f - base.transform.position.y), vector.x, vector.y);
			base.transform.RotateAround(base.transform.position, base.transform.right, angle2);
		}
		else if (base.transform.position.y > height + 30f)
		{
			float angle3 = Mathf.Clamp(Time.deltaTime * 10f * (base.transform.position.y - height - 30f), vector.x, vector.y);
			base.transform.RotateAround(base.transform.position, base.transform.right, angle3);
		}
		float next = VelocityChaos.Next;
		float next2 = PitchChaos.Next;
		pitch = Pitch;
		vector = new Vector2(Mathf.Min(0f, -45f - pitch), Mathf.Max(0f, 45f - pitch));
		targetVelocity = 40f + next * 60f;
		float angle4 = Mathf.Clamp(Time.deltaTime * 100f * (next2 - 0.5f), vector.x, vector.y);
		base.transform.RotateAround(base.transform.position, base.transform.right, angle4);
		velocity = Mathf.Lerp(velocity, targetVelocity, 0.1f * Time.deltaTime);
		Vector3 vector2 = target - base.transform.position;
		base.transform.LookAt(base.transform.position + Vector3.Lerp(base.transform.forward, vector2.normalized, Time.deltaTime));
		base.transform.position += base.transform.forward * Time.deltaTime * velocity * 1000f / 60f / 60f;
	}

	private void OnStep()
	{
		target = new Vector3(Random.Range(-1000f, 1000f), base.transform.position.y, Random.Range(-1000f, 1000f));
	}
}
