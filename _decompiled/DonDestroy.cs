using UnityEngine;

public class DonDestroy : MonoBehaviour
{
	private void Awake()
	{
		if (GameObject.FindGameObjectsWithTag("eventsystem").Length >= 2)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
