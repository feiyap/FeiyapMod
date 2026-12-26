using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace ChronoArkMod;

public class ModCollection
{
	public string Name;

	public List<string> ModIDs = new List<string>();

	public static List<ModCollection> Collections = new List<ModCollection>();

	public static string collectionPath;

	public static void Init()
	{
		collectionPath = Application.persistentDataPath + "/modcollections.json";
		if (File.Exists(collectionPath))
		{
			Collections = JsonConvert.DeserializeObject<List<ModCollection>>(File.ReadAllText(collectionPath));
			if (Collections == null)
			{
				Collections = new List<ModCollection>();
			}
		}
	}

	public static void Save()
	{
		collectionPath = Application.persistentDataPath + "/modcollections.json";
		string contents = JsonConvert.SerializeObject(Collections);
		File.WriteAllText(collectionPath, contents);
	}
}
