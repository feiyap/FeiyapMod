using UnityEngine;

public class ThisDestroy : MonoBehaviour
{
	public float time = 1f;

	private void Start()
	{
		Object.Destroy(base.gameObject, time);
		base.enabled = false;
	}

	private void Update()
	{
	}
}
