using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class EnchantedMeshApply : MonoBehaviour
{
	public Transform EnchantPoint;

	public Material EnchantMaterial;

	private List<Material> rendererMaterials = new List<Material>();

	private MeshRenderer[] meshRenderers;

	private void Start()
	{
		rendererMaterials.Clear();
		meshRenderers = GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] array = meshRenderers;
		foreach (MeshRenderer meshRenderer in array)
		{
			bool flag = false;
			Material[] sharedMaterials = meshRenderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				rendererMaterials.Add(material);
				if (material == EnchantMaterial)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				rendererMaterials.Add(EnchantMaterial);
				meshRenderer.sharedMaterials = rendererMaterials.ToArray();
			}
		}
	}

	private void Update()
	{
		MeshRenderer[] array = meshRenderers;
		foreach (MeshRenderer meshRenderer in array)
		{
			Material[] array2 = meshRenderer.sharedMaterials;
			if (Application.isPlaying)
			{
				array2 = meshRenderer.materials;
			}
			Material[] array3 = array2;
			foreach (Material obj in array3)
			{
				obj.SetVector("_EnchantPoint", EnchantPoint.position);
				obj.SetFloat("_DistanceOffsetScale", EnchantPoint.transform.localScale.x);
			}
		}
	}
}
