using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class ParticleSystemTrailMaterialLoader : ChronoArkAssetLoader
{
	public string ShaderName;

	public List<string> ColorNames;

	public List<Color> Colors;

	public List<string> VectorNames;

	public List<Vector4> Vectors;

	public List<string> FloatNames;

	public List<float> Floats;

	public List<string> TextureNames;

	public List<Texture> Textures;

	public List<string> TextureFileNames;

	public List<Vector2> TextureOffsets;

	public List<Vector2> TextureScales;

	internal Material material2;

	public override void Load()
	{
		if (material2 == null || material2.shader.name == "Hidden/InternalErrorShader")
		{
			material2 = GetMaterial();
			GetComponent<ParticleSystemRenderer>().trailMaterial = material2;
		}
	}

	public Material GetMaterial()
	{
		Shader shader = GetShader();
		if (shader == null)
		{
			return null;
		}
		Material material = new Material(shader);
		int i;
		for (i = 0; i < TextureNames.Count; i++)
		{
			if (Textures[i] == null)
			{
				Texture value = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<ParticleSystemRenderer>()).Where(delegate(ParticleSystemRenderer r)
				{
					Material trailMaterial = r.trailMaterial;
					return trailMaterial != null && trailMaterial.HasProperty(TextureNames[i]);
				}).Select(delegate(ParticleSystemRenderer r)
				{
					Material trailMaterial = r.trailMaterial;
					return (trailMaterial == null) ? null : trailMaterial.GetTexture(TextureNames[i]);
				})
					.FirstOrDefault((Texture t) => ((t != null) ? t.name : null) == TextureFileNames[i]);
				material.SetTexture(TextureNames[i], value);
				material.SetTextureOffset(TextureNames[i], TextureOffsets[i]);
				material.SetTextureScale(TextureNames[i], TextureScales[i]);
			}
			else
			{
				material.SetTexture(TextureNames[i], Textures[i]);
			}
		}
		for (int num = 0; num < ColorNames.Count; num++)
		{
			material.SetColor(ColorNames[num], Colors[num]);
		}
		for (int num2 = 0; num2 < VectorNames.Count; num2++)
		{
			material.SetVector(VectorNames[num2], Vectors[num2]);
		}
		for (int num3 = 0; num3 < FloatNames.Count; num3++)
		{
			material.SetFloat(FloatNames[num3], Floats[num3]);
		}
		return material;
	}

	public Shader GetShader()
	{
		Shader shader = Shader.Find(ShaderName);
		if (shader == null)
		{
			Debug.Log(GameObjects.Count);
			shader = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<ParticleSystemRenderer>()).Select(delegate(ParticleSystemRenderer r)
			{
				Material trailMaterial = r.trailMaterial;
				return (trailMaterial == null) ? null : trailMaterial.shader;
			}).FirstOrDefault((Shader s) => ((s != null) ? s.name : null) == ShaderName);
		}
		return shader;
	}
}
