using System.Linq;
using UnityEngine;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class ParticleMeshLoader : ChronoArkAssetLoader
{
	public string RendererMeshFileName;

	public string ShapeMeshFileName;

	public Mesh RendererMesh;

	public Mesh ShapeMesh;

	public override void Load()
	{
		SetRendererMesh();
		SetShapeMesh();
	}

	public void SetRendererMesh()
	{
		if (RendererMesh == null)
		{
			if (!string.IsNullOrEmpty(RendererMeshFileName))
			{
				Mesh mesh = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<ParticleSystemRenderer>()).FirstOrDefault((ParticleSystemRenderer r) => r.mesh?.name == RendererMeshFileName)?.mesh;
				GetComponent<ParticleSystemRenderer>().mesh = mesh;
			}
		}
		else
		{
			GetComponent<ParticleSystemRenderer>().mesh = RendererMesh;
		}
	}

	public void SetShapeMesh()
	{
		if (ShapeMesh == null)
		{
			if (!string.IsNullOrEmpty(ShapeMeshFileName))
			{
				Mesh mesh = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<ParticleSystem>()).FirstOrDefault((ParticleSystem p) => p?.shape.mesh?.name == ShapeMeshFileName)?.shape.mesh;
				ParticleSystem.ShapeModule shape = GetComponent<ParticleSystem>().shape;
				shape.mesh = mesh;
			}
		}
		else
		{
			ParticleSystem.ShapeModule shape2 = GetComponent<ParticleSystem>().shape;
			shape2.mesh = ShapeMesh;
		}
	}
}
