using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableWrapMode
{
	public string mode;

	public SerializableWrapMode(WrapMode wrapMode)
	{
		mode = wrapMode.ToString();
	}

	public WrapMode GetWrapMode()
	{
		WrapMode result = WrapMode.Default;
		switch (mode)
		{
		case "Clamp":
			result = WrapMode.Once;
			break;
		case "ClampForever":
			result = WrapMode.ClampForever;
			break;
		case "Default":
			result = WrapMode.Default;
			break;
		case "Loop":
			result = WrapMode.Loop;
			break;
		case "Once":
			result = WrapMode.Once;
			break;
		case "PingPong":
			result = WrapMode.PingPong;
			break;
		}
		return result;
	}
}
