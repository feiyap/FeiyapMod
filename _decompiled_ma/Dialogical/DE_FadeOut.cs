using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_FadeOut : DialogueEvent
{
	[SerializeField]
	public float FadeTime = 1f;

	[SerializeField]
	public FadeList anilist;

	[SerializeField]
	public FadeLayar Fadelayer;

	[SerializeField]
	public bool NoWait;

	public override string returnName()
	{
		return "페이드 아웃 : " + FadeTime + "속도," + anilist.ToString() + "," + Fadelayer.ToString();
	}

	public override IEnumerator EventOn()
	{
		switch (Fadelayer)
		{
		case FadeLayar.Under:
			UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeUp.transform);
			break;
		case FadeLayar.Up:
			UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.EventUnder.transform);
			break;
		}
		if (!NoWait)
		{
			switch (anilist)
			{
			case FadeList.Black:
				yield return UIManager.inst.FadeBlack_Out(FadeTime);
				break;
			case FadeList.BlockBlack:
				yield return UIManager.inst.FadeSquare_Out();
				break;
			case FadeList.White:
				yield return UIManager.inst.FadeWhite_Out(FadeTime);
				break;
			}
		}
		else
		{
			switch (anilist)
			{
			case FadeList.Black:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(FadeTime));
				break;
			case FadeList.BlockBlack:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeSquare_Out());
				break;
			case FadeList.White:
				UIManager.inst.StartCoroutine(UIManager.inst.FadeWhite_Out(FadeTime));
				break;
			}
		}
	}
}
