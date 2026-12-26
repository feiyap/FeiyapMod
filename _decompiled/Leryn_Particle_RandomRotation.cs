using UnityEngine;

public class Leryn_Particle_RandomRotation : MonoBehaviour
{
	private void Start()
	{
		base.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0, 360));
	}

	private void Update()
	{
	}
}
