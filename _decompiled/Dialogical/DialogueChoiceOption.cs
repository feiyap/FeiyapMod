using System;
using Dialogical.ParameterSets;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueChoiceOption : DialogueBaseOption
{
	public static readonly Vector2 initialNodeOptionSize = new Vector2(140f, 10f);

	[SerializeField]
	public string condition = "";

	[SerializeField]
	public DialogueParameterSetBase conditionParameterSet;
}
