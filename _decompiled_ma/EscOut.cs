using UnityEngine;

public class EscOut : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
