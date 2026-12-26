using UnityEngine;

[ExecuteInEditMode]
public class MobileGlitchCameraShader : MonoBehaviour
{
	private Material material;

	public float GlitchInterval = 5f;

	[Range(0f, 1f)]
	public float GlitchRate = 0.9f;

	public float HorizontalResolution = 640f;

	public float VerticalResolution = 480f;

	[Range(0f, 1f)]
	public float WhiteNoiseIntensity = 1f;

	[Range(0f, 1f)]
	public float WaveNoiseIntensity = 1f;

	[Header("Component Settings")]
	[Space]
	[Tooltip("Toggle the horizontal line glitch that moves vertically on the screen.")]
	public bool EnableScanlineGlitch = true;

	[Tooltip("Toggle the rectangle shifting glitch component")]
	public bool EnableBlockGlitch = true;

	[Tooltip("Toggle the screen shaking glitch controlled by Glitch Interval and Glitch Rate.")]
	public bool EnableShakeGlitch = true;

	private void Start()
	{
		if (material == null)
		{
			material = new Material(Shader.Find("Custom/Mobile Glitchy Footage Shader"));
			material.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private void OnEnable()
	{
		if (material == null)
		{
			material = new Material(Shader.Find("Custom/Mobile Glitchy Footage Shader"));
			material.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (material == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		material.SetFloat("_GlitchInterval", GlitchInterval);
		material.SetFloat("_GlitchRate", GlitchRate);
		material.SetFloat("_ResHorizontal", HorizontalResolution);
		material.SetFloat("_ResVertical", VerticalResolution);
		material.SetFloat("_WhiteNoiseIntensity", WhiteNoiseIntensity);
		material.SetFloat("_WaveNoiseIntensity", WaveNoiseIntensity);
		material.SetFloat("_BlockGlitchEnabled", EnableBlockGlitch ? 1f : 0f);
		material.SetFloat("_ShakeGlitchEnabled", EnableShakeGlitch ? 1f : 0f);
		material.SetFloat("_ScanlineGlitchEnabled", EnableScanlineGlitch ? 1f : 0f);
		Graphics.Blit(source, destination, material);
	}

	public void OnEnableBlockGlitchChanged(bool enable)
	{
		EnableBlockGlitch = enable;
	}

	public void OnEnableShakeGlitchChanged(bool enable)
	{
		EnableShakeGlitch = enable;
	}

	public void OnEnableScanlineGlitchChanged(bool enable)
	{
		EnableScanlineGlitch = enable;
	}

	private void OnDisable()
	{
		if (material != null)
		{
			Object.DestroyImmediate(material);
		}
	}
}
