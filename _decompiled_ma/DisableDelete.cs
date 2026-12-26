using UnityEngine;

public class DisableDelete : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
		Object.Destroy(base.gameObject);
	}
}
