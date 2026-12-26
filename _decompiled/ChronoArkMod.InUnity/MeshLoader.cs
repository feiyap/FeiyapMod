using System.Linq;
using UnityEngine;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class MeshLoader : ChronoArkAssetLoader
{
	public string MeshFileName;

	public Mesh RendererMesh;

	public override void Load()
	{
		SetMesh();
	}

	public void SetMesh()
	{
		if (RendererMesh == null)
		{
			if (!string.IsNullOrEmpty(MeshFileName))
			{
				Mesh mesh = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<MeshFilter>()).FirstOrDefault((MeshFilter r) => r.mesh.name == MeshFileName)?.mesh;
				GetComponent<MeshFilter>().mesh = mesh;
			}
		}
		else
		{
			GetComponent<MeshFilter>().mesh = RendererMesh;
		}
	}
}
