using System;

namespace GAP_ParticleSystemController;

[Serializable]
public class ParticleSystemOriginalSettings
{
	public SerializableMinMaxGradient _startColor;

	public SerializableMinMaxGradient _colorOverLifetimeC;

	public SerializableMinMaxCurve _startSize;

	public SerializableMinMaxCurve _startSizeX;

	public SerializableMinMaxCurve _startSizeY;

	public SerializableMinMaxCurve _startSizeZ;

	public SerializableMinMaxCurve _startSpeed;

	public SerializableMinMaxCurve _startDelay;

	public SerializableMinMaxCurve _startLifetime;

	public SerializableMinMaxCurve _velocityOverLifetimeX;

	public SerializableMinMaxCurve _velocityOverLifetimeY;

	public SerializableMinMaxCurve _velocityOverLifetimeZ;

	public SerializableVector3 _localPosition;

	public SerializableGradient _trailGradient;

	public float _duration;

	public float _shapeRadius;

	public float _trailWidthMultiplier;

	public float _trailTime;

	public bool _active;

	public bool _loop;

	public bool _prewarm;
}
