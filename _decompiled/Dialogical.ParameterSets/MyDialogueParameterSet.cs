using UnityEngine;

namespace Dialogical.ParameterSets;

public class MyDialogueParameterSet : DialogueParameterSetBase
{
	public string param1;

	[Range(0f, 1f)]
	public float param2;

	public Color color;

	public void DoWork()
	{
		Debug.Log($"({param1}, {param2})");
	}
}
