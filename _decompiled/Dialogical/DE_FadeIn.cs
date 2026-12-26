using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_FadeIn : DialogueEvent
{
	[SerializeField]
	public float FadeTime = 1f;

	[SerializeField]
	public FadeList anilist;

	[SerializeField]
	public bool NoWait;

	public override string returnName()
	{
		return "페이드 인 : " + FadeTime + "속도," + anilist.ToString();
	}

	public override IEnumerator EventOn()
	{
		if (NoWait)
		{
			switch (anilist)
			{
			case FadeList.Black:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(FadeTime));
				break;
			case FadeList.BlockBlack:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeSquare_In());
				break;
			case FadeList.White:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeWhite_In(FadeTime));
				break;
			}
		}
		else
		{
			switch (anilist)
			{
			case FadeList.Black:
				yield return UIManager.inst.FadeBlack_In(FadeTime);
				break;
			case FadeList.BlockBlack:
				yield return UIManager.inst.FadeSquare_In();
				break;
			case FadeList.White:
				yield return UIManager.inst.FadeWhite_In(FadeTime);
				break;
			}
		}
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.EventUnder.transform);
	}
}
