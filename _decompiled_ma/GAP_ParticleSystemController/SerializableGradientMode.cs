using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableGradientMode
{
	public string mode;

	public SerializableGradientMode(GradientMode gradientMode)
	{
		mode = gradientMode.ToString();
	}

	public GradientMode GetGradientMode()
	{
		GradientMode result = GradientMode.Blend;
		string text = mode;
		if (!(text == "Blend"))
		{
			if (text == "Fixed")
			{
				result = GradientMode.Fixed;
			}
		}
		else
		{
			result = GradientMode.Blend;
		}
		return result;
	}
}
