using UnityEngine;

public class CardAniParticle : MonoBehaviour
{
	public GameObject Gray;

	public GameObject Red;

	public GameObject Yello;

	public TrailRenderer Trail;

	public void ColorChangeRed()
	{
		Red.SetActive(value: true);
	}

	public void ColorChangeWhite()
	{
		Gray.SetActive(value: true);
	}

	public void ColorChangeYello()
	{
		Yello.SetActive(value: true);
	}
}
