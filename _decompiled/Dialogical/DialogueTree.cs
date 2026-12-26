using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueTree : ScriptableObject
{
	public delegate void OnCompleteRectChangeDelegate();

	[SerializeField]
	private long _guid = Helpers.GetRandomLong();

	[SerializeField]
	public List<BaseNode> nodes = new List<BaseNode>();

	[SerializeField]
	public List<InstantiableNode> nodesToDelete = new List<InstantiableNode>();

	[SerializeField]
	public int currentLanguageIndex;

	[SerializeField]
	public List<int> languageKeys = new List<int>();

	[SerializeField]
	public Rect completeRectOriginal;

	public OnCompleteRectChangeDelegate OnCompleteRectChange;

	public long guid => _guid;
}
