using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_2DSimpleCharacterFlip : DialogueEvent
{
	[SerializeField]
	public int CharcterNum;

	[SerializeField]
	public bool RightView;

	[SerializeField]
	public bool IsPlayer;

	public override string returnName()
	{
		if (IsPlayer)
		{
			if (RightView)
			{
				return "(2D) 캐릭터 방향 : 플레이어 오른쪽 보기";
			}
			return "(2D) 캐릭터 방향 : 플레이어 왼쪽 보기";
		}
		if (RightView)
		{
			return "(2D) 캐릭터 방향 : " + CharcterNum + " 오른쪽 보기";
		}
		return "(2D) 캐릭터 방향 : " + CharcterNum + " 왼쪽 보기";
	}

	public override IEnumerator EventOn()
	{
		DialogueMoveCharacter dialogueMoveCharacter = ((!IsPlayer) ? Dialogue.Instance.CharacterMove[CharcterNum] : FieldSystem.instance.Player.GetComponent<DialogueMoveCharacter>());
		if (RightView)
		{
			dialogueMoveCharacter.MainSpine.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			dialogueMoveCharacter.MainSpine.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		yield return null;
	}
}
