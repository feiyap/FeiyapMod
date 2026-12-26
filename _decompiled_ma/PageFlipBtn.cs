using UnityEngine;

public class PageFlipBtn : MonoBehaviour
{
	public GameObject Line;

	public bool IsOver;

	public bool IsClick;

	private void Start()
	{
		IsOver = true;
		MouseExit();
	}

	private void Update()
	{
		if (IsClick)
		{
			base.transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
			Line.gameObject.SetActive(value: true);
		}
	}

	public void MouseOver()
	{
		if (!IsOver)
		{
			IsOver = true;
			base.transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
		}
	}

	public void MouseExit()
	{
		if (IsOver)
		{
			IsOver = false;
			base.transform.localScale = new Vector3(1f, 1f, 1f);
			Line.gameObject.SetActive(value: false);
		}
	}
}
