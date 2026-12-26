using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_CodeEvent : DialogueEvent
{
	[SerializeField]
	public int EventCodeNum;

	public override string returnName()
	{
		return "코드 이벤트 : " + EventCodeNum;
	}

	public override IEnumerator EventOn()
	{
		if (Dialogue.Instance.DialogueEvent.Count > EventCodeNum)
		{
			Dialogue.Instance.DialogueEvent[EventCodeNum].Invoke();
		}
		yield return null;
	}
}
