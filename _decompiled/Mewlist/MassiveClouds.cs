using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mewlist;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class MassiveClouds : MonoBehaviour
{
	public enum ColorMode
	{
		Constant,
		FogColor,
		Ambient
	}

	public enum LightSourceMode
	{
		Auto,
		Manual
	}

	public enum AmbientMode
	{
		Auto,
		Manual
	}

	private class DistanceComparer : IComparer<int>
	{
		private readonly MassiveClouds massiveClouds;

		public DistanceComparer(MassiveClouds massiveClouds)
		{
			this.massiveClouds = massiveClouds;
		}

		public int Compare(int lhs, int rhs)
		{
			List<MassiveCloudsProfile> profiles = massiveClouds.profiles;
			List<MassiveCloudsParameter> parameters = massiveClouds.parameters;
			float num = ((profiles[lhs] == null) ? float.MaxValue : Distance(parameters[lhs]));
			float num2 = ((profiles[rhs] == null) ? float.MaxValue : Distance(parameters[rhs]));
			if (num == num2)
			{
				return 0;
			}
			if (!(num < num2))
			{
				return -1;
			}
			return 1;
		}

		private float Distance(MassiveCloudsParameter parameter)
		{
			Vector3 position = massiveClouds.TargetCamera.transform.position;
			if (parameter.Horizontal)
			{
				if (parameter.RelativeHeight)
				{
					return parameter.FromHeight;
				}
				return Mathf.Min(Mathf.Abs(position.y - parameter.FromHeight), Mathf.Abs(position.y - parameter.ToHeight));
			}
			return parameter.FromDistance;
		}
	}

	[SerializeField]
	private List<MassiveCloudsProfile> profiles;

	[Range(0.0625f, 1f)]
	[SerializeField]
	private float resolution = 0.5f;

	[Range(0.0625f, 1f)]
	[SerializeField]
	public float volumetricShadowResolution = 0.5f;

	[SerializeField]
	private bool lerp;

	[Range(0f, 5f)]
	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private bool save;

	[SerializeField]
	private ColorMode fogColorMode = ColorMode.Ambient;

	[SerializeField]
	private Color fogColor = new Color32(200, 200, 230, byte.MaxValue);

	[SerializeField]
	private float fogLuminanceFix;

	[SerializeField]
	private ColorMode shadowColorMode = ColorMode.Ambient;

	[SerializeField]
	private Color shadowColor = new Color32(200, 200, 230, byte.MaxValue);

	[SerializeField]
	private ColorMode cloudColorMode = ColorMode.Ambient;

	[SerializeField]
	private Color cloudColor = new Color32(200, 200, 230, byte.MaxValue);

	[SerializeField]
	private float cloudLuminanceFix;

	[SerializeField]
	private LightSourceMode sunMode;

	[SerializeField]
	private Light sunReference;

	[SerializeField]
	private float sunIntensityScale = 1f;

	[SerializeField]
	private MassiveCloudsLight sun = new MassiveCloudsLight();

	[SerializeField]
	private LightSourceMode moonMode;

	[SerializeField]
	private Transform moonReference;

	[SerializeField]
	private MassiveCloudsLight moon = new MassiveCloudsLight();

	[SerializeField]
	private AmbientMode ambientMode;

	[SerializeField]
	private MassiveCloudsAmbient ambient = new MassiveCloudsAmbient();

	[SerializeField]
	private List<MassiveCloudsParameter> parameters;

	private List<int> sortedIndex = new List<int>();

	private List<MassiveCloudsProfile> currentProfiles = new List<MassiveCloudsProfile>();

	private List<MassiveCloudsParameter> currentParameters = new List<MassiveCloudsParameter>();

	private CommandBuffer commandBuffer;

	private readonly List<MassiveCloudsMixer> mixers = new List<MassiveCloudsMixer>();

	private DistanceComparer distanceComparer;

	private static readonly Vector3[] probeDirections = new Vector3[3]
	{
		Vector3.up,
		Vector3.back,
		Vector3.down
	};

	public MassiveCloudsLight Sun => sun;

	public MassiveCloudsLight Moon => moon;

	public Light SunSource
	{
		get
		{
			return sunReference;
		}
		set
		{
			sunReference = value;
		}
	}

	public Color CloudColor
	{
		get
		{
			switch (cloudColorMode)
			{
			case ColorMode.FogColor:
				return RenderSettings.fogColor;
			case ColorMode.Ambient:
			{
				Color.RGBToHSV(ambient.SkyColor, out var _, out var _, out var V);
				float num = Mathf.Pow(2f, 0f - cloudLuminanceFix);
				return Color.white * V * 2f / num;
			}
			default:
				return cloudColor;
			}
		}
	}

	public Color FogColor
	{
		get
		{
			switch (fogColorMode)
			{
			case ColorMode.FogColor:
				return RenderSettings.fogColor;
			case ColorMode.Ambient:
			{
				float num = Mathf.Pow(2f, 0f - fogLuminanceFix);
				return ambient.EquatorColor / num;
			}
			default:
				return fogColor;
			}
		}
	}

	public Color ShadowColor => shadowColorMode switch
	{
		ColorMode.FogColor => RenderSettings.fogColor / 2f, 
		ColorMode.Ambient => ambient.EquatorColor / 2f, 
		_ => shadowColor, 
	};

	public List<MassiveCloudsProfile> Profiles => profiles;

	public List<MassiveCloudsParameter> Parameters => parameters;

	public Camera TargetCamera => GetComponent<Camera>();

	private bool Initialized => mixers.Count == profiles.Count;

	public void SetEnvironmentKey(EnvironmentKey key)
	{
		if (fogColorMode == ColorMode.Constant)
		{
			fogColor = key.Fog;
		}
		if (ambientMode == AmbientMode.Manual)
		{
			ambient.SkyColor = key.AmbientSky;
			ambient.EquatorColor = key.AmbientEquator;
			ambient.GroundColor = key.AmbientGround;
		}
		if (sunMode == LightSourceMode.Manual)
		{
			sun.Intensity = key.CloudSunIntensity;
			sun.Color = key.Light;
		}
		if (moonMode == LightSourceMode.Manual)
		{
			moon.Intensity = key.CloudMoonIntensity;
			moon.Color = key.Light;
		}
	}

	public void SetOffset(Vector3 pos)
	{
		foreach (MassiveCloudsMixer mixer in mixers)
		{
			mixer.Material.SetScrollOffset(pos);
		}
	}

	public void SetProfiles(List<MassiveCloudsProfile> profiles)
	{
		this.profiles = profiles;
		Build();
	}

	public void SetParameters(List<MassiveCloudsParameter> parameters)
	{
		this.parameters = parameters;
	}

	public void Build()
	{
		if (profiles == null)
		{
			return;
		}
		if (mixers.Count != profiles.Count)
		{
			int num = Mathf.Max(0, mixers.Count - profiles.Count);
			int num2 = Mathf.Max(0, profiles.Count - mixers.Count);
			for (int i = 0; i < num; i++)
			{
				mixers.RemoveAt(mixers.Count - 1);
			}
			for (int j = 0; j < num2; j++)
			{
				MassiveCloudsMixer item = new MassiveCloudsMixer();
				mixers.Add(item);
			}
		}
		if (parameters.Count != profiles.Count)
		{
			parameters.Clear();
			foreach (MassiveCloudsProfile profile in profiles)
			{
				parameters.Add((profile == null) ? default(MassiveCloudsParameter) : profile.Parameter);
			}
		}
		if (currentParameters.Count != parameters.Count)
		{
			currentParameters.Clear();
			foreach (MassiveCloudsProfile profile2 in profiles)
			{
				_ = profile2;
				currentParameters.Add(default(MassiveCloudsParameter));
			}
		}
		if (sortedIndex.Count != profiles.Count)
		{
			sortedIndex.Clear();
			sortedIndex.AddRange(Enumerable.Range(0, profiles.Count));
		}
		if (currentProfiles.Count != profiles.Count)
		{
			currentProfiles.Clear();
			currentProfiles.AddRange(profiles);
		}
		for (int k = 0; k < profiles.Count; k++)
		{
			if (!(currentProfiles[k] == profiles[k]))
			{
				currentProfiles[k] = profiles[k];
				if (currentProfiles[k] == null)
				{
					parameters[k] = default(MassiveCloudsParameter);
				}
				else
				{
					parameters[k] = currentProfiles[k].Parameter;
				}
			}
		}
		for (int l = 0; l < profiles.Count; l++)
		{
			mixers[l].ChangeTo(currentProfiles[l], lerp);
			if (currentParameters[l] != parameters[l])
			{
				mixers[l].SetParameter(parameters[l]);
				currentParameters[l] = parameters[l];
			}
		}
	}

	public void BuildCommandBuffer(CommandBuffer commandBuffer, RenderTargetIdentifier source, RenderTargetIdentifier destination)
	{
		if (!base.enabled)
		{
			return;
		}
		bool flag = false;
		foreach (MassiveCloudsParameter parameter in parameters)
		{
			flag = flag || parameter.VolumetricShadow;
		}
		FlippingRenderTextures flippingRenderTextures = new FlippingRenderTextures(TargetCamera, commandBuffer, resolution, flag ? volumetricShadowResolution : 0f);
		commandBuffer.Blit(source, flippingRenderTextures.From);
		for (int i = 0; i < profiles.Count; i++)
		{
			int index = sortedIndex[i];
			if (!(profiles[index] == null))
			{
				MassiveCloudsMixer massiveCloudsMixer = mixers[index];
				commandBuffer.Blit(flippingRenderTextures.From, flippingRenderTextures.To, massiveCloudsMixer.Material.ShadowMaterial);
				flippingRenderTextures.Flip();
			}
		}
		if (profiles.Any() && profiles[0] != null)
		{
			commandBuffer.Blit(flippingRenderTextures.From, flippingRenderTextures.To, mixers[0].Material.HeightFogMaterial);
			flippingRenderTextures.Flip();
		}
		for (int j = 0; j < profiles.Count; j++)
		{
			commandBuffer.SetGlobalTexture("_ScreenTexture", flippingRenderTextures.From);
			int index2 = sortedIndex[j];
			if (!(profiles[index2] == null))
			{
				MassiveCloudsMixer massiveCloudsMixer2 = mixers[index2];
				Material cloudMaterial = massiveCloudsMixer2.Material.CloudMaterial;
				commandBuffer.Blit(flippingRenderTextures.From, flippingRenderTextures.ScaledId, cloudMaterial);
				commandBuffer.Blit(flippingRenderTextures.ScaledId, flippingRenderTextures.To, massiveCloudsMixer2.Material.MixMaterial);
				flippingRenderTextures.Flip();
			}
		}
		if (flag)
		{
			int num = Shader.PropertyToID("_MassiveClouds_Empty");
			commandBuffer.GetTemporaryRT(num, 8, 8, 0, FilterMode.Point, RenderTextureFormat.Default);
			int num2 = Shader.PropertyToID("_MassiveClouds_Full");
			commandBuffer.GetTemporaryRT(num2, TargetCamera.pixelWidth, TargetCamera.pixelHeight, 0, FilterMode.Point, RenderTextureFormat.Default);
			for (int k = 0; k < profiles.Count; k++)
			{
				int index3 = sortedIndex[k];
				if (!(profiles[index3] == null) && parameters[index3].VolumetricShadow)
				{
					commandBuffer.SetGlobalTexture("_ScreenTexture", flippingRenderTextures.From);
					commandBuffer.SetGlobalTexture("_CloudTexture", flippingRenderTextures.ScaledId);
					MassiveCloudsMixer massiveCloudsMixer3 = mixers[index3];
					Material volumetricShadowMaterial = massiveCloudsMixer3.Material.VolumetricShadowMaterial;
					commandBuffer.Blit(num, flippingRenderTextures.HalfScaledId, volumetricShadowMaterial);
					commandBuffer.Blit(flippingRenderTextures.HalfScaledId, num2, volumetricShadowMaterial);
					commandBuffer.Blit(num2, flippingRenderTextures.To, massiveCloudsMixer3.Material.VolumetricShadowMixMaterial);
					flippingRenderTextures.Flip();
				}
			}
		}
		commandBuffer.Blit(flippingRenderTextures.From, destination);
		flippingRenderTextures.Release(commandBuffer);
	}

	private void SetExposureKeywords(Material mat)
	{
		if (ambientMode == AmbientMode.Auto)
		{
			mat.EnableKeyword("_HDRP_AMBIENT");
			if (fogColorMode == ColorMode.Ambient)
			{
				mat.EnableKeyword("_HDRP_FOG_AMBIENT");
			}
			else
			{
				mat.DisableKeyword("_HDRP_FOG_AMBIENT");
			}
			if (cloudColorMode == ColorMode.Ambient)
			{
				mat.EnableKeyword("_HDRP_CLOUD_AMBIENT");
			}
			else
			{
				mat.DisableKeyword("_HDRP_CLOUD_AMBIENT");
			}
			if (shadowColorMode == ColorMode.Ambient)
			{
				mat.EnableKeyword("_HDRP_SHADOW_AMBIENT");
			}
			else
			{
				mat.DisableKeyword("_HDRP_SHADOW_AMBIENT");
			}
		}
		else
		{
			mat.DisableKeyword("_HDRP_AMBIENT");
			mat.DisableKeyword("_HDRP_FOG_AMBIENT");
			mat.DisableKeyword("_HDRP_CLOUD_AMBIENT");
			mat.DisableKeyword("_HDRP_SHADOW_AMBIENT");
		}
	}

	private Color SafeColor(Color c)
	{
		float r = (float.IsNaN(c.r) ? 0f : c.r);
		float g = (float.IsNaN(c.g) ? 0f : c.g);
		float b = (float.IsNaN(c.b) ? 0f : c.b);
		return new Color(r, g, b);
	}

	private void Update()
	{
		if (profiles == null)
		{
			return;
		}
		Build();
		if (distanceComparer == null)
		{
			distanceComparer = new DistanceComparer(this);
		}
		sortedIndex.Sort(distanceComparer);
		Color[] array = ambient.ToArray();
		if (ambientMode == AmbientMode.Auto)
		{
			RenderSettings.ambientProbe.Evaluate(probeDirections, array);
			ambient.SkyColor = SafeColor(array[0]);
			ambient.EquatorColor = SafeColor(array[1]);
			ambient.GroundColor = SafeColor(array[2]);
		}
		for (int i = 0; i < profiles.Count; i++)
		{
			MassiveCloudsMixer massiveCloudsMixer = mixers[i];
			massiveCloudsMixer.Material.SetFogColor(FogColor, FogColor);
			switch (shadowColorMode)
			{
			case ColorMode.FogColor:
				massiveCloudsMixer.Material.SetShaodwColor(RenderSettings.fogColor / 2f);
				break;
			case ColorMode.Ambient:
				massiveCloudsMixer.Material.SetShaodwColor(ambient.EquatorColor / 2f);
				break;
			default:
				massiveCloudsMixer.Material.SetShaodwColor(shadowColor);
				break;
			}
			massiveCloudsMixer.Material.SetBaseColor(CloudColor);
			massiveCloudsMixer.Update();
			massiveCloudsMixer.SetDuration(duration);
			massiveCloudsMixer.Material.CloudMaterial.SetColor("_AmbientTopColor", ambient.SkyColor);
			massiveCloudsMixer.Material.CloudMaterial.SetColor("_AmbientMidColor", ambient.EquatorColor);
			massiveCloudsMixer.Material.CloudMaterial.SetColor("_AmbientBottomColor", ambient.GroundColor);
			massiveCloudsMixer.Material.VolumetricShadowMixMaterial.SetColor("_AmbientTopColor", ambient.SkyColor);
			massiveCloudsMixer.Material.VolumetricShadowMixMaterial.SetColor("_AmbientMidColor", ambient.EquatorColor);
			massiveCloudsMixer.Material.VolumetricShadowMixMaterial.SetColor("_AmbientBottomColor", ambient.GroundColor);
			if (sunMode == LightSourceMode.Manual)
			{
				massiveCloudsMixer.Material.SetDirectionalLight(sun, sunIntensityScale);
			}
			else
			{
				if (sunReference == null)
				{
					Light[] array2 = Object.FindObjectsOfType<Light>();
					foreach (Light light in array2)
					{
						if (light.type == LightType.Directional)
						{
							sunReference = light;
							break;
						}
					}
				}
				if (sunReference != null)
				{
					sun.Synchronize(sunReference);
				}
				massiveCloudsMixer.Material.SetDirectionalLight(sun, sunIntensityScale);
			}
			if (moonMode == LightSourceMode.Manual)
			{
				massiveCloudsMixer.Material.SetNightLight(moon, 1f);
				continue;
			}
			if (moonReference != null)
			{
				moon.Synchronize(moonReference);
			}
			massiveCloudsMixer.Material.SetNightLight(moon, 1f);
		}
	}

	private void OnValidate()
	{
		Build();
		if (save)
		{
			SaveToProfile();
		}
		save = false;
	}

	public void OnEnable()
	{
		currentParameters.Clear();
		currentProfiles.Clear();
	}

	public void SaveToProfile()
	{
		for (int i = 0; i < profiles.Count; i++)
		{
			profiles[i].Parameter = parameters[i];
		}
	}
}
