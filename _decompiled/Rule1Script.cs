using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Rule1Script : MonoBehaviour
{
	public Transform[] Targets;

	public Transform[] TargetVoteGets;

	public Transform[] Votes;

	public Animator VotedAni;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
		StartCoroutine(VoteAni());
	}

	public IEnumerator VoteAni()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		StartCoroutine(VotePerson(0, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(1, 1));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(2, 2));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(3, 2));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(4, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(5, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(6, 1));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(7, 3));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(8, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(9, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(10, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(11, 1));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(12, 0));
		yield return new WaitForSecondsRealtime(0.15f);
		StartCoroutine(VotePerson(13, 0));
		yield return new WaitForSecondsRealtime(0.3f);
		VotedAni.Play("RulePerson_Voted");
		VotedAni.Play("RulePerson_Voted_Light");
	}

	public IEnumerator VotePerson(int Mynum, int TargetNum)
	{
		Votes[Mynum].DOMove(Targets[TargetNum].position, 0.3f);
		yield return new WaitForSecondsRealtime(0.3f);
		Votes[Mynum].transform.SetParent(TargetVoteGets[TargetNum]);
	}
}
