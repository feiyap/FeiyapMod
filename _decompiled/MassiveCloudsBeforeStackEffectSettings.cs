using System;
using Mewlist;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(MassiveCloudsBeforeStackEffectRenderer), PostProcessEvent.BeforeStack, "Mewlist/MassiveCloudsBeforeStack", true)]
public sealed class MassiveCloudsBeforeStackEffectSettings : AbstractMassiveCloudsEffectSettings
{
}
