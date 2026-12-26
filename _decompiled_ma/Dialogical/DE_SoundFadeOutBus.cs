using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_SoundFadeOutBus : DialogueEvent
{
	[SerializeField]
	public string SoundName;

	[SerializeField]
	public int FadeTime;

	[SerializeField]
	public int TargetVolum;

	public override string returnName()
	{
		return "사운드 버스 페이드 : " + SoundName;
	}

	public override IEnumerator EventOn()
	{
		MasterAudio.FadeBusToVolume(SoundName, TargetVolum, FadeTime);
		return base.EventOn();
	}
}
