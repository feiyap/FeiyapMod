using UnityEngine;

public class MassiveCloudsCameraMove : MonoBehaviour
{
	public float velocity = 100f;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKey("w"))
		{
			base.transform.position += base.transform.forward * velocity;
		}
		if (Input.GetKey("a"))
		{
			base.transform.position -= base.transform.right * velocity;
		}
		if (Input.GetKey("s"))
		{
			base.transform.position -= base.transform.forward * velocity;
		}
		if (Input.GetKey("d"))
		{
			base.transform.position += base.transform.right * velocity;
		}
		if (Input.GetKey("e"))
		{
			base.transform.position += base.transform.up * velocity;
		}
		if (Input.GetKey("q"))
		{
			base.transform.position -= base.transform.up * velocity;
		}
	}
}
