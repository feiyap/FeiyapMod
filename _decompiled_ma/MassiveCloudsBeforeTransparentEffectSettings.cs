using System;
using Mewlist;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(MassiveCloudsBeforeTransparentEffectRenderer), PostProcessEvent.BeforeTransparent, "Mewlist/MassiveCloudsBeforeTransparent", true)]
public sealed class MassiveCloudsBeforeTransparentEffectSettings : AbstractMassiveCloudsEffectSettings
{
}
