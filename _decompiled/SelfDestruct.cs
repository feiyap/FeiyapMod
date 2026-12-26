using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
	public float selfdestruct_in = 4f;

	private void Start()
	{
		Object.Destroy(base.gameObject, selfdestruct_in);
	}
}
