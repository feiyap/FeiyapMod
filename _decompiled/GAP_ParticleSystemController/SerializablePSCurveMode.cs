using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializablePSCurveMode
{
	public string mode;

	public SerializablePSCurveMode(ParticleSystemCurveMode psCurveMode)
	{
		mode = psCurveMode.ToString();
	}

	public ParticleSystemCurveMode GetCurveMode()
	{
		ParticleSystemCurveMode result = ParticleSystemCurveMode.Constant;
		switch (mode)
		{
		case "Constant":
			result = ParticleSystemCurveMode.Constant;
			break;
		case "Curve":
			result = ParticleSystemCurveMode.Curve;
			break;
		case "TwoConstants":
			result = ParticleSystemCurveMode.TwoConstants;
			break;
		case "TwoCurves":
			result = ParticleSystemCurveMode.TwoCurves;
			break;
		}
		return result;
	}
}
