using System;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
public class AbstractMassiveCloudsEffectSettings : PostProcessEffectSettings
{
	public override bool IsEnabledAndSupported(PostProcessRenderContext context)
	{
		return enabled.value;
	}
}
