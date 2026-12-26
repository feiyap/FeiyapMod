using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_SoundPlay : DialogueEvent
{
	[SerializeField]
	public string SoundName;

	public override string returnName()
	{
		return "사운드 재생 : " + SoundName;
	}

	public override IEnumerator EventOn()
	{
		MasterAudio.SetBusVolumeByName("BGM", 1f);
		MasterAudio.SetBusVolumeByName("StoryBGM", 1f);
		MasterAudio.PlaySound(SoundName);
		return base.EventOn();
	}
}
