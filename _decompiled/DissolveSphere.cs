using UnityEngine;

public class DissolveSphere : MonoBehaviour
{
	private Material mat;

	private void Start()
	{
		mat = GetComponent<Renderer>().material;
	}

	private void Update()
	{
		mat.SetFloat("_DissolveAmount", Mathf.Sin(Time.time) / 2f + 0.5f);
	}
}
