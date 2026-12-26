using UnityEngine;

public class MainOptionOutCheck : MonoBehaviour
{
	public GameObject Active;

	private void Start()
	{
	}

	private void Update()
	{
		if (UIManager.MainOptionOut)
		{
			Active.SetActive(value: false);
		}
		else
		{
			Active.SetActive(value: true);
		}
	}
}
