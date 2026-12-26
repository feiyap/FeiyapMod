using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public static class ModEditorUtil
{
	public static bool IsValidClassName(string input)
	{
		string pattern = "^[a-zA-Z_]\\w*$";
		return Regex.IsMatch(input, pattern);
	}

	public static string ValidClassName(string input)
	{
		string text = Regex.Replace(input, "\\W", "");
		if (Regex.IsMatch(text, "^\\d"))
		{
			text = "_" + text;
		}
		return text;
	}

	public static string SerializeJson(object o)
	{
		return JsonHelper.FormatJson(JsonConvert.SerializeObject(o));
	}

	public static string ValidFolderName(string n)
	{
		if (n.IsNullOrEmpty())
		{
			return "";
		}
		char[] invalidPathChars = Path.GetInvalidPathChars();
		foreach (char c in invalidPathChars)
		{
			n.Replace(c.ToString(), "");
		}
		return n;
	}

	public static string ValidFileName(string n)
	{
		if (n.IsNullOrEmpty())
		{
			return "";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char c in invalidFileNameChars)
		{
			n.Replace(c.ToString(), "");
		}
		return n;
	}

	public static string LoadImage(string initialDir)
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = initialDir.Replace("/", "\\");
		openFileName.title = "Load Image";
		openFileName.filter = "PNG (*.png)\0*.png\0";
		openFileName.defExt = "png";
		if (FileDialogue.GetOpenFileName(openFileName))
		{
			return openFileName.file;
		}
		return "";
	}

	public static string LoadAudio(string initialDir)
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = initialDir.Replace("/", "\\");
		openFileName.title = "Load Audio";
		openFileName.filter = "WAV (*.wav)\0*.wav\0MP3 (*.mp3)\0*.mp3\0OGG (*.ogg)\0*.ogg\0";
		openFileName.defExt = "wav";
		if (FileDialogue.GetOpenFileName(openFileName))
		{
			return openFileName.file;
		}
		return "";
	}

	public static string SaveImage(string initialDir)
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = initialDir.Replace("/", "\\");
		openFileName.title = "Save Image";
		openFileName.filter = "PNG (*.png)\0*.png\0";
		openFileName.defExt = "png";
		if (FileDialogue.GetSaveFileName(openFileName))
		{
			return openFileName.file;
		}
		return "";
	}

	public static string GetDir(string Title)
	{
		IntPtr pidl = FileDialogue.SHBrowseForFolder(new OpenDialogDir
		{
			pszDisplayName = new string(new char[2000]),
			lpszTitle = Title
		});
		char[] array = new char[2000];
		for (int i = 0; i < 2000; i++)
		{
			array[i] = '\0';
		}
		FileDialogue.SHGetPathFromIDList(pidl, array);
		string text = new string(array);
		return text.Substring(0, text.IndexOf('\0'));
	}

	public static void CopyFile(string source, string dest, bool overwrite)
	{
		Uri uri = new Uri(source);
		Uri uri2 = new Uri(dest);
		if (!(uri == uri2))
		{
			File.Copy(source, dest, overwrite);
		}
	}

	public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive, bool overwrite)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceDir);
		if (!directoryInfo.Exists)
		{
			throw new DirectoryNotFoundException("Source directory not found: " + directoryInfo.FullName);
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		Directory.CreateDirectory(destinationDir);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string destFileName = Path.Combine(destinationDir, fileInfo.Name);
			try
			{
				fileInfo.CopyTo(destFileName, overwrite);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		if (recursive)
		{
			DirectoryInfo[] array = directories;
			foreach (DirectoryInfo directoryInfo2 in array)
			{
				string destinationDir2 = Path.Combine(destinationDir, directoryInfo2.Name);
				CopyDirectory(directoryInfo2.FullName, destinationDir2, recursive: true, overwrite);
			}
		}
	}

	public static string GetRelativePath(string filePath, string folderPath)
	{
		Uri uri = new Uri(filePath);
		return Uri.UnescapeDataString(new Uri(folderPath + Path.DirectorySeparatorChar).MakeRelativeUri(uri).ToString()).Replace("/", "\\");
	}

	public static List<string> GetKeyFromJObject(JObject jObject, string Schema)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, JToken> item in jObject)
		{
			if (!item.Key.StartsWith("_gdeSchema_") && (item.Value["_gdeSchema"] as JValue)?.Value<string>() == Schema)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static void gdataSet(this JObject jobject, string Key, string Field, JToken jToken)
	{
		if (!jobject.ContainsKey(Key))
		{
			jobject.Add(Key, new JObject());
		}
		jobject[Key][Field] = jToken;
	}

	public static JToken gdataGet(this JObject jobject, string Key, string Field)
	{
		if (!jobject.ContainsKey(Key) && jobject != ModEditorInfo.GameData)
		{
			jobject.Add(Key, new JObject());
		}
		if (jobject.ContainsKey(Key) && (jobject[Key] as JObject).ContainsKey(Field))
		{
			return jobject[Key][Field];
		}
		return null;
	}

	public static void gdataRemove(this JObject jobject, string Key, string Field)
	{
		if (!jobject.ContainsKey(Key))
		{
			jobject.Add(Key, new JObject());
		}
		(jobject[Key] as JObject).Remove(Field);
	}

	public static void SetEmpty(this TMP_Dropdown dropdown)
	{
		typeof(TMP_Dropdown).GetField("m_Value", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dropdown, -1);
	}

	public static void SetNoCallback(this Toggle toggle, bool value)
	{
		typeof(Toggle).GetMethod("Set", BindingFlags.Instance | BindingFlags.NonPublic, null, CallingConventions.Any, new Type[2]
		{
			typeof(bool),
			typeof(bool)
		}, null).Invoke(toggle, new object[2] { value, false });
	}

	public static JObject LoadGdataJson(string path, out bool success)
	{
		try
		{
			JObject result = JObject.Parse(File.ReadAllText(path));
			success = true;
			return result;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			success = false;
			return null;
		}
	}
}
