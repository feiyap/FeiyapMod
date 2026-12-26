using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
	public float timeToDestroy = 2f;

	private void Start()
	{
		Object.Destroy(base.gameObject, timeToDestroy);
	}
}
