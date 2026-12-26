using UnityEngine;

[ExecuteInEditMode]
public class BlackHoleRenderer : AutoBehaviour
{
	[HideInInspector]
	public float ratio = 0.7f;

	[HideInInspector]
	public float radius = 0.5f;

	[HideInInspector]
	public bool EinsteinRadiusCompliance;

	[HideInInspector]
	public Transform BH;

	private Shader shader;

	private int outOfScreen;

	private Material _material;

	protected Material material
	{
		get
		{
			if (_material == null)
			{
				_material = new Material(shader);
				_material.hideFlags = HideFlags.HideAndDontSave;
			}
			return _material;
		}
	}

	protected virtual void OnDisable()
	{
		if ((bool)_material)
		{
			Object.DestroyImmediate(_material);
		}
	}

	private void Start()
	{
		shader = Resources.Load<Shader>("BlackHoleDistortion");
		material.SetInt("_EinsteinR", EinsteinRadiusCompliance ? 1 : 0);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if ((bool)shader && (bool)material && BH != null)
		{
			Camera current = Camera.current;
			Vector3 vector = current.WorldToScreenPoint(BH.position);
			Vector2 vector2 = new Vector2(vector.x / (float)current.pixelWidth, vector.y / (float)current.pixelHeight);
			Vector3 vector3 = BH.position - current.transform.position;
			float t = Mathf.Clamp01(Remap(Vector3.Angle(vector3, current.transform.forward), current.fieldOfView - current.fieldOfView / 3f, 0f, current.fieldOfView + current.fieldOfView / 3f, 1f));
			material.SetVector("_Position", new Vector2(vector2.x, 1f - vector2.y));
			material.SetFloat("_Ratio", ratio);
			material.SetFloat("_Rad", Mathf.Lerp(radius, 0f, t));
			material.SetFloat("_Distance", Vector3.Distance(BH.position, base.transform.position));
			Graphics.Blit(source, destination, material);
		}
	}

	private float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (from2 - from1) * (to2 - to1) + to1;
	}
}
