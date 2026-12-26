using UnityEngine;

public class ControlParticlesSpawner : MonoBehaviour
{
	public ParticleSystem cps;

	public string bulletTag = "SineBullet";

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag(bulletTag))
		{
			Object.Destroy(collision.gameObject);
			cps.transform.position = collision.transform.position;
			cps.Emit(1);
		}
	}
}
