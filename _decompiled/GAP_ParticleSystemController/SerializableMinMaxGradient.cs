using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableMinMaxGradient
{
	public SerializableColor color;

	public SerializableColor colorMax;

	public SerializableColor colorMin;

	public SerializableAlphaKeys gradientAlphaKeys;

	public SerializableColorKeys gradientColorKeys;

	public SerializableAlphaKeys gradientMaxAlphaKeys;

	public SerializableColorKeys gradientMaxColorKeys;

	public SerializableAlphaKeys gradientMinAlphaKeys;

	public SerializableColorKeys gradientMinColorKeys;

	public SerializablePSGradientMode gradientMode;

	public SerializableMinMaxGradient(ParticleSystem.MinMaxGradient minMaxGradient)
	{
		gradientMode = new SerializablePSGradientMode(minMaxGradient.mode);
		if (minMaxGradient.mode == ParticleSystemGradientMode.Color)
		{
			color = new SerializableColor(minMaxGradient.color);
		}
		if (minMaxGradient.mode == ParticleSystemGradientMode.TwoColors)
		{
			colorMax = new SerializableColor(minMaxGradient.colorMax);
			colorMin = new SerializableColor(minMaxGradient.colorMin);
		}
		if (minMaxGradient.mode == ParticleSystemGradientMode.Gradient)
		{
			gradientAlphaKeys = new SerializableAlphaKeys(minMaxGradient.gradient.alphaKeys);
			gradientColorKeys = new SerializableColorKeys(minMaxGradient.gradient.colorKeys);
		}
		if (minMaxGradient.mode == ParticleSystemGradientMode.TwoGradients)
		{
			gradientMaxAlphaKeys = new SerializableAlphaKeys(minMaxGradient.gradientMax.alphaKeys);
			gradientMaxColorKeys = new SerializableColorKeys(minMaxGradient.gradientMax.colorKeys);
			gradientMinAlphaKeys = new SerializableAlphaKeys(minMaxGradient.gradientMin.alphaKeys);
			gradientMinColorKeys = new SerializableColorKeys(minMaxGradient.gradientMin.colorKeys);
		}
	}

	public ParticleSystem.MinMaxGradient GetMinMaxGradient()
	{
		ParticleSystem.MinMaxGradient result = default(ParticleSystem.MinMaxGradient);
		if (gradientMode.GetGradientMode() == ParticleSystemGradientMode.Color)
		{
			_ = result.color;
			result.color = color.GetColor();
		}
		if (gradientMode.GetGradientMode() == ParticleSystemGradientMode.TwoColors)
		{
			_ = result.colorMax;
			result.colorMax = colorMax.GetColor();
			_ = result.colorMin;
			result.colorMin = colorMin.GetColor();
		}
		if (gradientMode.GetGradientMode() == ParticleSystemGradientMode.Gradient)
		{
			if (result.gradient == null)
			{
				result.gradient = new Gradient();
			}
			result.gradient.alphaKeys = gradientAlphaKeys.GetAlphaKeys();
			result.gradient.colorKeys = gradientColorKeys.GetColorKeys();
		}
		if (gradientMode.GetGradientMode() == ParticleSystemGradientMode.TwoGradients)
		{
			if (result.gradientMax == null)
			{
				result.gradientMax = new Gradient();
			}
			result.gradientMax.alphaKeys = gradientMaxAlphaKeys.GetAlphaKeys();
			result.gradientMax.colorKeys = gradientMaxColorKeys.GetColorKeys();
			if (result.gradientMin == null)
			{
				result.gradientMin = new Gradient();
			}
			result.gradientMin.alphaKeys = gradientMinAlphaKeys.GetAlphaKeys();
			result.gradientMin.colorKeys = gradientMinColorKeys.GetColorKeys();
		}
		result.mode = gradientMode.GetGradientMode();
		return result;
	}
}
