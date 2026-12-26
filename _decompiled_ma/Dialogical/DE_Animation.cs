using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_Animation : DialogueEvent
{
	[SerializeField]
	public DE_AnimationType PlayType;

	[SerializeField]
	public string PlayString;

	[SerializeField]
	public string BoolString_String;

	[SerializeField]
	public bool boolstring_Bool;

	[SerializeField]
	public int AnimationNumber;

	public override string returnName()
	{
		return PlayType switch
		{
			DE_AnimationType.STRINGPLAY => "애니메이션 재생 : " + PlayString, 
			DE_AnimationType.BOOLCHANGE => "애니메이션 Bool Change : " + BoolString_String, 
			_ => "", 
		};
	}

	public override IEnumerator EventOn()
	{
		switch (PlayType)
		{
		case DE_AnimationType.STRINGPLAY:
			Dialogue.Instance.Animations[AnimationNumber].Play(PlayString);
			break;
		case DE_AnimationType.BOOLCHANGE:
			Dialogue.Instance.Animations[AnimationNumber].SetBool(BoolString_String, boolstring_Bool);
			break;
		}
		yield return null;
	}
}
