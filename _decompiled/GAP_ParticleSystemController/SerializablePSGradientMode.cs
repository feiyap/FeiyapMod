using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializablePSGradientMode
{
	public string mode;

	public SerializablePSGradientMode(ParticleSystemGradientMode psGradientMode)
	{
		mode = psGradientMode.ToString();
	}

	public ParticleSystemGradientMode GetGradientMode()
	{
		ParticleSystemGradientMode result = ParticleSystemGradientMode.Color;
		switch (mode)
		{
		case "Color":
			result = ParticleSystemGradientMode.Color;
			break;
		case "Gradient":
			result = ParticleSystemGradientMode.Gradient;
			break;
		case "RandomColor":
			result = ParticleSystemGradientMode.RandomColor;
			break;
		case "TwoColors":
			result = ParticleSystemGradientMode.TwoColors;
			break;
		case "TwoGradients":
			result = ParticleSystemGradientMode.TwoGradients;
			break;
		}
		return result;
	}
}
