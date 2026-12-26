using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileMoveScript : MonoBehaviour
{
	public float speed;

	[Tooltip("From 0% to 100%")]
	public float accuracy;

	public float fireRate;

	public GameObject muzzlePrefab;

	public GameObject hitPrefab;

	public AudioClip shotSFX;

	public AudioClip hitSFX;

	public List<GameObject> trails;

	private float speedRandomness;

	private Vector3 offset;

	private bool collided;

	private Rigidbody rb;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		if (accuracy != 100f)
		{
			accuracy = 1f - accuracy / 100f;
			for (int i = 0; i < 2; i++)
			{
				float num = 1f * Random.Range(0f - accuracy, accuracy);
				int num2 = Random.Range(0, 2);
				if (i == 0)
				{
					if (num2 == 0)
					{
						offset = new Vector3(0f, 0f - num, 0f);
					}
					else
					{
						offset = new Vector3(0f, num, 0f);
					}
				}
				else if (num2 == 0)
				{
					offset = new Vector3(0f, offset.y, 0f - num);
				}
				else
				{
					offset = new Vector3(0f, offset.y, num);
				}
			}
		}
		if (muzzlePrefab != null)
		{
			GameObject gameObject = Object.Instantiate(muzzlePrefab, base.transform.position, Quaternion.identity);
			gameObject.transform.forward = base.gameObject.transform.forward + offset;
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
		if (shotSFX != null && (bool)GetComponent<AudioSource>())
		{
			GetComponent<AudioSource>().PlayOneShot(shotSFX);
		}
	}

	private void FixedUpdate()
	{
		if (speed != 0f && rb != null)
		{
			rb.position += (base.transform.forward + offset) * (speed * Time.deltaTime);
		}
	}

	private void OnCollisionEnter(Collision co)
	{
		if (!(co.gameObject.tag != "Bullet") || collided)
		{
			return;
		}
		collided = true;
		if (shotSFX != null && (bool)GetComponent<AudioSource>())
		{
			GetComponent<AudioSource>().PlayOneShot(hitSFX);
		}
		if (trails.Count > 0)
		{
			for (int i = 0; i < trails.Count; i++)
			{
				trails[i].transform.parent = null;
				ParticleSystem component = trails[i].GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.Stop();
					Object.Destroy(component.gameObject, component.main.duration + component.main.startLifetime.constantMax);
				}
			}
		}
		speed = 0f;
		GetComponent<Rigidbody>().isKinematic = true;
		ContactPoint contactPoint = co.contacts[0];
		Quaternion rotation = Quaternion.FromToRotation(Vector3.up, contactPoint.normal);
		Vector3 point = contactPoint.point;
		if (hitPrefab != null)
		{
			GameObject gameObject = Object.Instantiate(hitPrefab, point, rotation);
			ParticleSystem component2 = gameObject.GetComponent<ParticleSystem>();
			if (component2 == null)
			{
				ParticleSystem component3 = gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
				Object.Destroy(gameObject, component3.main.duration);
			}
			else
			{
				Object.Destroy(gameObject, component2.main.duration);
			}
		}
		StartCoroutine(DestroyParticle(0f));
	}

	public IEnumerator DestroyParticle(float waitTime)
	{
		if (base.transform.childCount > 0 && waitTime != 0f)
		{
			List<Transform> tList = new List<Transform>();
			foreach (Transform item in base.transform.GetChild(0).transform)
			{
				tList.Add(item);
			}
			while (base.transform.GetChild(0).localScale.x > 0f)
			{
				yield return new WaitForSeconds(0.01f);
				base.transform.GetChild(0).localScale -= new Vector3(0.1f, 0.1f, 0.1f);
				for (int i = 0; i < tList.Count; i++)
				{
					tList[i].localScale -= new Vector3(0.1f, 0.1f, 0.1f);
				}
			}
		}
		yield return new WaitForSeconds(waitTime);
		Object.Destroy(base.gameObject);
	}
}
