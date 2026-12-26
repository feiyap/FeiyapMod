using System.Collections.Generic;
using Dialogical;
using Dialogical.ParameterSets;
using UnityEngine;

namespace ChronoArkMod.DialogueCreate;

public class DialogueNodeParameter
{
	public AudioClip Audio;

	public float AudioDelay;

	public float autoChoiceDelay;

	public int autoChoiceIndex;

	public List<DialogueEvent> Events1 = new List<DialogueEvent>();

	public Sprite FaceChip;

	public string globalEvent = "";

	public DialogueParameterSetBase globalEventParameterSet;

	public string localEvent = "";

	public DialogueParameterSetBase localEventParameterSet;

	public int NameIndex;

	public bool StandingBefore;

	public Sprite Standing_3DMap;

	public string Standing_3DMap_Number;

	public string Standing_Path;

	public string Text;

	public virtual void ApplyTo(DialogueNode dialogueNode)
	{
		dialogueNode.Audio = new List<AudioClip> { Audio };
		dialogueNode.AudioDelay = new List<float> { AudioDelay };
		dialogueNode.autoChoiceDelay = autoChoiceDelay;
		dialogueNode.autoChoiceIndex = autoChoiceIndex;
		dialogueNode.Events1 = Events1;
		dialogueNode.FaceChip = FaceChip;
		dialogueNode.globalEvent = globalEvent;
		dialogueNode.globalEventParameterSet = globalEventParameterSet;
		dialogueNode.localEvent = localEvent;
		dialogueNode.localEventParameterSet = localEventParameterSet;
		dialogueNode.NameIndex = NameIndex;
		dialogueNode.StandingBefore = StandingBefore;
		dialogueNode.Standing_3DMap = Standing_3DMap;
		dialogueNode.Standing_3DMap_Number = Standing_3DMap_Number;
		dialogueNode.Standing_Path = Standing_Path;
		dialogueNode.Text = new List<string> { Text };
	}
}
