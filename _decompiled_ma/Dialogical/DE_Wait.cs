using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_Wait : DialogueEvent
{
	[SerializeField]
	public float WaitTime;

	public override string returnName()
	{
		return "대기 : " + WaitTime;
	}

	public override IEnumerator EventOn()
	{
		yield return new WaitForSecondsRealtime(WaitTime);
	}
}
