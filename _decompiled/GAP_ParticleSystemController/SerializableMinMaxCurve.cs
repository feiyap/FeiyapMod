using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableMinMaxCurve
{
	public float constant;

	public float constantMax;

	public float constantMin;

	public SerializableAnimationCurve curve;

	public SerializableAnimationCurve curveMax;

	public SerializableAnimationCurve curveMin;

	public float curveMultiplier;

	public SerializablePSCurveMode curveMode;

	public SerializableMinMaxCurve(ParticleSystem.MinMaxCurve minMaxCurve)
	{
		curveMode = new SerializablePSCurveMode(minMaxCurve.mode);
		if (minMaxCurve.mode == ParticleSystemCurveMode.Constant)
		{
			constant = minMaxCurve.constant;
		}
		if (minMaxCurve.mode == ParticleSystemCurveMode.Curve)
		{
			curve = new SerializableAnimationCurve(minMaxCurve.curve);
		}
		if (minMaxCurve.mode == ParticleSystemCurveMode.TwoConstants)
		{
			constantMax = minMaxCurve.constantMax;
			constantMin = minMaxCurve.constantMin;
		}
		if (minMaxCurve.mode == ParticleSystemCurveMode.TwoCurves)
		{
			curveMax = new SerializableAnimationCurve(minMaxCurve.curveMax);
			curveMin = new SerializableAnimationCurve(minMaxCurve.curve);
		}
		curveMultiplier = minMaxCurve.curveMultiplier;
	}

	public ParticleSystem.MinMaxCurve GetMinMaxCurve()
	{
		ParticleSystem.MinMaxCurve result = default(ParticleSystem.MinMaxCurve);
		if (curveMode.GetCurveMode() == ParticleSystemCurveMode.Constant)
		{
			result.constant = constant;
		}
		if (curveMode.GetCurveMode() == ParticleSystemCurveMode.TwoConstants)
		{
			result.constantMax = constantMax;
			result.constantMin = constantMin;
		}
		if (curveMode.GetCurveMode() == ParticleSystemCurveMode.Curve)
		{
			if (result.curve == null)
			{
				result.curve = new AnimationCurve();
			}
			result.curve = curve.GetAnimationCurve();
		}
		if (curveMode.GetCurveMode() == ParticleSystemCurveMode.TwoCurves)
		{
			if (result.curveMax == null)
			{
				result.curveMax = new AnimationCurve();
			}
			result.curveMax = curveMax.GetAnimationCurve();
			if (result.curveMin == null)
			{
				result.curveMin = new AnimationCurve();
			}
			result.curveMin = curveMin.GetAnimationCurve();
		}
		result.curveMultiplier = curveMultiplier;
		result.mode = curveMode.GetCurveMode();
		return result;
	}
}
