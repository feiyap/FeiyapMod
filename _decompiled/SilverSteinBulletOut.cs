using UnityEngine;

public class SilverSteinBulletOut : MonoBehaviour
{
	public float XRand;

	private void Start()
	{
		XRand = Random.Range(-15f, 15f);
	}

	private void Update()
	{
		base.transform.Translate(XRand / 800f, 0f, 0f);
	}
}
