using System;
using UnityEngine;

namespace Mewlist;

[Serializable]
public struct MassiveCloudsParameter(MassiveCloudsParameter other)
{
	public enum RendererType
	{
		Authentic = 4,
		Surface = 0,
		Lucid = 2,
		Solid = 3
	}

	public Texture3D VolumeTexture = other.VolumeTexture;

	public Vector2 Tiling = other.Tiling;

	[Range(1f, 32f)]
	public float Octave = other.Octave;

	[Range(0f, 1f)]
	public float Sculpture = other.Sculpture;

	[Range(-1f, 1f)]
	public float Phase = other.Phase;

	[Range(1f, 5000f)]
	public float DetailDistance = other.DetailDistance;

	public RendererType Renderer = other.Renderer;

	public bool Ramp = other.Ramp;

	public Texture2D RampTexture = other.RampTexture;

	[Range(0.1f, 1f)]
	public float RampScale = other.RampScale;

	[Range(-10f, 10f)]
	public float RampOffset = other.RampOffset;

	[Range(0f, 1f)]
	public float RampStrength = other.RampStrength;

	[Range(0f, 1f)]
	public float Softness = other.Softness;

	[Range(0f, 1f)]
	public float Density = other.Density;

	[Range(0f, 1f)]
	public float Dissolve = other.Dissolve;

	[Range(0f, 1f)]
	public float FarDissolve = other.FarDissolve;

	[Range(0f, 1f)]
	public float Transparency = other.Transparency;

	[Range(0.1f, 10f)]
	public float Scale = other.Scale;

	public Vector3 ScrollVelocity = other.ScrollVelocity;

	[Range(0f, 1f)]
	public float Lighting = other.Lighting;

	[Range(0f, 1f)]
	public float DirectLight = other.DirectLight;

	[Range(0f, 1f)]
	public float Ambient = other.Ambient;

	[Range(0f, 1f)]
	public float LightingQuality = other.LightingQuality;

	[Range(0f, 1f)]
	public float LightSmoothness = other.LightSmoothness;

	[Range(0f, 1f)]
	public float LightScattering = other.LightScattering;

	[Range(0f, 1f)]
	public float Shading = other.Shading;

	[Range(0f, 1f)]
	public float EdgeLighting = other.EdgeLighting;

	[Range(-1f, 1f)]
	public float GlobalLighting = other.GlobalLighting;

	[Range(0f, 1f)]
	public float GlobalLightingRange = other.GlobalLightingRange;

	public bool Shadow = other.Shadow;

	[Range(0f, 1f)]
	public float ShadowSoftness = other.ShadowSoftness;

	[Range(0f, 1f)]
	public float ShadowQuality = other.ShadowQuality;

	[Range(0f, 1f)]
	public float ShadowStrength = other.ShadowStrength;

	[Range(0f, 1f)]
	public float ShadowThreshold = other.ShadowThreshold;

	public bool VolumetricShadow = other.VolumetricShadow;

	[Range(0f, 1f)]
	public float VolumetricShadowDensity = other.VolumetricShadowDensity;

	[Range(0f, 1f)]
	public float VolumetricShadowStrength = other.VolumetricShadowStrength;

	[Range(-1f, 1f)]
	public float Brightness = other.Brightness;

	[Range(-1f, 1f)]
	public float Contrast = other.Contrast;

	public bool Horizontal = other.Horizontal;

	public bool RelativeHeight = other.RelativeHeight;

	[Range(0f, 1f)]
	public float HorizontalSoftnessTop = other.HorizontalSoftnessTop;

	[Range(0f, 1f)]
	public float HorizontalSoftnessBottom = other.HorizontalSoftnessBottom;

	[Range(0f, 1f)]
	public float HorizontalSoftnessFigure = other.HorizontalSoftnessFigure;

	[Range(0f, 5000f)]
	public float FromHeight = other.FromHeight;

	[Range(0f, 10000f)]
	public float ToHeight = other.ToHeight;

	[Range(0f, 10000f)]
	public float Thickness = other.Thickness;

	[Range(0f, 60000f)]
	public float FromDistance = other.FromDistance;

	[Range(0f, 60000f)]
	public float MaxDistance = other.MaxDistance;

	[Range(1f, 400f)]
	public float Iteration = other.Iteration;

	[Range(0.01f, 10f)]
	public float Fade = other.Fade;

	[Range(0f, 1f)]
	public float Optimize = other.Optimize;

	public bool HeightFog = other.HeightFog;

	[Range(-10000f, 10000f)]
	public float GroundHeight = other.GroundHeight;

	[Range(0f, 10000f)]
	public float HeightFogFromDistance = other.HeightFogFromDistance;

	[Range(0.001f, 10000f)]
	public float HeightFogRange = other.HeightFogRange;

	[Range(0.001f, 10000f)]
	public float FarHeightFogRange = other.FarHeightFogRange;

	[Range(0f, 1f)]
	public float HeightFogDensity = other.HeightFogDensity;

	public bool Equals(MassiveCloudsParameter other)
	{
		if (VolumeTexture == other.VolumeTexture && Tiling == other.Tiling && Octave == other.Octave && Sculpture == other.Sculpture && Phase == other.Phase && DetailDistance == other.DetailDistance && Renderer == other.Renderer && Ramp == other.Ramp && RampTexture == other.RampTexture && RampScale == other.RampScale && RampOffset == other.RampOffset && RampStrength == other.RampStrength && Softness == other.Softness && Density == other.Density && Dissolve == other.Dissolve && FarDissolve == other.FarDissolve && Transparency == other.Transparency && Scale == other.Scale && ScrollVelocity == other.ScrollVelocity && Lighting == other.Lighting && DirectLight == other.DirectLight && Ambient == other.Ambient && LightingQuality == other.LightingQuality && LightSmoothness == other.LightSmoothness && LightScattering == other.LightScattering && Shading == other.Shading && EdgeLighting == other.EdgeLighting && GlobalLighting == other.GlobalLighting && GlobalLightingRange == other.GlobalLightingRange && Shadow == other.Shadow && ShadowSoftness == other.ShadowSoftness && ShadowQuality == other.ShadowQuality && ShadowStrength == other.ShadowStrength && ShadowThreshold == other.ShadowThreshold && VolumetricShadow == other.VolumetricShadow && VolumetricShadowDensity == other.VolumetricShadowDensity && VolumetricShadowStrength == other.VolumetricShadowStrength && Brightness == other.Brightness && Contrast == other.Contrast && RelativeHeight == other.RelativeHeight && FromHeight == other.FromHeight && ToHeight == other.ToHeight && FromDistance == other.FromDistance && Horizontal == other.Horizontal && MaxDistance == other.MaxDistance && Thickness == other.Thickness && Iteration == other.Iteration && HorizontalSoftnessTop == other.HorizontalSoftnessTop && HorizontalSoftnessBottom == other.HorizontalSoftnessBottom && HorizontalSoftnessFigure == other.HorizontalSoftnessFigure && Optimize == other.Optimize && Fade == other.Fade && HeightFog == other.HeightFog && GroundHeight == other.GroundHeight && HeightFogFromDistance == other.HeightFogFromDistance && HeightFogRange == other.HeightFogRange && FarHeightFogRange == other.FarHeightFogRange)
		{
			return HeightFogDensity == other.HeightFogDensity;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is MassiveCloudsParameter)
		{
			return Equals((MassiveCloudsParameter)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((uint)(((((((((((((VolumeTexture != null) ? VolumeTexture.GetHashCode() : 0) * 397) ^ Tiling.GetHashCode()) * 397) ^ Octave.GetHashCode()) * 397) ^ Sculpture.GetHashCode()) * 397) ^ Phase.GetHashCode()) * 397) ^ DetailDistance.GetHashCode()) * 397) ^ (uint)Renderer) * 397) ^ (uint)Ramp.GetHashCode()) * 397) ^ (uint)((RampTexture != null) ? RampTexture.GetHashCode() : 0)) * 397) ^ (uint)RampScale.GetHashCode()) * 397) ^ (uint)RampOffset.GetHashCode()) * 397) ^ (uint)RampStrength.GetHashCode()) * 397) ^ (uint)Softness.GetHashCode()) * 397) ^ (uint)Density.GetHashCode()) * 397) ^ (uint)Dissolve.GetHashCode()) * 397) ^ (uint)FarDissolve.GetHashCode()) * 397) ^ (uint)Transparency.GetHashCode()) * 397) ^ (uint)Scale.GetHashCode()) * 397) ^ (uint)ScrollVelocity.GetHashCode()) * 397) ^ (uint)Lighting.GetHashCode()) * 397) ^ (uint)DirectLight.GetHashCode()) * 397) ^ (uint)Ambient.GetHashCode()) * 397) ^ (uint)LightingQuality.GetHashCode()) * 397) ^ (uint)LightSmoothness.GetHashCode()) * 397) ^ (uint)LightScattering.GetHashCode()) * 397) ^ (uint)Shading.GetHashCode()) * 397) ^ (uint)EdgeLighting.GetHashCode()) * 397) ^ (uint)GlobalLighting.GetHashCode()) * 397) ^ (uint)GlobalLightingRange.GetHashCode()) * 397) ^ (uint)Shadow.GetHashCode()) * 397) ^ (uint)ShadowSoftness.GetHashCode()) * 397) ^ (uint)ShadowQuality.GetHashCode()) * 397) ^ (uint)ShadowStrength.GetHashCode()) * 397) ^ (uint)ShadowThreshold.GetHashCode()) * 397) ^ (uint)VolumetricShadow.GetHashCode()) * 397) ^ (uint)VolumetricShadowDensity.GetHashCode()) * 397) ^ (uint)VolumetricShadowStrength.GetHashCode()) * 397) ^ (uint)Brightness.GetHashCode()) * 397) ^ (uint)Contrast.GetHashCode()) * 397) ^ (uint)Horizontal.GetHashCode()) * 397) ^ (uint)RelativeHeight.GetHashCode()) * 397) ^ (uint)HorizontalSoftnessTop.GetHashCode()) * 397) ^ (uint)HorizontalSoftnessBottom.GetHashCode()) * 397) ^ (uint)HorizontalSoftnessFigure.GetHashCode()) * 397) ^ (uint)FromHeight.GetHashCode()) * 397) ^ (uint)ToHeight.GetHashCode()) * 397) ^ (uint)Thickness.GetHashCode()) * 397) ^ (uint)FromDistance.GetHashCode()) * 397) ^ (uint)MaxDistance.GetHashCode()) * 397) ^ (uint)Iteration.GetHashCode()) * 397) ^ (uint)Fade.GetHashCode()) * 397) ^ (uint)Optimize.GetHashCode()) * 397) ^ (uint)HeightFog.GetHashCode()) * 397) ^ (uint)GroundHeight.GetHashCode()) * 397) ^ (uint)HeightFogFromDistance.GetHashCode()) * 397) ^ (uint)HeightFogRange.GetHashCode()) * 397) ^ (uint)FarHeightFogRange.GetHashCode()) * 397) ^ HeightFogDensity.GetHashCode();
	}

	public static bool operator ==(MassiveCloudsParameter lhs, MassiveCloudsParameter rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(MassiveCloudsParameter lhs, MassiveCloudsParameter rhs)
	{
		return !(lhs == rhs);
	}

	public MassiveCloudsParameter Lerp(MassiveCloudsParameter other, float t)
	{
		t = Mathf.SmoothStep(0f, 1f, t);
		return new MassiveCloudsParameter
		{
			VolumeTexture = VolumeTexture,
			Tiling = Vector2.Lerp(other.Tiling, Tiling, t),
			Octave = Mathf.Lerp(other.Octave, Octave, t),
			Sculpture = Mathf.Lerp(other.Sculpture, Sculpture, t),
			Phase = Mathf.Lerp(other.Phase, Phase, t),
			DetailDistance = Mathf.Lerp(other.DetailDistance, DetailDistance, t),
			Renderer = Renderer,
			Ramp = Ramp,
			RampTexture = RampTexture,
			RampScale = Mathf.Lerp(other.RampScale, RampScale, t),
			RampOffset = Mathf.Lerp(other.RampOffset, RampOffset, t),
			RampStrength = Mathf.Lerp(other.RampStrength, RampStrength, t),
			Softness = Mathf.Lerp(other.Softness, Softness, t),
			Density = Mathf.Lerp(other.Density, Density, t),
			Dissolve = Mathf.Lerp(other.Dissolve, Dissolve, t),
			FarDissolve = Mathf.Lerp(other.FarDissolve, FarDissolve, t),
			Transparency = Mathf.Lerp(other.Transparency, Transparency, t),
			Scale = Mathf.Lerp(other.Scale, Scale, t),
			ScrollVelocity = Vector3.Lerp(other.ScrollVelocity, ScrollVelocity, t),
			Lighting = Mathf.Lerp(other.Lighting, Lighting, t),
			DirectLight = Mathf.Lerp(other.DirectLight, DirectLight, t),
			Ambient = Mathf.Lerp(other.Ambient, Ambient, t),
			LightingQuality = Mathf.Lerp(other.LightingQuality, LightingQuality, t),
			LightSmoothness = Mathf.Lerp(other.LightSmoothness, LightSmoothness, t),
			LightScattering = Mathf.Lerp(other.LightScattering, LightScattering, t),
			Shading = Mathf.Lerp(other.Shading, Shading, t),
			EdgeLighting = Mathf.Lerp(other.EdgeLighting, EdgeLighting, t),
			GlobalLighting = Mathf.Lerp(other.GlobalLighting, GlobalLighting, t),
			GlobalLightingRange = Mathf.Lerp(other.GlobalLightingRange, GlobalLightingRange, t),
			Shadow = Shadow,
			ShadowSoftness = Mathf.Lerp(other.ShadowSoftness, ShadowSoftness, t),
			ShadowQuality = Mathf.Lerp(other.ShadowQuality, ShadowQuality, t),
			ShadowStrength = Mathf.Lerp(other.ShadowStrength, ShadowStrength, t),
			ShadowThreshold = Mathf.Lerp(other.ShadowThreshold, ShadowThreshold, t),
			VolumetricShadow = VolumetricShadow,
			VolumetricShadowDensity = Mathf.Lerp(other.VolumetricShadowDensity, VolumetricShadowDensity, t),
			VolumetricShadowStrength = Mathf.Lerp(other.VolumetricShadowStrength, VolumetricShadowStrength, t),
			Brightness = Mathf.Lerp(other.Brightness, Brightness, t),
			Contrast = Mathf.Lerp(other.Contrast, Contrast, t),
			RelativeHeight = RelativeHeight,
			FromHeight = Mathf.Lerp(other.FromHeight, FromHeight, t),
			ToHeight = Mathf.Lerp(other.ToHeight, ToHeight, t),
			FromDistance = Mathf.Lerp(other.FromDistance, FromDistance, t),
			Horizontal = Horizontal,
			MaxDistance = Mathf.Lerp(other.MaxDistance, MaxDistance, t),
			Thickness = Mathf.Lerp(other.Thickness, Thickness, t),
			Iteration = Mathf.Lerp(other.Iteration, Iteration, t),
			HorizontalSoftnessTop = Mathf.Lerp(other.HorizontalSoftnessTop, HorizontalSoftnessTop, t),
			HorizontalSoftnessBottom = Mathf.Lerp(other.HorizontalSoftnessBottom, HorizontalSoftnessBottom, t),
			HorizontalSoftnessFigure = Mathf.Lerp(other.HorizontalSoftnessFigure, HorizontalSoftnessFigure, t),
			Optimize = Mathf.Lerp(other.Optimize, Optimize, t),
			Fade = Mathf.Lerp(other.Fade, Fade, t),
			HeightFog = HeightFog,
			GroundHeight = Mathf.Lerp(other.GroundHeight, GroundHeight, t),
			HeightFogFromDistance = Mathf.Lerp(other.HeightFogFromDistance, HeightFogFromDistance, t),
			HeightFogRange = Mathf.Lerp(other.HeightFogRange, HeightFogRange, t),
			FarHeightFogRange = Mathf.Lerp(other.FarHeightFogRange, FarHeightFogRange, t),
			HeightFogDensity = Mathf.Lerp(other.HeightFogDensity, HeightFogDensity, t)
		};
	}
}
