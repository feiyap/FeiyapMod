using System;
using System.Collections.Generic;
using Dialogical.ParameterSets;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueNode : InstantiableNode
{
	[SerializeField]
	public int NameIndex;

	[SerializeField]
	private long _guid = Helpers.GetRandomLong();

	[SerializeField]
	public string globalEvent = "";

	[SerializeField]
	public DialogueParameterSetBase globalEventParameterSet;

	[SerializeField]
	public Sprite FaceChip;

	[SerializeField]
	public Sprite Standing;

	[SerializeField]
	public string Standing_Path;

	[SerializeField]
	public Sprite Standing_3DMap;

	[SerializeField]
	public string Standing_3DMap_Number;

	[SerializeField]
	public bool StandingBefore;

	[SerializeField]
	public string localEvent = "";

	[SerializeField]
	public DialogueParameterSetBase localEventParameterSet;

	[SerializeField]
	public List<string> Text = new List<string>();

	[SerializeField]
	public List<AudioClip> Audio = new List<AudioClip>();

	[SerializeField]
	public List<float> AudioDelay = new List<float>();

	[SerializeField]
	public List<DialogueEvent> Events1 = new List<DialogueEvent>();

	[SerializeField]
	public float autoChoiceDelay;

	[SerializeField]
	public int autoChoiceIndex;

	public long guid => _guid;
}
