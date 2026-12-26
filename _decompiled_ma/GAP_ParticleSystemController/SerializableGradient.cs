using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableGradient
{
	public SerializableAlphaKeys gradientAlphaKeys;

	public SerializableColorKeys gradientColorKeys;

	public SerializableGradientMode gradientMode;

	public SerializableGradient(Gradient gradient)
	{
		gradientMode = new SerializableGradientMode(gradient.mode);
		gradientAlphaKeys = new SerializableAlphaKeys(gradient.alphaKeys);
		gradientColorKeys = new SerializableColorKeys(gradient.colorKeys);
	}

	public Gradient GetGradient()
	{
		return new Gradient
		{
			alphaKeys = gradientAlphaKeys.GetAlphaKeys(),
			colorKeys = gradientColorKeys.GetColorKeys(),
			mode = gradientMode.GetGradientMode()
		};
	}
}
