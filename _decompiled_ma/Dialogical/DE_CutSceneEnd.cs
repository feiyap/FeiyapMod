using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_CutSceneEnd : DialogueEvent
{
	[SerializeField]
	public float FadeSpeed;

	public override string returnName()
	{
		return "컷씬 종료";
	}

	public override IEnumerator EventOn()
	{
		if (FadeSpeed == 0f)
		{
			FadeSpeed = 1f;
		}
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.speed = FadeSpeed;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.SetBool("On", value: false);
		yield return new WaitForSecondsRealtime(0.5f / FadeSpeed);
	}
}
