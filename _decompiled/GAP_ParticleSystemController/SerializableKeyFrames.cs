using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableKeyFrames
{
	public float inTangent;

	public float outTangent;

	public int tangentMode;

	public float time;

	public float value;

	public SerializableKeyFrames(Keyframe keyFrame)
	{
		inTangent = keyFrame.inTangent;
		outTangent = keyFrame.outTangent;
		tangentMode = keyFrame.tangentMode;
		time = keyFrame.time;
		value = keyFrame.value;
	}

	public Keyframe GetKeyFrames()
	{
		return new Keyframe
		{
			inTangent = inTangent,
			outTangent = outTangent,
			tangentMode = tangentMode,
			time = time,
			value = value
		};
	}
}
