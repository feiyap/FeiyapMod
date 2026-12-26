using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Glitch : MonoBehaviour
{
	private float glitchup;

	private float glitchdown;

	private float glitchupTime = 0.05f;

	private float glitchdownTime = 0.05f;

	public Texture2D displacementMap;

	[Range(0f, 1f)]
	public float _intensity = 0.5f;

	[Range(0f, 10f)]
	public float _amplitude = 2f;

	private Camera cam;

	private Shader glitchShader;

	private Material glitchMaterial;

	private bool isSupported = true;

	private void Start()
	{
		CheckResources();
	}

	public bool CheckResources()
	{
		glitchShader = Shader.Find("MyShaders/Glitch");
		glitchMaterial = CheckShader(glitchShader, glitchMaterial);
		return isSupported;
	}

	protected Material CheckShader(Shader s, Material m)
	{
		if (s == null)
		{
			Debug.Log("Missing shader on " + ToString());
			base.enabled = false;
			return null;
		}
		if (!s.isSupported)
		{
			Debug.Log("The shader " + s.ToString() + " is not supported on this platform");
			base.enabled = false;
			return null;
		}
		cam = GetComponent<Camera>();
		cam.renderingPath = RenderingPath.UsePlayerSettings;
		m = new Material(s);
		m.hideFlags = HideFlags.DontSave;
		if (s.isSupported && (bool)m)
		{
			_ = m.shader == s;
			return m;
		}
		return m;
	}

	private void OnDestroy()
	{
		Object.Destroy(glitchMaterial);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		float num = Random.value / 10f;
		glitchup += Time.deltaTime * _intensity;
		glitchdown += Time.deltaTime * _intensity;
		glitchMaterial.SetFloat("_intensity", _intensity);
		glitchMaterial.SetTexture("_dispTex", displacementMap);
		if (glitchup > glitchupTime)
		{
			if (Random.value < 0.1f * _intensity)
			{
				glitchMaterial.SetFloat("flip_up", Random.Range(0f, 1f) * _intensity);
			}
			else
			{
				glitchMaterial.SetFloat("flip_up", 0f);
			}
			if (Random.value < 0.05f * _intensity)
			{
				glitchMaterial.EnableKeyword("INVERT");
			}
			else
			{
				glitchMaterial.DisableKeyword("INVERT");
			}
			glitchup = 0f;
			glitchupTime = Random.value / 10f;
		}
		if (glitchdown > glitchdownTime)
		{
			if (Random.value < 0.1f * _intensity)
			{
				glitchMaterial.SetFloat("flip_down", 1f - Random.Range(0f, 1f) * _intensity);
			}
			else
			{
				glitchMaterial.SetFloat("flip_down", 1f);
			}
			if (Random.value < 0.05f * _intensity)
			{
				glitchMaterial.EnableKeyword("INVERT");
			}
			else
			{
				glitchMaterial.DisableKeyword("INVERT");
			}
			glitchdown = 0f;
			glitchdownTime = Random.value / 10f;
		}
		if ((double)Random.value < 0.05 * (double)_intensity)
		{
			glitchMaterial.SetFloat("displace", Random.value * _intensity);
			glitchMaterial.SetFloat("scale", 1f - Random.value * _intensity);
			glitchMaterial.SetFloat("_aberration", num * _amplitude * _intensity);
		}
		else
		{
			glitchMaterial.SetFloat("displace", 0f);
		}
		Graphics.Blit(source, destination, glitchMaterial);
	}
}
