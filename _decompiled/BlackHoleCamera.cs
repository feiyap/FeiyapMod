using System;
using UnityEngine;

public class BlackHoleCamera : AutoBehaviour
{
	public Transform BlackHoleTransform;

	public bool EinsteinRadiusCompliance;

	public float Radius;

	private Camera blackHoleCamera;

	private Camera newCamera;

	private BlackHoleRenderer blackHoleRenderer;

	private float farClip;

	private void Awake()
	{
		newCamera = GetComponent<Camera>();
		farClip = newCamera.farClipPlane;
		GameObject gameObject = new GameObject("BHC");
		Transform obj = gameObject.transform;
		obj.SetParent(base.transform);
		obj.localPosition = Vector3.zero;
		obj.localRotation = Quaternion.identity;
		obj.localScale = Vector3.one;
		blackHoleCamera = gameObject.AddComponent<Camera>();
		blackHoleCamera.CopyFrom(newCamera);
		blackHoleCamera.renderingPath = RenderingPath.Forward;
		blackHoleCamera.depth = -10f;
		blackHoleCamera.clearFlags = CameraClearFlags.Skybox;
		newCamera.clearFlags = CameraClearFlags.Depth;
		newCamera.renderingPath = RenderingPath.Forward;
		blackHoleRenderer = gameObject.AddComponent<BlackHoleRenderer>();
		blackHoleRenderer.BH = BlackHoleTransform;
		blackHoleRenderer.EinsteinRadiusCompliance = EinsteinRadiusCompliance;
		blackHoleRenderer.ratio = Screen.height / Screen.width;
		blackHoleRenderer.radius = Radius;
	}

	private void Update()
	{
		blackHoleRenderer.radius = Radius;
		blackHoleRenderer.ratio = (float)Screen.height / (float)Screen.width;
		blackHoleCamera.fieldOfView = newCamera.fieldOfView;
		float num = Mathf.Abs(Vector3.Distance(BlackHoleTransform.position, base.transform.position) * Mathf.Cos((float)Math.PI / 180f * Vector3.Angle(base.transform.forward, base.transform.position - BlackHoleTransform.position)));
		blackHoleCamera.nearClipPlane = num;
		blackHoleCamera.farClipPlane = farClip;
		newCamera.farClipPlane = num;
	}
}
