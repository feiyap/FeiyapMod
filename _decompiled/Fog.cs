using UnityEngine;

public class Fog : MonoBehaviour
{
	public bool rev;

	private void Start()
	{
	}

	private void Update()
	{
		if (rev)
		{
			base.transform.position += new Vector3(-0.01f, 0f, 0f);
		}
		else
		{
			base.transform.position += new Vector3(0.01f, 0f, 0f);
		}
	}
}
