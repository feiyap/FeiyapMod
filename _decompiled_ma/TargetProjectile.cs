using UnityEngine;

public class TargetProjectile : MonoBehaviour
{
	public float speed = 15f;

	public GameObject hit;

	public GameObject flash;

	public GameObject[] Detached;

	public bool LocalRotation;

	private Transform target;

	private Vector3 targetOffset;

	[Space]
	[Header("PROJECTILE PATH")]
	private float randomUpAngle;

	private float randomSideAngle;

	public float sideAngle = 25f;

	public float upAngle = 20f;

	private void Start()
	{
		FlashEffect();
		newRandom();
	}

	private void newRandom()
	{
		randomUpAngle = Random.Range(0f, upAngle);
		randomSideAngle = Random.Range(0f - sideAngle, sideAngle);
	}

	public void UpdateTarget(Transform targetPosition, Vector3 Offset)
	{
		target = targetPosition;
		targetOffset = Offset;
	}

	private void Update()
	{
		if (target == null)
		{
			GameObject[] detached = Detached;
			foreach (GameObject gameObject in detached)
			{
				if (gameObject != null)
				{
					gameObject.transform.parent = null;
				}
			}
			Object.Destroy(base.gameObject);
		}
		else
		{
			Vector3 axis = Vector3.Cross(target.position + targetOffset - base.transform.position, Vector3.up);
			Vector3 forward = Quaternion.Euler(0f, randomSideAngle, 0f) * Quaternion.AngleAxis(randomUpAngle, axis) * (target.position + targetOffset - base.transform.position);
			float num = Time.deltaTime * speed;
			if (forward.magnitude <= num)
			{
				HitTarget();
				return;
			}
			base.transform.Translate(forward.normalized * num, Space.World);
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	private void FlashEffect()
	{
		if (flash != null)
		{
			GameObject gameObject = Object.Instantiate(flash, base.transform.position, Quaternion.identity);
			gameObject.transform.forward = base.gameObject.transform.forward;
			ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
			if (component != null)
			{
				Object.Destroy(gameObject, component.main.duration);
				return;
			}
			ParticleSystem component2 = gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
			Object.Destroy(gameObject, component2.main.duration);
		}
	}

	private void HitTarget()
	{
		if (hit != null)
		{
			Quaternion rotation = base.transform.rotation;
			if (LocalRotation)
			{
				rotation = Quaternion.Euler(0f, 0f, 0f);
			}
			GameObject gameObject = Object.Instantiate(hit, target.position + targetOffset, rotation);
			ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
			if (component != null)
			{
				Object.Destroy(gameObject, component.main.duration);
			}
			else
			{
				ParticleSystem component2 = gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
				Object.Destroy(gameObject, component2.main.duration);
			}
		}
		GameObject[] detached = Detached;
		foreach (GameObject gameObject2 in detached)
		{
			if (gameObject2 != null)
			{
				gameObject2.transform.parent = null;
			}
		}
		Object.Destroy(base.gameObject);
	}
}
