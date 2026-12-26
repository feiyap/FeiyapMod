using UnityEngine;

namespace Mewlist;

[RequireComponent(typeof(MassiveClouds))]
public class MassiveCloudsMaterialExporter : MonoBehaviour
{
	private MassiveClouds MassiveClouds => GetComponent<MassiveClouds>();

	public void SaveToMaterial(string path)
	{
	}
}
