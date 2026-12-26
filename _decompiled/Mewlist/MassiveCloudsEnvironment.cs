using System;
using UnityEngine;

namespace Mewlist;

public class MassiveCloudsEnvironment : MonoBehaviour
{
	[SerializeField]
	private Camera referenceCamera;

	[SerializeField]
	private Transform rotRoot;

	[SerializeField]
	private Light directionalLight;

	public void ChangeTime(float t)
	{
		Quaternion quaternion = Quaternion.AngleAxis(-90f, Vector3.up);
		Quaternion quaternion2 = Quaternion.AngleAxis(t / 24f * 360f - 90f, Vector3.forward);
		Quaternion quaternion3 = Quaternion.AngleAxis(24f, Vector3.left);
		rotRoot.rotation = quaternion3 * quaternion2 * quaternion;
		directionalLight.color = GenerateSunColor(t / 24f);
		UpdateFogColor();
		DynamicGI.UpdateEnvironment();
	}

	private void UpdateFogColor()
	{
		Color.RGBToHSV(directionalLight.color, out var H, out var S, out var V);
		RenderSettings.fogColor = Color.HSVToRGB(H, S / 5f, V * 0.6f);
	}

	private void LateUpdate()
	{
		base.transform.position = referenceCamera.transform.position;
	}

	private static Color GenerateSunColor(float t)
	{
		float num = NormalDistribution(t * 5f - 2.5f) / 0.4f;
		float t2 = Mathf.Lerp(1f, 0f, (num - 0.3f) / 0.099999994f);
		float t3 = Mathf.Lerp(0f, 1f, (num - 0.4f) / 0.35f);
		return Color.Lerp(Color.Lerp(new Color(0.9f, 0.5f, 0.5f), new Color(0.85f, 0.9f, 1f), t3), new Color(0.04f, 0.04f, 0.2f), t2);
	}

	private static float NormalDistribution(float t)
	{
		return 1f / Mathf.Pow((float)Math.PI * 2f, 0.5f) * Mathf.Exp((0f - t) * t / 2f);
	}
}
