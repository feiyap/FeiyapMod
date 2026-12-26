using System;
using System.Collections;
using UnityEngine;

public class HS_CameraShaker : MonoBehaviour
{
	public Transform cameraObject;

	public float amplitude;

	public float frequency;

	public float duration;

	public float timeRemaining;

	private Vector3 noiseOffset;

	private Vector3 noise;

	private AnimationCurve smoothCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, (float)Math.PI * 4f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f));

	private void Start()
	{
		float max = 32f;
		noiseOffset.x = UnityEngine.Random.Range(0f, max);
		noiseOffset.y = UnityEngine.Random.Range(0f, max);
		noiseOffset.z = UnityEngine.Random.Range(0f, max);
	}

	public IEnumerator Shake(float amp, float freq, float dur, float wait)
	{
		yield return new WaitForSeconds(wait);
		float max = 32f;
		noiseOffset.x = UnityEngine.Random.Range(0f, max);
		noiseOffset.y = UnityEngine.Random.Range(0f, max);
		noiseOffset.z = UnityEngine.Random.Range(0f, max);
		amplitude = amp;
		frequency = freq;
		duration = dur;
		timeRemaining += dur;
		if (timeRemaining > dur)
		{
			timeRemaining = dur;
		}
	}

	private void Update()
	{
		if (!(timeRemaining <= 0f))
		{
			float deltaTime = Time.deltaTime;
			timeRemaining -= deltaTime;
			float num = deltaTime * frequency;
			noiseOffset.x += num;
			noiseOffset.y += num;
			noiseOffset.z += num;
			noise.x = Mathf.PerlinNoise(noiseOffset.x, 0f);
			noise.y = Mathf.PerlinNoise(noiseOffset.y, 1f);
			noise.z = Mathf.PerlinNoise(noiseOffset.z, 2f);
			noise -= Vector3.one * 0.5f;
			noise *= amplitude;
			float time = 1f - timeRemaining / duration;
			noise *= smoothCurve.Evaluate(time);
		}
	}

	private void LateUpdate()
	{
		if (!(timeRemaining <= 0f))
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			zero += noise;
			zero2 += noise;
			cameraObject.transform.localPosition = zero;
			cameraObject.transform.localEulerAngles = zero2;
		}
	}
}
