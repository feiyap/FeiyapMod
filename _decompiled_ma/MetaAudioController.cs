using UnityEngine;

public class MetaAudioController : MonoBehaviour
{
	public AudioSource loopingSFX;

	public GameObject[] waveSfxPrefabs;

	public GameObject[] explosionSfxPregabs;

	public GameObject[] smallExplosionSfxPregabs;

	public float globalProgressSpeed = 1f;

	private float globalProgress;

	private void Start()
	{
		globalProgress = 0f;
	}

	public void EmitParticleExplosion(Vector3 pos, bool big)
	{
		if (big)
		{
			Object.Instantiate(explosionSfxPregabs[Random.Range(0, explosionSfxPregabs.Length)], pos, base.transform.rotation);
		}
		else
		{
			Object.Instantiate(smallExplosionSfxPregabs[Random.Range(0, smallExplosionSfxPregabs.Length)], pos, base.transform.rotation);
		}
	}

	private void Update()
	{
		if (Input.GetMouseButton(0))
		{
			globalProgress = 1f;
		}
		if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
		{
			Object.Instantiate(waveSfxPrefabs[Random.Range(0, waveSfxPrefabs.Length)], base.transform.position, base.transform.rotation);
		}
		if (globalProgress >= 0f)
		{
			globalProgress -= Time.deltaTime * globalProgressSpeed;
		}
		loopingSFX.volume = globalProgress;
	}
}
