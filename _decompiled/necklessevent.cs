using System.Collections;
using UnityEngine;

public class necklessevent : MonoBehaviour
{
	public GameObject[] OffObjects;

	public void Update()
	{
	}

	public void EventOn()
	{
		StageSystem.instance.StartCoroutine(NecklessGet());
	}

	public void Touch()
	{
		TutorialSystem.TutorialFlag(1);
	}

	public IEnumerator NecklessGet()
	{
		yield return new WaitForSeconds(0.7f);
		yield return new WaitForSeconds(0.5f);
		yield return null;
	}
}
