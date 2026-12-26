using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_2DSimpleCharacterMove : DialogueEvent
{
	[SerializeField]
	public int CharcterNum;

	[SerializeField]
	public float Speed = 1f;

	[SerializeField]
	public int TargetTranformNum;

	[SerializeField]
	public bool NoWait;

	[SerializeField]
	public bool Teleport;

	[SerializeField]
	public bool EnableCheck;

	[SerializeField]
	public bool IsPlayer;

	[SerializeField]
	public bool IsNonWalkAnimation;

	public override string returnName()
	{
		if (IsPlayer)
		{
			return "(2D) 캐릭터 이동 : 플레이어";
		}
		return "(2D) 캐릭터 이동 : " + CharcterNum;
	}

	public override IEnumerator EventOn()
	{
		float num = 1f;
		try
		{
			DialogueMoveCharacter dialogueMoveCharacter = ((!IsPlayer) ? Dialogue.Instance.CharacterMove[CharcterNum] : FieldSystem.instance.Player.GetComponent<DialogueMoveCharacter>());
			if (Teleport)
			{
				dialogueMoveCharacter.transform.position = Dialogue.Instance.CharacterMoveTargetPos[TargetTranformNum].position;
			}
			else if (EnableCheck)
			{
				dialogueMoveCharacter.gameObject.SetActive(!dialogueMoveCharacter.gameObject.activeInHierarchy);
			}
			else
			{
				num = Vector3.Distance(dialogueMoveCharacter.transform.position, Dialogue.Instance.CharacterMoveTargetPos[TargetTranformNum].position);
				if (dialogueMoveCharacter.transform.position.x - Dialogue.Instance.CharacterMoveTargetPos[TargetTranformNum].position.x > 0f)
				{
					dialogueMoveCharacter.MainSpine.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				else
				{
					dialogueMoveCharacter.MainSpine.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				if (!IsNonWalkAnimation)
				{
					dialogueMoveCharacter.MainSpine.AnimationName = "walking";
					dialogueMoveCharacter.MainSpine.loop = true;
				}
				num *= 0.3f;
				num /= Speed;
				dialogueMoveCharacter.transform.DOMove(Dialogue.Instance.CharacterMoveTargetPos[TargetTranformNum].position, num).SetEase(Ease.Linear);
				if (!IsNonWalkAnimation)
				{
					UIManager.inst.StartCoroutine(Standing(dialogueMoveCharacter, num));
				}
			}
		}
		catch
		{
			Debug.Log("캐릭터 이동 오류. 캐릭터나 목표 위치 설정이 되어있는지 확인하세요");
		}
		if (!NoWait)
		{
			yield return new WaitForSecondsRealtime(num);
		}
	}

	public IEnumerator Standing(DialogueMoveCharacter MoveChar, float wait)
	{
		yield return new WaitForSecondsRealtime(wait);
		MoveChar.MainSpine.AnimationName = "standing";
		MoveChar.MainSpine.loop = true;
	}
}
