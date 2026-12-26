using UnityEngine;

public class ChildClear : MonoBehaviour
{
	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static void Clear(Transform tr)
	{
		for (int i = 0; i < tr.childCount; i++)
		{
			Object.Destroy(tr.GetChild(i).gameObject);
		}
	}
}
