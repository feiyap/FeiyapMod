using UnityEngine;

public class SimpleProjectileSphere : MonoBehaviour
{
	public float force;

	private Rigidbody rb;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		rb.AddForce(base.transform.forward * force);
		Object.Destroy(base.gameObject, 2.5f);
	}

	private void Update()
	{
	}
}
