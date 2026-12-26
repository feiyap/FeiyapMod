using System.Collections;
using UnityEngine;

public class FrontAttack : MonoBehaviour
{
	public Transform pivot;

	public Vector3 startRotation;

	public float speed = 15f;

	public float drug = 1f;

	public GameObject craterPrefab;

	public ParticleSystem ps;

	public bool playPS;

	public float spawnRate = 1f;

	public float spawnDuration = 1f;

	public float positionOffset;

	public bool changeScale;

	private float randomTimer;

	private float attackingTimer;

	private float startSpeed;

	private Vector3 stepPosition;

	[Space]
	[Header("Effect with Mesh animation")]
	public bool effectWithAnimation;

	public Animator[] anim;

	public float delay;

	public bool playMeshEffect;

	private void Update()
	{
		if (playMeshEffect)
		{
			StartCoroutine(MeshEffect());
			playMeshEffect = false;
		}
	}

	public void PrepeareAttack(Vector3 targetPoint)
	{
		if (effectWithAnimation)
		{
			StartCoroutine(MeshEffect());
			return;
		}
		if (playPS)
		{
			ps.Play();
		}
		startSpeed = speed;
		base.transform.parent = null;
		base.transform.position = pivot.position;
		Vector3 forward = targetPoint - base.transform.position;
		forward.y = 0f;
		if (!playPS)
		{
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
		else
		{
			base.transform.rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(startRotation);
		}
		stepPosition = pivot.position;
		randomTimer = 0f;
		StartCoroutine(StartMove());
	}

	public IEnumerator MeshEffect()
	{
		if (playPS)
		{
			ps.Play();
		}
		yield return new WaitForSeconds(delay);
		Animator[] array = anim;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetTrigger("Attack");
		}
	}

	public IEnumerator StartMove()
	{
		attackingTimer += Time.deltaTime;
		while (true)
		{
			randomTimer += Time.deltaTime;
			startSpeed *= drug;
			base.transform.position += base.transform.forward * (startSpeed * Time.deltaTime);
			if ((base.transform.position - stepPosition).magnitude > spawnRate)
			{
				if (craterPrefab != null)
				{
					Vector3 vector = new Vector3(Random.Range(0f - positionOffset, positionOffset), 0f, Random.Range(0f - positionOffset, positionOffset));
					Vector3 position = base.transform.position + vector * randomTimer * 2f;
					if (Terrain.activeTerrain != null)
					{
						position.y = Terrain.activeTerrain.SampleHeight(base.transform.position);
					}
					GameObject gameObject = Object.Instantiate(craterPrefab, position, Quaternion.identity);
					if (changeScale)
					{
						gameObject.transform.localScale += new Vector3(randomTimer * 2f, randomTimer * 2f, randomTimer * 2f);
					}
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
				stepPosition = base.transform.position;
			}
			if (randomTimer > spawnDuration)
			{
				break;
			}
			yield return null;
		}
		base.transform.parent = pivot;
		base.transform.position = pivot.position;
		base.transform.rotation = Quaternion.Euler(startRotation);
	}
}
