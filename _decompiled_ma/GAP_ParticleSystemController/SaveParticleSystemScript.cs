using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace GAP_ParticleSystemController;

public static class SaveParticleSystemScript
{
	public static void SaveVFX(GameObject prefabVFX, List<ParticleSystemOriginalSettings> psOriginalSettingsList)
	{
		string prefabFolder2018_ = GetPrefabFolder2018_3(prefabVFX);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = new FileStream(prefabFolder2018_ + "/OriginalSettings/" + prefabVFX.name + ".dat", FileMode.Create);
		binaryFormatter.Serialize(fileStream, psOriginalSettingsList);
		fileStream.Close();
		SaveNestedPrefab(prefabVFX);
		Debug.Log("Original Settings of '" + prefabVFX.name + "' saved to: " + prefabFolder2018_ + "/OriginalSettings");
	}

	public static List<ParticleSystemOriginalSettings> LoadVFX(GameObject prefabVFX)
	{
		string prefabFolder2018_ = GetPrefabFolder2018_3(prefabVFX);
		if (File.Exists(prefabFolder2018_ + "/OriginalSettings/" + prefabVFX.name + ".dat"))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = new FileStream(prefabFolder2018_ + "/OriginalSettings/" + prefabVFX.name + ".dat", FileMode.Open);
			new List<ParticleSystemOriginalSettings>();
			List<ParticleSystemOriginalSettings> result = binaryFormatter.Deserialize(fileStream) as List<ParticleSystemOriginalSettings>;
			fileStream.Close();
			return result;
		}
		Debug.Log("No saved VFX data found");
		return null;
	}

	public static bool CheckExistingFile(GameObject prefabVFX)
	{
		string prefabFolder2018_ = GetPrefabFolder2018_3(prefabVFX);
		if (prefabFolder2018_ != null)
		{
			if (File.Exists(prefabFolder2018_ + "/OriginalSettings/" + prefabVFX.name + ".dat"))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static string GetPrefabFolder(GameObject prefabVFX)
	{
		return null;
	}

	private static string GetPrefabFolder2018_3(GameObject prefabVFX)
	{
		return null;
	}

	public static void SaveNestedPrefab(GameObject prefab)
	{
	}
}
