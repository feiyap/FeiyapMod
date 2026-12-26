using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_SoundFadeOut : DialogueEvent
{
	[SerializeField]
	public string SoundName;

	[SerializeField]
	public int FadeTime;

	public override string returnName()
	{
		return "사운드 페이드 아웃 : " + SoundName;
	}

	public override IEnumerator EventOn()
	{
		MasterAudio.FadeOutAllOfSound(SoundName, FadeTime);
		return base.EventOn();
	}
}
