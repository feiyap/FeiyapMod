using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_CutScene : DialogueEvent
{
	[SerializeField]
	public Sprite CutSceneSprite;

	[SerializeField]
	public float FadeSpeed;

	public override string returnName()
	{
		if (CutSceneSprite != null)
		{
			return "컷씬 : " + CutSceneSprite.name;
		}
		return "컷씬 : 경고! 컷씬 이미지가 없음";
	}

	public override IEnumerator EventOn()
	{
		UIManager.inst.TextDialogue.BG2.sprite = CutSceneSprite;
		UIManager.inst.TextDialogue.BG2.SetNativeSize();
		if (FadeSpeed == 0f)
		{
			FadeSpeed = 1f;
		}
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.speed = FadeSpeed;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.SetBool("On", value: true);
		yield return new WaitForSecondsRealtime(0.5f / FadeSpeed);
		UIManager.inst.TextDialogue.BG.sprite = UIManager.inst.TextDialogue.BG2.sprite;
		UIManager.inst.TextDialogue.BG.SetNativeSize();
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.speed = 99f;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.SetBool("On", value: true);
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.speed = 99f;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.SetBool("On", value: false);
		yield return new WaitForFixedUpdate();
		UIManager.inst.TextDialogue.BG2.sprite = null;
	}
}
