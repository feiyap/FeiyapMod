using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableAnimationCurve
{
	public SerializableKeyFrames[] keys;

	public SerializableWrapMode postWrapMode;

	public SerializableWrapMode preWrapMode;

	public SerializableAnimationCurve(AnimationCurve animCurve)
	{
		SerializableKeyFrames[] array = new SerializableKeyFrames[animCurve.keys.Length];
		for (int i = 0; i < animCurve.length; i++)
		{
			array[i] = new SerializableKeyFrames(animCurve.keys[i]);
		}
		keys = array;
		postWrapMode = new SerializableWrapMode(animCurve.postWrapMode);
		preWrapMode = new SerializableWrapMode(animCurve.preWrapMode);
	}

	public AnimationCurve GetAnimationCurve()
	{
		AnimationCurve animationCurve = new AnimationCurve();
		animationCurve.keys = new Keyframe[keys.Length];
		for (int i = 0; i < keys.Length; i++)
		{
			animationCurve.keys[i] = keys[i].GetKeyFrames();
		}
		animationCurve.postWrapMode = postWrapMode.GetWrapMode();
		animationCurve.preWrapMode = preWrapMode.GetWrapMode();
		return animationCurve;
	}
}
