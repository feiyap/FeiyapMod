using System.Collections.Generic;
using UnityEngine;

public class ForceFieldController : MonoBehaviour
{
	public enum FFstate
	{
		SingleSpheres,
		MultipleSpheres
	}

	public FFstate forceFieldMode;

	public int affectorCount = 20;

	[Range(-2f, 2f)]
	public float openCloseProgress = 2f;

	public bool openAutoAnimation = true;

	public float openSpeed = 0.6f;

	public AnimationCurve openCurve;

	public Material[] materialLayers;

	public bool procedrualGradientEnabled = true;

	public bool procedrualGradientUpdate = true;

	public Gradient procedrualGradientRamp;

	public Color procedrualRampColorTint = Color.white;

	public ParticleSystem controlParticleSystem;

	public GameObject getRenderersInChildren;

	public Renderer[] getRenderersCustom;

	private Renderer[] renderers;

	private Texture2D rampTexture;

	private Vector4[] spherePositions;

	private float[] sphereSizes;

	private int numberOfSpheres;

	private int numberOfSpheresOld;

	private ParticleSystem.Particle[] controlParticles;

	private Vector4[] controlParticlesPositions;

	private float[] controlParticlesSizes;

	private List<Material> rendererMaterials = new List<Material>();

	private ParticleSystem.MainModule psmain;

	private float openCloseValue;

	private float openCloseCurve;

	private void Start()
	{
		psmain = controlParticleSystem.main;
		GetRenderers();
		GetNumberOfSpheres();
		GetSphereArrays();
		ApplyMaterials();
		if (procedrualGradientEnabled)
		{
			UpdateRampTexture();
		}
	}

	private void OnEnable()
	{
		psmain = controlParticleSystem.main;
		GetRenderers();
		GetNumberOfSpheres();
		GetSphereArrays();
		controlParticles = new ParticleSystem.Particle[affectorCount];
		controlParticlesPositions = new Vector4[affectorCount];
		controlParticlesSizes = new float[affectorCount];
		psmain.maxParticles = affectorCount;
		controlParticleSystem.GetParticles(controlParticles);
		for (int i = 0; i < affectorCount; i++)
		{
			controlParticlesPositions[i] = controlParticles[i].position;
			controlParticlesSizes[i] = controlParticles[i].GetCurrentSize(controlParticleSystem) * controlParticleSystem.transform.lossyScale.x;
		}
		OpenCloseProgress();
		UpdateHitWaves();
	}

	private void Update()
	{
		GetNumberOfSpheres();
		if (numberOfSpheres != numberOfSpheresOld)
		{
			GetRenderers();
			ApplyMaterials();
		}
		numberOfSpheresOld = numberOfSpheres;
		GetSphereArrays();
		if (procedrualGradientEnabled && procedrualGradientUpdate)
		{
			UpdateRampTexture();
		}
		controlParticles = new ParticleSystem.Particle[affectorCount];
		controlParticlesPositions = new Vector4[affectorCount];
		controlParticlesSizes = new float[affectorCount];
		psmain.maxParticles = affectorCount;
		controlParticleSystem.GetParticles(controlParticles);
		for (int i = 0; i < affectorCount; i++)
		{
			controlParticlesPositions[i] = controlParticles[i].position;
			controlParticlesSizes[i] = controlParticles[i].GetCurrentSize(controlParticleSystem) * controlParticleSystem.transform.lossyScale.x;
		}
		UpdateHitWaves();
		if (openAutoAnimation)
		{
			OpenCloseProgress();
		}
	}

	private void GetNumberOfSpheres()
	{
		if (getRenderersCustom.Length != 0)
		{
			numberOfSpheres = getRenderersCustom.Length;
		}
		else
		{
			numberOfSpheres = getRenderersInChildren.transform.childCount;
		}
	}

	private void GetSphereArrays()
	{
		spherePositions = new Vector4[numberOfSpheres];
		sphereSizes = new float[numberOfSpheres];
		for (int i = 0; i < numberOfSpheres; i++)
		{
			spherePositions[i] = renderers[i].gameObject.transform.position;
			sphereSizes[i] = renderers[i].gameObject.transform.lossyScale.x;
		}
	}

	private void OpenCloseProgress()
	{
		if (openCloseValue < 1f)
		{
			openCloseValue += Time.deltaTime * openSpeed;
		}
		else
		{
			openCloseValue = 1f;
		}
		openCloseCurve = openCurve.Evaluate(openCloseValue);
		openCloseProgress = openCloseCurve;
	}

	public void SetOpenCloseValue(float val)
	{
		if (openAutoAnimation)
		{
			openCloseValue = val;
		}
	}

	private Texture2D GenerateTextureFromGradient(Gradient grad)
	{
		float num = 256f;
		float num2 = 1f;
		Texture2D texture2D = new Texture2D((int)num, (int)num2);
		for (int i = 0; (float)i < num; i++)
		{
			for (int j = 0; (float)j < num2; j++)
			{
				Color color = grad.Evaluate(0f + (float)i / num);
				texture2D.SetPixel(i, j, color);
			}
		}
		texture2D.wrapMode = TextureWrapMode.Clamp;
		texture2D.Apply();
		return texture2D;
	}

	public void ApplyMaterials()
	{
		for (int i = 0; i < materialLayers.Length; i++)
		{
			materialLayers[i] = new Material(materialLayers[i]);
		}
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			rendererMaterials.Clear();
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				bool flag = false;
				for (int l = 0; l < materialLayers.Length; l++)
				{
					if (materialLayers[l].name == material.name)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					rendererMaterials.Add(material);
				}
			}
			sharedMaterials = materialLayers;
			foreach (Material item in sharedMaterials)
			{
				rendererMaterials.Add(item);
			}
			renderer.materials = rendererMaterials.ToArray();
		}
	}

	public void UpdateRampTexture()
	{
		rampTexture = GenerateTextureFromGradient(procedrualGradientRamp);
		GetRenderers();
		Renderer[] array = renderers;
		for (int i = 0; i < array.Length; i++)
		{
			_ = array[i];
			Material[] array2 = materialLayers;
			foreach (Material obj in array2)
			{
				obj.SetTexture("_Ramp", rampTexture);
				obj.SetColor("_RampColorTint", procedrualRampColorTint);
			}
		}
	}

	public void GetRenderers()
	{
		if (getRenderersCustom.Length != 0)
		{
			renderers = getRenderersCustom;
		}
		else
		{
			renderers = getRenderersInChildren.GetComponentsInChildren<Renderer>();
		}
	}

	public void UpdateHitWaves()
	{
		Renderer[] array = renderers;
		for (int i = 0; i < array.Length; i++)
		{
			_ = array[i];
			switch (forceFieldMode)
			{
			case FFstate.SingleSpheres:
			{
				Material[] array2 = materialLayers;
				foreach (Material obj2 in array2)
				{
					obj2.SetVectorArray("_ControlParticlePosition", controlParticlesPositions);
					obj2.SetFloatArray("_ControlParticleSize", controlParticlesSizes);
					obj2.SetInt("_AffectorCount", affectorCount);
					obj2.SetFloat("_PSLossyScale", controlParticleSystem.transform.lossyScale.x);
					obj2.SetFloat("_MaskAppearProgress", openCloseProgress);
				}
				break;
			}
			case FFstate.MultipleSpheres:
			{
				Material[] array2 = materialLayers;
				foreach (Material obj in array2)
				{
					obj.SetVectorArray("_ControlParticlePosition", controlParticlesPositions);
					obj.SetFloatArray("_ControlParticleSize", controlParticlesSizes);
					obj.SetInt("_AffectorCount", affectorCount);
					obj.SetFloat("_PSLossyScale", controlParticleSystem.transform.lossyScale.x);
					obj.SetFloat("_MaskAppearProgress", openCloseProgress);
					obj.SetVectorArray("_FFSpherePositions", spherePositions);
					obj.SetFloatArray("_FFSphereSizes", sphereSizes);
					obj.SetFloat("_FFSphereCount", numberOfSpheres);
				}
				break;
			}
			}
		}
	}
}
