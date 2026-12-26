using System;
using System.Collections;

namespace Dialogical;

[Serializable]
public class DE_StandingFlash : DialogueEvent
{
	public override string returnName()
	{
		return "스탠딩 반짝임";
	}

	public override IEnumerator EventOn()
	{
		DialogueSceneMain.Inst.NowCloseStandingObject.MainAni.Play("Standing_Flash", -1, 0f);
		yield return null;
	}
}
