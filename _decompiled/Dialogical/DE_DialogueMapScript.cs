using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_DialogueMapScript : DialogueEvent
{
	[SerializeField]
	public string Script;

	public override string returnName()
	{
		return "맵 함수 호출 : " + Script;
	}

	public override IEnumerator EventOn()
	{
		DialogueSceneMain.Inst.MainMap.BroadcastMessage(Script, SendMessageOptions.DontRequireReceiver);
		yield return null;
	}
}
