using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueEvent : ScriptableObject
{
	public virtual string returnName()
	{
		return "Null";
	}

	public virtual void Click(DialogueNode MainNode)
	{
	}

	public virtual IEnumerator EventOn()
	{
		yield return null;
	}
}
