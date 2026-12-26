using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace Mewlist;

public struct FlippingRenderTextures
{
	private readonly int firstId;

	private readonly int secondId;

	private readonly int scaledId;

	private readonly int halfScaledId;

	private bool flipped;

	private readonly RenderTextureFormat format;

	private readonly RenderTextureFormat formatAlpha;

	public int From
	{
		get
		{
			if (!flipped)
			{
				return secondId;
			}
			return firstId;
		}
	}

	public int To
	{
		get
		{
			if (!flipped)
			{
				return firstId;
			}
			return secondId;
		}
	}

	public int ScaledId => scaledId;

	public int HalfScaledId => halfScaledId;

	public FlippingRenderTextures(Camera targetCamera, CommandBuffer commandBuffer, float resolution, float volumetricShadowResolution)
	{
		firstId = Shader.PropertyToID("_MassiveClouds");
		secondId = Shader.PropertyToID("_MassiveCloudsScreen");
		scaledId = Shader.PropertyToID("_MassiveCloudsScaled");
		halfScaledId = Shader.PropertyToID("_MassiveCloudsHalfScaled");
		flipped = false;
		formatAlpha = (format = (targetCamera.allowHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default));
		CreateRenderTextures(targetCamera, commandBuffer, resolution, volumetricShadowResolution);
	}

	public FlippingRenderTextures(Camera targetCamera, RenderTextureFormat format, RenderTextureFormat formatAlpha, CommandBuffer commandBuffer, float resolution, float volumetricShadowResolution)
	{
		firstId = Shader.PropertyToID(targetCamera.name + "_MassiveClouds");
		secondId = Shader.PropertyToID(targetCamera.name + "_MassiveCloudsScreen");
		scaledId = Shader.PropertyToID("_MassiveCloudsScaled");
		halfScaledId = Shader.PropertyToID("_MassiveCloudsHalfScaled");
		flipped = false;
		this.format = format;
		this.formatAlpha = formatAlpha;
		CreateRenderTextures(targetCamera, commandBuffer, resolution, volumetricShadowResolution);
	}

	private void CreateRenderTextures(Camera targetCamera, CommandBuffer commandBuffer, float resolution, float volumetricShadowResolution)
	{
		if (XRSettings.enabled)
		{
			int width = XRSettings.eyeTextureDesc.width;
			int height = XRSettings.eyeTextureDesc.height;
			commandBuffer.GetTemporaryRT(firstId, width, height, 0, FilterMode.Point, formatAlpha);
			commandBuffer.GetTemporaryRT(secondId, width, height, 0, FilterMode.Point, formatAlpha);
		}
		else
		{
			commandBuffer.GetTemporaryRT(firstId, targetCamera.pixelWidth, targetCamera.pixelHeight, 0, FilterMode.Point, formatAlpha);
			commandBuffer.GetTemporaryRT(secondId, targetCamera.pixelWidth, targetCamera.pixelHeight, 0, FilterMode.Point, formatAlpha);
		}
		commandBuffer.GetTemporaryRT(scaledId, Mathf.RoundToInt((float)targetCamera.pixelWidth * resolution), Mathf.RoundToInt((float)targetCamera.pixelHeight * resolution), 0, FilterMode.Trilinear, formatAlpha);
		if (volumetricShadowResolution > 0f)
		{
			commandBuffer.GetTemporaryRT(halfScaledId, Mathf.RoundToInt((float)targetCamera.pixelWidth * resolution * volumetricShadowResolution), Mathf.RoundToInt((float)targetCamera.pixelHeight * resolution * volumetricShadowResolution), 0, FilterMode.Trilinear, format);
		}
	}

	public void Release(CommandBuffer commandBuffer)
	{
		commandBuffer.ReleaseTemporaryRT(firstId);
		commandBuffer.ReleaseTemporaryRT(secondId);
		commandBuffer.ReleaseTemporaryRT(scaledId);
		commandBuffer.ReleaseTemporaryRT(halfScaledId);
	}

	public void Flip()
	{
		flipped = !flipped;
	}
}
