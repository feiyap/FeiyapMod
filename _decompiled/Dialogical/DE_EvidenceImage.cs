using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_EvidenceImage : DialogueEvent
{
	[SerializeField]
	public Sprite MainSprite;

	[SerializeField]
	public bool IsOff;

	public override string returnName()
	{
		if (IsOff)
		{
			return "자료 이미지 종료";
		}
		if (MainSprite != null)
		{
			return "자료 이미지 : " + MainSprite.name;
		}
		return "자료 이미지 : 경고! 이미지가 없음";
	}

	public override IEnumerator EventOn()
	{
		if (IsOff)
		{
			UIManager.inst.TextDialogue.EvidenceAni.SetBool("On", value: false);
		}
		else
		{
			UIManager.inst.TextDialogue.Evidencesprite.sprite = MainSprite;
			UIManager.inst.TextDialogue.EvidenceAni.SetBool("On", value: true);
		}
		yield return null;
	}
}
