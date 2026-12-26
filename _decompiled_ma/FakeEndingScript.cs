using UnityEngine;

public class FakeEndingScript : MonoBehaviour
{
	public GameObject CanvasObject;

	public GameObject InstCanvasObject;

	private void Start()
	{
	}

	private void Awake()
	{
		InstCanvasObject = Object.Instantiate(CanvasObject);
	}

	private void Update()
	{
	}

	public void DestroySelf()
	{
		Object.Destroy(base.gameObject);
	}

	public void OnDestroy()
	{
		Object.Destroy(InstCanvasObject);
	}
}
