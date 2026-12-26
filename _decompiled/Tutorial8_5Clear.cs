using System.Collections;
using UnityEngine;

public class Tutorial8_5Clear : MonoBehaviour
{
	public Animator MyAni;

	public GameObject nextAct;

	public bool is8_5;

	public bool is9;

	private bool clickon;

	private IEnumerator Start()
	{
		nextAct.SetActive(value: false);
		yield return new WaitForSecondsRealtime(0.5f);
		nextAct.SetActive(value: true);
		clickon = true;
		yield return null;
	}

	public void Update()
	{
		if (clickon && Input.anyKeyDown)
		{
			MyAni.Play("Tutorial_Off");
			_ = is8_5;
			_ = is9;
		}
	}
}
