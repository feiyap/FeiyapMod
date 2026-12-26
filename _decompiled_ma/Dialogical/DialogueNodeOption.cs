using System;
using System.Collections.Generic;
using Dialogical.ParameterSets;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueNodeOption : DialogueBaseOption
{
	[SerializeField]
	private long _guid = Helpers.GetRandomLong();

	[SerializeField]
	public string preCondition = "";

	[SerializeField]
	public DialogueParameterSetBase preConditionParameterSet;

	[SerializeField]
	public List<string> Text = new List<string>();

	[SerializeField]
	public string postEvent = "";

	[SerializeField]
	public DialogueParameterSetBase postEventParameterSet;

	[SerializeField]
	public bool isShownOncePerConversation;

	public long guid => _guid;
}
