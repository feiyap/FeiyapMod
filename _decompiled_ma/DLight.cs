using LOS;
using UnityEngine;

[ExecuteInEditMode]
public class DLight : MonoBehaviour
{
	public Color LightColor;

	public float Radius;

	private Color SaveColor;

	private Vector3 CV;

	private float CF;

	public float smoothtime = 0.05f;

	private ObjectSort Sort;

	public bool InstasceDraw;

	public bool PlayerLight;

	public bool LightOn = true;

	private bool BeforeOn;

	public MeshRenderer[] lights;

	private void Start()
	{
		if (base.transform.GetComponentInParent<ObjectSort>() != null)
		{
			Sort = base.transform.parent.GetComponentInParent<ObjectSort>();
		}
		LOSRadialLight[] componentsInChildren = GetComponentsInChildren<LOSRadialLight>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].PlayerLight();
		}
	}

	public void OnEnable()
	{
	}

	private void Update()
	{
		LOSRadialLight[] componentsInChildren;
		if (!Application.isEditor || Application.isPlaying)
		{
			if (LightOn && !LightColor.Equals(SaveColor))
			{
				Vector3 vector = Vector3.SmoothDamp(Misc.ColorToVector3(SaveColor), Misc.ColorToVector3(LightColor), ref CV, smoothtime);
				float a = Mathf.SmoothDamp(SaveColor.a, LightColor.a, ref CF, smoothtime);
				SaveColor.r = vector.x;
				SaveColor.g = vector.y;
				SaveColor.b = vector.z;
				SaveColor.a = a;
			}
			if (!LightOn && SaveColor.a != 0f)
			{
				float a = Mathf.SmoothDamp(SaveColor.a, 0f, ref CF, smoothtime);
				SaveColor.a = a;
			}
			if (LightOn)
			{
				MeshRenderer[] array = lights;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = true;
				}
			}
			componentsInChildren = GetComponentsInChildren<LOSRadialLight>();
			foreach (LOSRadialLight lOSRadialLight in componentsInChildren)
			{
				if (InstasceDraw)
				{
					if (!lOSRadialLight.isStatic)
					{
						lOSRadialLight.Draw = true;
					}
				}
				else if (BeforeOn != LightOn)
				{
					lOSRadialLight.Draw = true;
				}
				else
				{
					lOSRadialLight.Draw = false;
				}
				if (lOSRadialLight.gameObject.layer == 12 && PlayerLight)
				{
					lOSRadialLight.color = Color.white;
				}
				else
				{
					lOSRadialLight.color = SaveColor;
				}
				lOSRadialLight.radius = Radius;
				if (Sort != null)
				{
					lOSRadialLight.orderInLayer = Sort.Order;
				}
			}
			BeforeOn = LightOn;
			return;
		}
		componentsInChildren = GetComponentsInChildren<LOSRadialLight>();
		foreach (LOSRadialLight lOSRadialLight2 in componentsInChildren)
		{
			if (lOSRadialLight2.gameObject.layer == 12)
			{
				lOSRadialLight2.color = Color.white;
			}
			else
			{
				lOSRadialLight2.color = LightColor;
			}
			lOSRadialLight2.radius = Radius;
		}
	}
}
