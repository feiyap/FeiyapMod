using UnityEngine;

namespace Mewlist;

public class MassiveCloudsMaterial
{
	public Material CloudMaterial { get; private set; }

	public Material ShadowMaterial { get; private set; }

	public Material HeightFogMaterial { get; private set; }

	public Material MixMaterial { get; private set; }

	public Material VolumetricShadowMaterial { get; private set; }

	public Material VolumetricShadowMixMaterial { get; private set; }

	private MassiveCloudsProfile Profile { get; set; }

	private bool Initialized
	{
		get
		{
			if (CloudMaterial != null && ShadowMaterial != null && HeightFogMaterial != null && VolumetricShadowMaterial != null && MixMaterial != null)
			{
				return VolumetricShadowMixMaterial != null;
			}
			return false;
		}
	}

	public MassiveCloudsMaterial()
	{
		if (CloudMaterial == null)
		{
			CloudMaterial = new Material(Shader.Find("MassiveClouds"));
		}
		if (ShadowMaterial == null)
		{
			ShadowMaterial = new Material(Shader.Find("MassiveCloudsScreenSpaceShadow"));
		}
		if (HeightFogMaterial == null)
		{
			HeightFogMaterial = new Material(Shader.Find("MassiveCloudsHeightFog"));
		}
		if (VolumetricShadowMaterial == null)
		{
			VolumetricShadowMaterial = new Material(Shader.Find("MassiveCloudsVolumetricShadow"));
		}
		if (MixMaterial == null)
		{
			MixMaterial = new Material(Shader.Find("MassiveCloudsMix"));
		}
		if (VolumetricShadowMixMaterial == null)
		{
			VolumetricShadowMixMaterial = new Material(Shader.Find("MassiveCloudsVolumetricShadowMix"));
		}
	}

	public void SetProfile(MassiveCloudsProfile profile)
	{
		Profile = profile;
		if (!(Profile == null))
		{
			profile.SetMaterial(CloudMaterial, Profile.Parameter);
			CloudMaterial.DisableKeyword("_SHADOW_ON");
			CloudMaterial.DisableKeyword("_HEIGHTFOG_ON");
			profile.SetMaterial(ShadowMaterial, Profile.Parameter);
			profile.SetMaterial(HeightFogMaterial, Profile.Parameter);
			profile.SetMaterial(VolumetricShadowMaterial, Profile.Parameter);
			profile.SetMaterial(MixMaterial, Profile.Parameter);
			profile.SetMaterial(VolumetricShadowMixMaterial, Profile.Parameter);
		}
	}

	public void SetFogColor(Color color, Color topColor)
	{
		CloudMaterial.SetColor("_FogColor", color);
		HeightFogMaterial.SetColor("_FogColor", color);
		HeightFogMaterial.SetColor("_FogColorTop", topColor);
	}

	public void SetDirectionalLight(MassiveCloudsLight light, float scale)
	{
		CloudMaterial.SetVector("_MassiveCloudsSunLightDirection", light.LightDirection);
		ShadowMaterial.SetVector("_MassiveCloudsSunLightDirection", light.LightDirection);
		VolumetricShadowMaterial.SetVector("_MassiveCloudsSunLightDirection", light.LightDirection);
		CloudMaterial.SetVector("_MassiveCloudsSunLightColor", light.Color * light.Intensity * scale);
	}

	public void SetNightLight(MassiveCloudsLight light, float scale)
	{
		CloudMaterial.SetVector("_MassiveCloudsMoonLightDirection", light.LightDirection);
		ShadowMaterial.SetVector("_MassiveCloudsMoonLightDirection", light.LightDirection);
		VolumetricShadowMaterial.SetVector("_MassiveCloudsMoonLightDirection", light.LightDirection);
		CloudMaterial.SetVector("_MassiveCloudsMoonLightColor", light.Color * light.Intensity * scale);
	}

	public void SetScrollOffset(Vector3 offset)
	{
		CloudMaterial.SetVector("_ScrollOffset", offset);
		ShadowMaterial.SetVector("_ScrollOffset", offset);
		VolumetricShadowMaterial.SetVector("_ScrollOffset", offset);
	}

	public void SetBaseColor(Color color)
	{
		CloudMaterial.SetColor("_BaseColor", color);
	}

	public void SetFade(float v)
	{
		if (!(Profile == null))
		{
			CloudMaterial.SetFloat("_Density", Profile.Parameter.Density * v);
			ShadowMaterial.SetFloat("_Density", Profile.Parameter.Density * v);
			VolumetricShadowMaterial.SetFloat("_Density", Profile.Parameter.Density * v);
			HeightFogMaterial.SetFloat("_GroundHeight", Mathf.Lerp(-1000f, Profile.Parameter.GroundHeight, v));
			HeightFogMaterial.SetFloat("_HeightFogRange", Profile.Parameter.HeightFogRange * v);
		}
	}

	public void SetShaodwColor(Color color)
	{
		if (!(Profile == null))
		{
			ShadowMaterial.SetColor("_ShadowColor", color);
			VolumetricShadowMixMaterial.SetColor("_ShadowColor", color);
		}
	}

	public void SetParameter(MassiveCloudsParameter parameter)
	{
		if (!(Profile == null))
		{
			Profile.SetMaterial(CloudMaterial, parameter);
			Profile.SetMaterial(ShadowMaterial, parameter);
			Profile.SetMaterial(HeightFogMaterial, parameter);
			Profile.SetMaterial(VolumetricShadowMaterial, parameter);
			Profile.SetMaterial(MixMaterial, parameter);
			Profile.SetMaterial(VolumetricShadowMaterial, parameter);
			Profile.SetMaterial(VolumetricShadowMixMaterial, parameter);
		}
	}
}
