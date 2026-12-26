using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_SpineAnimation : DialogueEvent
{
	[SerializeField]
	public int CharNum;

	[SerializeField]
	public bool Loop;

	[SerializeField]
	public string AnimationName;

	[SerializeField]
	public bool IsPlayer;

	public override string returnName()
	{
		if (IsPlayer)
		{
			return "스파인 애니메이션 재생 : 플레이어 " + AnimationName;
		}
		return "스파인 애니메이션 재생 : " + CharNum + " " + AnimationName;
	}

	public override IEnumerator EventOn()
	{
		DialogueMoveCharacter dialogueMoveCharacter = ((!IsPlayer) ? Dialogue.Instance.CharacterMove[CharNum] : FieldSystem.instance.Player.GetComponent<DialogueMoveCharacter>());
		dialogueMoveCharacter.MainSpine.loop = Loop;
		dialogueMoveCharacter.MainSpine.AnimationName = AnimationName;
		yield return null;
	}
}
