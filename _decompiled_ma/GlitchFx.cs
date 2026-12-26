using UnityEngine;

[RequireComponent(typeof(Camera))]
public class GlitchFx : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	[SerializeField]
	private Shader shader;

	private Material material;

	private Texture2D noiseTexture;

	private RenderTexture oldFrame1;

	private RenderTexture oldFrame2;

	private int frameCount;

	public float intensity
	{
		get
		{
			return _intensity;
		}
		set
		{
			_intensity = value;
		}
	}

	private static Color RandomColor()
	{
		return new Color(Random.value, Random.value, Random.value, Random.value);
	}

	private void SetUpObjects()
	{
		if (!(material != null))
		{
			material = new Material(shader);
			material.hideFlags = HideFlags.DontSave;
			noiseTexture = new Texture2D(64, 32, TextureFormat.ARGB32, mipChain: false);
			noiseTexture.hideFlags = HideFlags.DontSave;
			noiseTexture.wrapMode = TextureWrapMode.Clamp;
			noiseTexture.filterMode = FilterMode.Point;
			oldFrame1 = new RenderTexture(Screen.width, Screen.height, 0);
			oldFrame2 = new RenderTexture(Screen.width, Screen.height, 0);
			UpdateNoise();
		}
	}

	private void UpdateNoise()
	{
		Color color = RandomColor();
		for (int i = 0; i < noiseTexture.height; i++)
		{
			for (int j = 0; j < noiseTexture.width; j++)
			{
				if (Random.value > 0.85f)
				{
					color = RandomColor();
				}
				noiseTexture.SetPixel(j, i, color);
			}
		}
		noiseTexture.Apply();
	}

	private void Start()
	{
		SetUpObjects();
	}

	private void Update()
	{
		if (Random.value > 0.85f)
		{
			UpdateNoise();
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		SetUpObjects();
		if (frameCount % 13 == 0)
		{
			Graphics.Blit(source, oldFrame1);
		}
		if (frameCount % 73 == 0)
		{
			Graphics.Blit(source, oldFrame2);
		}
		material.SetFloat("_Intensity", _intensity);
		material.SetTexture("_GlitchTex", noiseTexture);
		material.SetTexture("_BufferTex", (Random.value > 0.5f) ? oldFrame1 : oldFrame2);
		Graphics.Blit(source, destination, material);
		frameCount++;
	}

	private void OnDisable()
	{
		if (material != null)
		{
			Object.DestroyImmediate(material);
			material = null;
		}
		if (noiseTexture != null)
		{
			Object.DestroyImmediate(noiseTexture);
			noiseTexture = null;
		}
		if (oldFrame1 != null)
		{
			oldFrame1.Release();
			Object.DestroyImmediate(oldFrame1);
			oldFrame1 = null;
		}
		if (oldFrame2 != null)
		{
			oldFrame2.Release();
			Object.DestroyImmediate(oldFrame2);
			oldFrame2 = null;
		}
	}
}
