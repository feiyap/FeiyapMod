using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
	public bool INFINITE_LOOP;

	public bool DESTROY_ON_END;

	public float duration = 5.5f;

	public ParticleSystem[] all_particles;

	private float start_time = -100f;

	private bool GO = true;

	private void Start()
	{
		start_time = Time.time;
	}

	private void Update()
	{
		if (!INFINITE_LOOP && duration + start_time <= Time.time && GO)
		{
			StopAnimation();
		}
	}

	private void StopAnimation()
	{
		for (int i = 0; i < all_particles.Length; i++)
		{
			all_particles[i].Stop();
		}
		GO = false;
		if (DESTROY_ON_END)
		{
			Object.Destroy(base.gameObject, 0.175f);
		}
	}

	private void PlayAnimation()
	{
		for (int i = 0; i < all_particles.Length; i++)
		{
			all_particles[i].Play();
		}
		start_time = Time.time;
		GO = true;
	}
}
