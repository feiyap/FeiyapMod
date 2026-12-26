using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_MovingCutScene : DialogueEvent
{
	[SerializeField]
	public DEAniCutScene MainValue;

	[SerializeField]
	public GameObject StartCutScene;

	[SerializeField]
	public float FadeSpeed;

	[SerializeField]
	public bool BlackOut;

	public override string returnName()
	{
		if (MainValue == DEAniCutScene.ENDCUTSCENE)
		{
			return "애니 컷씬 종료";
		}
		if (MainValue == DEAniCutScene.STARTCUTSCENE)
		{
			return "애니 컷씬 시작";
		}
		return "애니 컷씬 넘기기";
	}

	public override IEnumerator EventOn()
	{
		switch (MainValue)
		{
		case DEAniCutScene.ENDCUTSCENE:
			yield return UIManager.inst.StartCoroutine(UIManager.inst.TextDialogue.MovingCutsc.EndIenum(FadeSpeed, BlackOut));
			break;
		case DEAniCutScene.NEXTCUTSCENE:
			UIManager.inst.TextDialogue.MovingCutsc.Next();
			yield return new WaitForSecondsRealtime(FadeSpeed);
			break;
		case DEAniCutScene.STARTCUTSCENE:
			UIManager.inst.TextDialogue.MovingCutsc = UnityEngine.Object.Instantiate(StartCutScene, UIManager.inst.TextDialogue.BG.transform).GetComponent<MovingCutScene>();
			UIManager.inst.TextDialogue.MovingCutsc.StartCut(FadeSpeed);
			yield return new WaitForSecondsRealtime(FadeSpeed);
			break;
		}
	}
}
