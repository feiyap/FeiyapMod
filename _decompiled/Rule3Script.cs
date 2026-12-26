using System.Collections;
using UnityEngine;

public class Rule3Script : MonoBehaviour
{
	public Shake[] Shakes;

	public GameObject[] DeadPerson;

	public Animator VotedAni;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
		StartCoroutine(Rule3());
	}

	public IEnumerator Rule3()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		for (int i = 0; i < 13; i++)
		{
			yield return StartCoroutine(Persons(i));
		}
		yield return new WaitForSecondsRealtime(0.1f);
		VotedAni.Play("RulePerson_Voted");
		VotedAni.Play("RulePerson_Voted_Light");
	}

	public IEnumerator Persons(int Num)
	{
		DeadPerson[Num].SetActive(value: true);
		Shakes[Num].ShakeEndbled(12f, 6f, 30);
		Shakes[Num].gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, -22f);
		yield return new WaitForSecondsRealtime(0.125f);
	}
}
