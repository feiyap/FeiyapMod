using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ChronoArkMod.DialogueCreate;

public class DialogueParameter
{
	public bool AutoPlay;

	public Animator[] Animations;

	public bool BattleOnlyAllyWindowOff;

	public DialogueMoveCharacter[] CharacterMove;

	public Transform[] CharacterMoveTargetPos;

	public Action ConversationOver;

	public Action ConversationStarted;

	public Transform[] CutSceneCameraPos;

	public UnityEvent DialogueEnd;

	public List<UnityEvent> DialogueEvent;

	public bool doPlayAudio = true;

	public Action NextConversationNode;

	public bool StoryDialogue;

	public bool UIOffDialogue;

	public virtual void ApplyTo(Dialogue dialogue)
	{
		dialogue.AutoPlay = AutoPlay;
		dialogue.Animations = Animations;
		dialogue.CharacterMove = CharacterMove;
		dialogue.BattleOnlyAllyWindowOff = BattleOnlyAllyWindowOff;
		dialogue.CharacterMove = CharacterMove;
		dialogue.CharacterMoveTargetPos = CharacterMoveTargetPos;
		dialogue.ConversationOver = ConversationOver;
		dialogue.ConversationStarted = ConversationStarted;
		dialogue.CutSceneCameraPos = CutSceneCameraPos;
		dialogue.DialogueEnd = DialogueEnd;
		dialogue.doPlayAudio = doPlayAudio;
		dialogue.NextConversationNode = NextConversationNode;
		dialogue.StoryDialogue = StoryDialogue;
		dialogue.UIOffDialogue = UIOffDialogue;
	}
}
