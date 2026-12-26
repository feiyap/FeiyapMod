using UnityEngine;
using UnityEngine.UI;

public class BarTail : MonoBehaviour
{
	public Image MainBar;

	public Image Tail;

	private float CF;

	public float Speed = 0.05f;

	private void Start()
	{
	}

	private void Update()
	{
		if (Tail != null && Tail.fillAmount != MainBar.fillAmount)
		{
			Tail.fillAmount = Mathf.SmoothDamp(Tail.fillAmount, MainBar.fillAmount, ref CF, Speed);
		}
	}
}
