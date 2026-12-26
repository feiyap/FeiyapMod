using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class GlitchEffect : ImageEffectBase
{
	public Texture2D displacementMap;

	private float glitchup;

	private float glitchdown;

	private float flicker;

	private float glitchupTime = 0.05f;

	private float glitchdownTime = 0.05f;

	private float flickerTime = 0.5f;

	[Header("Glitch Intensity")]
	[Range(0f, 1f)]
	public float intensity;

	[Range(0f, 1f)]
	public float flipIntensity;

	[Range(0f, 1f)]
	public float colorIntensity;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat("_Intensity", intensity);
		base.material.SetFloat("_ColorIntensity", colorIntensity);
		base.material.SetTexture("_DispTex", displacementMap);
		flicker += Time.deltaTime * colorIntensity;
		if (flicker > flickerTime)
		{
			base.material.SetFloat("filterRadius", Random.Range(-3f, 3f) * colorIntensity);
			base.material.SetVector("direction", Quaternion.AngleAxis((float)Random.Range(0, 360) * colorIntensity, Vector3.forward) * Vector4.one);
			flicker = 0f;
			flickerTime = Random.value;
		}
		if (colorIntensity == 0f)
		{
			base.material.SetFloat("filterRadius", 0f);
		}
		glitchup += Time.deltaTime * flipIntensity;
		if (glitchup > glitchupTime)
		{
			if (Random.value < 0.1f * flipIntensity)
			{
				base.material.SetFloat("flip_up", Random.Range(0f, 1f) * flipIntensity);
			}
			else
			{
				base.material.SetFloat("flip_up", 0f);
			}
			glitchup = 0f;
			glitchupTime = Random.value / 10f;
		}
		if (flipIntensity == 0f)
		{
			base.material.SetFloat("flip_up", 0f);
		}
		glitchdown += Time.deltaTime * flipIntensity;
		if (glitchdown > glitchdownTime)
		{
			if (Random.value < 0.1f * flipIntensity)
			{
				base.material.SetFloat("flip_down", 1f - Random.Range(0f, 1f) * flipIntensity);
			}
			else
			{
				base.material.SetFloat("flip_down", 1f);
			}
			glitchdown = 0f;
			glitchdownTime = Random.value / 10f;
		}
		if (flipIntensity == 0f)
		{
			base.material.SetFloat("flip_down", 1f);
		}
		if ((double)Random.value < 0.05 * (double)intensity)
		{
			base.material.SetFloat("displace", Random.value * intensity);
			base.material.SetFloat("scale", 1f - Random.value * intensity);
		}
		else
		{
			base.material.SetFloat("displace", 0f);
		}
		Graphics.Blit(source, destination, base.material);
	}
}
