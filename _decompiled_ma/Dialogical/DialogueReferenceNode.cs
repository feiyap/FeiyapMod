using System;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueReferenceNode : InstantiableNode
{
	[SerializeField]
	public InstantiableNode target;
}
