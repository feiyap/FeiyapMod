using UnityEngine;

public class LBossSoundPrefab : MonoBehaviour
{
	public GameObject MainMapObject;

	private void Start()
	{
		base.transform.SetParent(null);
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
