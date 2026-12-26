using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using ChronoArkMod.ModData;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public class ModEditorInfo
{
	public struct ModEditorSaveTask
	{
		public string Key;

		public string Field;

		public bool NonGDE;

		public UnityAction Del;

		public string NewFilePath_part;

		public string FilePath;

		public void Invoke(ModEditorInfo info)
		{
			if (Del != null)
			{
				Del();
			}
			else
			{
				info.SaveFile(NewFilePath_part, FilePath);
			}
		}
	}

	private static JObject _GameData;

	public static Dictionary<string, List<string>> GameSchema_Key = new Dictionary<string, List<string>>();

	private static LocalizeDataPool _localizeDataPool;

	public string DirectoryPath;

	public bool Crash;

	public JObject BasicInfoDict = new JObject();

	public Dictionary<string, JObject> gdata_Add = new Dictionary<string, JObject>();

	public Dictionary<string, JObject> gdata_Replace = new Dictionary<string, JObject>();

	public Dictionary<string, ModEditorChangeDel> gdata_ModEditorJson = new Dictionary<string, ModEditorChangeDel>();

	public Dictionary<string, ModAudioElement> Audios = new Dictionary<string, ModAudioElement>();

	public bool LastBackUpis2;

	public List<ModEditorSaveTask> SaveTasks = new List<ModEditorSaveTask>();

	public JObject EditorConfigDict = new JObject();

	public Dictionary<string, byte[]> ProtectedFiles = new Dictionary<string, byte[]>();

	public LanguageSourceData LocalizationMainFile;

	public bool NeedReload;

	private List<Assembly> _assemblies;

	private Dictionary<Type, List<Type>> TypeCache = new Dictionary<Type, List<Type>>();

	public static JObject GameData
	{
		get
		{
			if (_GameData == null)
			{
				_GameData = ModEditorUtil.LoadGdataJson(Path.Combine(Application.streamingAssetsPath, "gdata.json"), out var _);
			}
			return _GameData;
		}
	}

	public static LocalizeDataPool localizeDataPool
	{
		get
		{
			if (_localizeDataPool == null)
			{
				_localizeDataPool = Resources.Load<LocalizeDataPool>("LocalizeDataPool");
			}
			return _localizeDataPool;
		}
	}

	public string ModID
	{
		get
		{
			if (BasicInfoDict.TryGetValue("id", out JToken value) && value is JValue)
			{
				return value.Value<string>();
			}
			return "";
		}
	}

	public string BasicInfoFilePath => Path.Combine(DirectoryPath, "ChronoArkMod.json");

	public string gdata_Add_Directory => Path.Combine(DirectoryPath, "gdata", "Add");

	public string gdata_Replace_Directory => Path.Combine(DirectoryPath, "gdata", "Replace");

	public string gdata_ModEditorJson_Directory => Path.Combine(DirectoryPath, "gdata", "ModEditorJson");

	public string Audios_Directory => Path.Combine(DirectoryPath, "Audio");

	public static string BackupFolder
	{
		get
		{
			string text = Path.Combine(ModManager.GetModRootFolder2(), "Backup");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public static string BackupFolder2
	{
		get
		{
			string text = Path.Combine(ModManager.GetModRootFolder2(), "Backup2");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public static string BackupFolder3
	{
		get
		{
			string text = Path.Combine(ModManager.GetModRootFolder2(), "Backup3");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public bool KeyIDWithModID
	{
		get
		{
			if (EditorConfigDict.ContainsKey("KeyIDWithModID"))
			{
				return EditorConfigDict["KeyIDWithModID"].Value<bool>();
			}
			EditorConfigDict["KeyIDWithModID"] = false;
			return false;
		}
		set
		{
			EditorConfigDict["KeyIDWithModID"] = value;
		}
	}

	public string EditorConfigPath => Path.Combine(DirectoryPath, "ChronoArkModEditor.json");

	public List<Assembly> assemblies
	{
		get
		{
			if (_assemblies == null)
			{
				_assemblies = new List<Assembly>();
				Directory.CreateDirectory(Path.Combine(DirectoryPath, "Assemblies"));
				Path.Combine(DirectoryPath, "Assemblies");
				FileInfo[] files = new DirectoryInfo(Path.Combine(DirectoryPath, "Assemblies")).GetFiles("*.dll");
				for (int i = 0; i < files.Length; i++)
				{
					Assembly item = Assembly.Load(File.ReadAllBytes(files[i].FullName));
					assemblies.Add(item);
				}
			}
			return _assemblies;
		}
	}

	public static List<string> GetGameKey(string Schema)
	{
		if (!GameSchema_Key.ContainsKey(Schema))
		{
			GameSchema_Key[Schema] = ModEditorUtil.GetKeyFromJObject(GameData, Schema);
		}
		return GameSchema_Key[Schema];
	}

	public ModEditorChangeDel GetDel(string key, string Field, bool Create = false)
	{
		foreach (KeyValuePair<string, ModEditorChangeDel> item in gdata_ModEditorJson)
		{
			ModEditorChangeDel value = item.Value;
			if (value != null && value.Match(key, Field))
			{
				return item.Value;
			}
		}
		if (Create)
		{
			string key2 = ModEditorUtil.ValidFileName(key) + "_" + Field + ".json";
			ModEditorChangeDel modEditorChangeDel = new ModEditorChangeDel();
			modEditorChangeDel.myKey = key;
			modEditorChangeDel.myField = Field;
			gdata_ModEditorJson[key2] = modEditorChangeDel;
			modEditorChangeDel.InitInEditor(this);
			return modEditorChangeDel;
		}
		return null;
	}

	public void DeleteDel(string key, string Field)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ModEditorChangeDel> item in gdata_ModEditorJson)
		{
			ModEditorChangeDel value = item.Value;
			if (value != null && value.Match(key, Field))
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			gdata_ModEditorJson[item2] = null;
		}
	}

	public void Loadgdata_Add()
	{
		gdata_Add.Clear();
		Directory.CreateDirectory(gdata_Add_Directory);
		DirectoryInfo directoryInfo = new DirectoryInfo(gdata_Add_Directory);
		bool flag = true;
		FileInfo[] files = directoryInfo.GetFiles("*.json");
		foreach (FileInfo fileInfo in files)
		{
			gdata_Add.TryAddOrUpdateValue(fileInfo.Name, ModEditorUtil.LoadGdataJson(fileInfo.FullName, out var success));
			if (!success)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			SetCrash();
		}
	}

	public void Savegdata_Add()
	{
		Directory.CreateDirectory(gdata_Add_Directory);
		try
		{
			Directory.Delete(gdata_Add_Directory, recursive: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		Directory.CreateDirectory(gdata_Add_Directory);
		foreach (KeyValuePair<string, JObject> item in gdata_Add)
		{
			if (item.Value == null || item.Value.Count == 0)
			{
				if (File.Exists(Path.Combine(gdata_Add_Directory, item.Key)))
				{
					File.Delete(Path.Combine(gdata_Add_Directory, item.Key));
				}
				continue;
			}
			try
			{
				File.WriteAllText(Path.Combine(gdata_Add_Directory, item.Key), ModEditorUtil.SerializeJson(item.Value));
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
	}

	public void LoadAudio()
	{
		Audios.Clear();
		Directory.CreateDirectory(Audios_Directory);
		DirectoryInfo directoryInfo = new DirectoryInfo(Audios_Directory);
		bool flag = true;
		FileInfo[] files = directoryInfo.GetFiles("*.json");
		foreach (FileInfo fileInfo in files)
		{
			ModAudioElement modAudioElement = null;
			try
			{
				modAudioElement = JsonConvert.DeserializeObject<ModAudioElement>(File.ReadAllText(fileInfo.FullName));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				flag = false;
			}
			if (modAudioElement != null)
			{
				Audios.TryAddOrUpdateValue(fileInfo.Name, modAudioElement);
			}
		}
		if (!flag)
		{
			SetCrash();
		}
	}

	public void SaveAudio()
	{
		Directory.CreateDirectory(Audios_Directory);
		try
		{
			Directory.Delete(Audios_Directory, recursive: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		Directory.CreateDirectory(Audios_Directory);
		foreach (KeyValuePair<string, ModAudioElement> audio in Audios)
		{
			if (audio.Value == null || audio.Value.Name.IsNullOrEmpty())
			{
				if (File.Exists(Path.Combine(Audios_Directory, audio.Key)))
				{
					File.Delete(Path.Combine(Audios_Directory, audio.Key));
				}
			}
			else
			{
				File.WriteAllText(Path.Combine(Audios_Directory, audio.Key), ModEditorUtil.SerializeJson(audio.Value));
			}
		}
	}

	public void Loadgdata_Replace()
	{
		gdata_Replace.Clear();
		Directory.CreateDirectory(gdata_Replace_Directory);
		DirectoryInfo directoryInfo = new DirectoryInfo(gdata_Replace_Directory);
		bool flag = true;
		FileInfo[] files = directoryInfo.GetFiles("*.json");
		foreach (FileInfo fileInfo in files)
		{
			gdata_Replace.TryAddOrUpdateValue(fileInfo.Name, ModEditorUtil.LoadGdataJson(fileInfo.FullName, out var success));
			if (!success)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			SetCrash();
		}
	}

	public void Savegdata_Replace()
	{
		Directory.CreateDirectory(gdata_Replace_Directory);
		try
		{
			Directory.Delete(gdata_Replace_Directory, recursive: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		Directory.CreateDirectory(gdata_Replace_Directory);
		foreach (KeyValuePair<string, JObject> item in gdata_Replace)
		{
			if (item.Value == null || item.Value.Count == 0)
			{
				if (File.Exists(Path.Combine(gdata_Replace_Directory, item.Key)))
				{
					File.Delete(Path.Combine(gdata_Replace_Directory, item.Key));
				}
			}
			else
			{
				File.WriteAllText(Path.Combine(gdata_Replace_Directory, item.Key), ModEditorUtil.SerializeJson(item.Value));
			}
		}
	}

	public void Loadgdata_ModEditorJson()
	{
		gdata_ModEditorJson.Clear();
		Directory.CreateDirectory(gdata_ModEditorJson_Directory);
		FileInfo[] files = new DirectoryInfo(gdata_ModEditorJson_Directory).GetFiles("*.json");
		foreach (FileInfo fileInfo in files)
		{
			ModEditorChangeDel value = JsonConvert.DeserializeObject<ModEditorChangeDel>(File.ReadAllText(fileInfo.FullName));
			gdata_ModEditorJson.TryAddOrUpdateValue(fileInfo.Name, value);
		}
	}

	public void Savegdata_ModEditorJson()
	{
		Directory.CreateDirectory(gdata_ModEditorJson_Directory);
		try
		{
			Directory.Delete(gdata_ModEditorJson_Directory, recursive: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		Directory.CreateDirectory(gdata_ModEditorJson_Directory);
		foreach (KeyValuePair<string, ModEditorChangeDel> item in gdata_ModEditorJson)
		{
			if (item.Value == null)
			{
				if (File.Exists(Path.Combine(gdata_ModEditorJson_Directory, item.Key)))
				{
					File.Delete(Path.Combine(gdata_ModEditorJson_Directory, item.Key));
				}
			}
			else
			{
				File.WriteAllText(Path.Combine(gdata_ModEditorJson_Directory, item.Key), ModEditorUtil.SerializeJson(item.Value));
			}
		}
	}

	public void Backup()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(DirectoryPath);
		Directory.CreateDirectory(Path.Combine(BackupFolder, directoryInfo.Name));
		Directory.Delete(Path.Combine(BackupFolder, directoryInfo.Name), recursive: true);
		ModEditorUtil.CopyDirectory(DirectoryPath, Path.Combine(BackupFolder, directoryInfo.Name), recursive: true, overwrite: true);
	}

	public void Backup2()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(DirectoryPath);
		Directory.CreateDirectory(Path.Combine(BackupFolder2, directoryInfo.Name));
		Directory.Delete(Path.Combine(BackupFolder2, directoryInfo.Name), recursive: true);
		ModEditorUtil.CopyDirectory(DirectoryPath, Path.Combine(BackupFolder2, directoryInfo.Name), recursive: true, overwrite: true);
	}

	public void Backup3()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(DirectoryPath);
		Directory.CreateDirectory(Path.Combine(BackupFolder3, directoryInfo.Name));
		Directory.Delete(Path.Combine(BackupFolder3, directoryInfo.Name), recursive: true);
		ModEditorUtil.CopyDirectory(DirectoryPath, Path.Combine(BackupFolder3, directoryInfo.Name), recursive: true, overwrite: true);
	}

	public void Load()
	{
		try
		{
			Directory.CreateDirectory(DirectoryPath);
			string json = File.ReadAllText(BasicInfoFilePath);
			BasicInfoDict = JObject.Parse(json);
			if (File.Exists(EditorConfigPath))
			{
				string json2 = File.ReadAllText(EditorConfigPath);
				EditorConfigDict = JObject.Parse(json2);
			}
			LoadProtectedFiles();
			Loadgdata_Add();
			Loadgdata_Replace();
			Loadgdata_ModEditorJson();
			LoadAudio();
			LoadLocalizationMain();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			SetCrash();
		}
		Backup();
		NowLoadMod();
	}

	public ModEditorInfo(string directoryPath)
	{
		DirectoryPath = directoryPath;
		Load();
	}

	public static ModEditorInfo CreateNew(string Modid)
	{
		string text = ModEditorUtil.ValidFolderName(Modid);
		if (text.IsNullOrEmpty())
		{
			text = UnityEngine.Random.Range(0, 1000000).ToString();
		}
		string text2 = Path.Combine(ModManager.GetModRootFolder2(), text);
		if (Path.GetDirectoryName(text2).PathFix() != ModManager.GetModRootFolder2())
		{
			text = UnityEngine.Random.Range(0, 1000000).ToString();
			text2 = Path.Combine(ModManager.GetModRootFolder2(), text);
		}
		Directory.CreateDirectory(text2);
		File.WriteAllText(Path.Combine(text2, "ChronoArkMod.json"), ModEditorUtil.SerializeJson(new JObject { ["id"] = Modid }));
		ModInfo modInfo = ModManager.ReadModInfoFromDirectory(text2);
		if (modInfo != null)
		{
			ModManager.Mods[modInfo.id] = modInfo;
		}
		return new ModEditorInfo(text2);
	}

	public void SaveFile(string NewFilePath_part, string FilePath)
	{
		if (!string.IsNullOrEmpty(NewFilePath_part) && !string.IsNullOrEmpty(FilePath))
		{
			string text = Path.Combine(DirectoryPath, "Assets", NewFilePath_part);
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			ModEditorUtil.CopyFile(FilePath, text, overwrite: true);
		}
	}

	public void NowLoadMod()
	{
		try
		{
			foreach (ModInfo allMod in ModManager.AllMods)
			{
				allMod.gdeinfo.Replace.Remove(GDEItemKeys.Preset_BattleTestPreset2);
				allMod.gdeinfo.Replace.Remove(GDEItemKeys.EnemyQueue_TestQueue);
			}
			ModInfo modInfo = ModManager.ReadModInfoFromDirectory(DirectoryPath);
			ModInfo modInfo2 = ModManager.getModInfo(modInfo.id);
			if (modInfo2 != null)
			{
				ModManager.UnLoadMod(modInfo2);
			}
			if (!ModManager.EnabledMods.Contains(modInfo.id))
			{
				ModManager.EnabledMods.Add(modInfo.id);
			}
			if (modInfo != null)
			{
				ModManager.Mods[modInfo.id] = modInfo;
			}
			List<string> failedMods = ModManager.ModStatChanged();
			ShowFailHint(failedMods);
			foreach (ModEditorChangeDel value in gdata_ModEditorJson.Values)
			{
				value?.InitInEditor(this);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			SetCrash();
		}
	}

	private void ShowFailHint(List<string> FailedMods)
	{
		string text = "";
		foreach (string FailedMod in FailedMods)
		{
			string text2 = ModManager.getModInfo(FailedMod)?.Title;
			text = text + text2 + "[" + FailedMod + "]\n";
		}
		if (!text.IsNullOrEmpty())
		{
			ModEditorV2.instance?.confirmUI.Init("Fail to Load", text, null);
		}
	}

	public void SetCrash()
	{
		Crash = true;
		Debug.Log("ModEditor Crash");
		ModEditorV2.instance?.UpdateInfo();
	}

	public void Save(bool HotUpdate = false)
	{
		if (LastBackUpis2)
		{
			LastBackUpis2 = false;
			Backup3();
		}
		else
		{
			LastBackUpis2 = true;
			Backup2();
		}
		try
		{
			SaveTasks.ForEach(delegate(ModEditorSaveTask t)
			{
				t.Invoke(this);
			});
			SaveTasks.Clear();
			if (HotUpdate)
			{
				HotUpdateAssemblies();
				NeedReload = true;
			}
			Directory.CreateDirectory(DirectoryPath);
			if (BasicInfoDict != null && BasicInfoDict.Count != 0)
			{
				File.WriteAllText(BasicInfoFilePath, ModEditorUtil.SerializeJson(BasicInfoDict));
			}
			if (EditorConfigDict != null && EditorConfigDict.Count != 0)
			{
				File.WriteAllText(EditorConfigPath, ModEditorUtil.SerializeJson(EditorConfigDict));
			}
			Savegdata_Add();
			Savegdata_Replace();
			Savegdata_ModEditorJson();
			SaveAudio();
			SaveLocalizationMain();
			SaveProtectedFiles();
			GC.Collect();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			SetCrash();
		}
		if (!HotUpdate)
		{
			NowLoadMod();
		}
	}

	public void OpenModFolder()
	{
		Application.OpenURL("file:///" + DirectoryPath);
	}

	public void LoadProtectedFiles()
	{
		ProtectedFiles.Clear();
		if (!EditorConfigDict.ContainsKey("ProtectedFiles") || !(EditorConfigDict["ProtectedFiles"] is JArray jArray))
		{
			return;
		}
		foreach (JToken item in jArray)
		{
			string text = (item as JValue)?.Value<string>();
			if (text.IsNullOrEmpty())
			{
				continue;
			}
			try
			{
				string path = Path.Combine(DirectoryPath, text).PathFix();
				if (File.Exists(path))
				{
					byte[] value = File.ReadAllBytes(path);
					ProtectedFiles[text] = value;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.Log(text);
			}
		}
	}

	public void SaveProtectedFiles()
	{
		foreach (KeyValuePair<string, byte[]> protectedFile in ProtectedFiles)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(protectedFile.Key);
				Directory.CreateDirectory(Path.Combine(DirectoryPath, directoryName));
				File.WriteAllBytes(Path.Combine(DirectoryPath, protectedFile.Key).PathFix(), protectedFile.Value);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.Log(protectedFile.Key);
			}
		}
	}

	public void LoadLocalizationMain()
	{
		LocalizationMainFile = UnityEngine.Object.Instantiate(Resources.Load<LanguageSourceAsset>("LangSystemDB")).SourceData;
		LocalizationMainFile.OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Empty;
		Directory.CreateDirectory(Path.Combine(DirectoryPath, "Localization"));
		string path = Path.Combine(DirectoryPath, "Localization", "LangSystemDB.csv");
		if (File.Exists(path))
		{
			try
			{
				string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
				LocalizationMainFile.Import_CSV(string.Empty, cSVstring);
				return;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return;
			}
		}
		try
		{
			string cSVstring2 = "Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]\n";
			LocalizationMainFile.Import_CSV(string.Empty, cSVstring2);
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
	}

	public void SaveLocalizationMain()
	{
		if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
		{
			Directory.CreateDirectory(Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Localization"));
			try
			{
				string path = Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Localization", "LangSystemDB.csv");
				string contents = LocalizationMainFile.Export_CSV("");
				File.WriteAllText(path, contents);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	public void HotUpdateAssemblies()
	{
		_assemblies = null;
		TypeCache.Clear();
		CSProjectManager.HotUpdate();
	}

	public List<Type> GetScripts(Type Base)
	{
		if (!TypeCache.ContainsKey(Base))
		{
			List<Type> list = new List<Type>();
			foreach (Assembly assembly in assemblies)
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (type.IsSubclassOf(Base))
					{
						list.Add(type);
					}
				}
			}
			TypeCache[Base] = list;
		}
		return TypeCache[Base];
	}

	public List<Type> GetScripts<T>()
	{
		return GetScripts(typeof(T));
	}

	public List<Type> GetScripts<T>(params Type[] Except)
	{
		List<Type> scripts = GetScripts<T>();
		List<Type> list = new List<Type>();
		list.AddRange(scripts);
		foreach (Type item in scripts)
		{
			foreach (Type type in Except)
			{
				if (GetScripts(type).Contains(item))
				{
					list.Remove(item);
					break;
				}
			}
			if (item.Namespace.IsNullOrEmpty())
			{
				list.Remove(item);
			}
		}
		return list;
	}
}
