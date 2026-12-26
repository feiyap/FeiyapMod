using UnityEngine;

public class lightScript : MonoBehaviour
{
	private bool Impact;

	public float Sqr;

	private void Start()
	{
		Impact = true;
		base.gameObject.GetComponent<Light>().intensity = 7f;
		Sqr = base.gameObject.GetComponent<Light>().intensity * base.gameObject.GetComponent<Light>().intensity * ((base.gameObject.GetComponent<Light>().intensity < 0f) ? (-1f) : 1f);
	}

	private void Update()
	{
		if (Impact)
		{
			base.gameObject.GetComponent<Light>().intensity -= 1f / Time.deltaTime * Sqr * 0.0001f;
			if (base.gameObject.GetComponent<Light>().intensity <= 0f)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
