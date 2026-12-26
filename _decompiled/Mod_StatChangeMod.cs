using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class Mod_StatChangeMod
{
	public static XmlSerializer serializer = null;

	public static Mod_StatChange_Script_Main Main = new Mod_StatChange_Script_Main();

	public static string Path = Application.dataPath + "/StreamingAssets/Mod/StatChange.txt";

	public static void LoadFile()
	{
		try
		{
			if (File.Exists(Path))
			{
				FileStream fileStream = null;
				serializer = new XmlSerializer(typeof(Mod_StatChange_Script_Main));
				fileStream = new FileStream(Path, FileMode.Open);
				try
				{
					Main = (Mod_StatChange_Script_Main)serializer.Deserialize(fileStream);
					fileStream.Close();
					return;
				}
				catch
				{
					fileStream.Close();
					return;
				}
			}
		}
		catch
		{
		}
	}
}
