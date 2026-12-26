using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ChronoArkMod.ModData;
using ChronoArkMod.ModEditor.CSProject;
using ChronoArkMod.ModEditor.Console;
using ChronoArkMod.Plugin;
using GameDataEditor;
using Newtonsoft.Json;
using TileTypes;
using UnityEngine;

namespace ChronoArkMod;

public static class ModManager
{
	public class ModSettingSave
	{
		public List<string> enabled_Mods = new List<string>();
	}

	public class ModCollectionSave
	{
		public List<ModCollection> modCollections = new List<ModCollection>();
	}

	public static List<string> EnabledMods = new List<string>();

	public static List<string> LoadedMods = new List<string>();

	internal static Dictionary<string, ModInfo> Mods = new Dictionary<string, ModInfo>();

	public static string configPath;

	public const string mod_filename = "ChronoArkMod.json";

	public static List<string> AllModIDs => Mods.Keys.ToList();

	public static List<ModInfo> AllMods => Mods.Values.ToList();

	public static string GameDataPath => Application.dataPath;

	public static ModInfo getModInfo(string id)
	{
		Mods.TryGetValue(id, out var value);
		return value;
	}

	public static void Init()
	{
		if (ConsoleManager.ReadConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.GameStarting))
		{
			ConsoleManager.CreateConsole();
		}
		configPath = Application.persistentDataPath + "/modsettings.json";
		Mods = new Dictionary<string, ModInfo>();
		LoadedMods = new List<string>();
		EnabledMods = new List<string>();
		try
		{
			UpdateModList();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.Log("Fail to Update Mod List");
		}
		LoadAllEnabledAtStarting();
		MakeSaveType();
	}

	public static void LoadAllEnabledAtStarting()
	{
		List<string> list = new List<string>();
		list.AddRange(LoadedMods);
		foreach (string item in list)
		{
			UnLoadMod(Mods[item]);
		}
		ModUI.FailedAtStarting.Clear();
		foreach (string enabledMod in EnabledMods)
		{
			if (!LoadMod(Mods[enabledMod]))
			{
				ModUI.FailedAtStarting.Add(enabledMod);
			}
		}
	}

	public static void UpdateModList()
	{
		Mods.Clear();
		EnabledMods.Clear();
		Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, "Mod"));
		ReadWorkShopMods();
		ReadLocalMods();
		if (File.Exists(configPath))
		{
			ModSettingSave modSettingSave = JsonConvert.DeserializeObject<ModSettingSave>(File.ReadAllText(configPath));
			EnabledMods.Clear();
			EnabledMods.AddRange(modSettingSave.enabled_Mods);
			foreach (string enabled_Mod in modSettingSave.enabled_Mods)
			{
				if (!Mods.ContainsKey(enabled_Mod))
				{
					EnabledMods.Remove(enabled_Mod);
				}
			}
		}
		SaveModSettings();
	}

	public static string GetModRootFolder()
	{
		return CheckDirectory(Application.dataPath + "/StreamingAssets/Mod").PathFix();
	}

	public static string GetModRootFolder2()
	{
		return CheckDirectory(string.Concat(Directory.GetParent(Application.dataPath), "/Mod")).PathFix();
	}

	public static string GetWorkShopFolder()
	{
		string text = GameDataPath.PathFix().Replace("common/Chrono Ark/ChronoArk_Data", "workshop/content/1188930");
		Directory.CreateDirectory(text);
		return text;
	}

	private static string CheckDirectory(string path)
	{
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		return path.PathFix();
	}

	private static void ReadLocalMods()
	{
		try
		{
			string[] directories = Directory.GetDirectories(GetModRootFolder());
			string[] directories2 = Directory.GetDirectories(GetModRootFolder2());
			List<string> list = new List<string>();
			list.AddRange(directories);
			list.AddRange(directories2);
			foreach (string item in list)
			{
				ModInfo modInfo = ReadModInfoFromDirectory(item);
				if (modInfo != null)
				{
					Mods[modInfo.id] = modInfo;
				}
			}
		}
		catch
		{
		}
	}

	public static ModInfo ReadModInfoFromDirectory(string directory)
	{
		string path = Path.Combine(directory, "ChronoArkMod.json");
		if (File.Exists(path))
		{
			ModInfo modInfo = ReadModInfo(path);
			if (modInfo != null)
			{
				if (modInfo.id.IsNullOrEmpty())
				{
					modInfo.id = new DirectoryInfo(directory).Name;
				}
				modInfo.DirectoryName = directory;
				modInfo.ReadModSetting();
			}
			return modInfo;
		}
		return null;
	}

	public static void ReadWorkShopMods()
	{
		try
		{
			string[] directories = Directory.GetDirectories(GetWorkShopFolder());
			for (int i = 0; i < directories.Length; i++)
			{
				ModInfo modInfo = ReadModInfoFromDirectory(directories[i]);
				if (modInfo != null)
				{
					modInfo.FromWorkShop = true;
					Mods[modInfo.id] = modInfo;
				}
			}
		}
		catch
		{
		}
	}

	public static ModInfo ReadModInfo(string configPath)
	{
		ModInfo modInfo = ModInfo.Deserialize(File.ReadAllText(configPath));
		modInfo.DirectoryName = Path.GetDirectoryName(configPath);
		return modInfo;
	}

	public static bool LoadMod(ModInfo modInfo)
	{
		Debug.Log("Start loading mod " + modInfo.id);
		try
		{
			if (LoadedMods.Contains(modInfo.id))
			{
				throw new Exception($"Mod named {modInfo.id} is already loaded.");
			}
			modInfo.Load();
			LoadedMods.Add(modInfo.id);
			foreach (ChronoArkPlugin plugin in modInfo.assemblyInfo.Plugins)
			{
				plugin.OnModLoaded();
			}
			Debug.Log(modInfo.id + " Loaded");
			return true;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			Debug.Log("Fail to load " + modInfo.id);
			UnLoadMod(modInfo);
			return false;
		}
	}

	public static void UnLoadMod(ModInfo modInfo)
	{
		Debug.Log("Start unloading mod " + modInfo.id);
		modInfo.UnLoad();
		LoadedMods.Remove(modInfo.id);
	}

	public static bool IsModEnabled(string modId)
	{
		return EnabledMods.Contains(modId);
	}

	public static void SetModEnabled(string modId, bool isEnabled)
	{
		if (isEnabled)
		{
			if (IsModEnabled(modId))
			{
				Debug.LogWarning("Mod " + modId.ToString() + " is being enabled a second time.");
			}
			else
			{
				EnabledMods.Add(modId);
			}
		}
		else
		{
			EnabledMods.Remove(modId);
		}
	}

	public static void CheckEnabled(out bool needReLoadAll, out bool needRestart, out bool invalid)
	{
		needReLoadAll = false;
		needRestart = false;
		foreach (string enabledMod in EnabledMods)
		{
			if (Mods[enabledMod].NeedReloadAllWhenEnabled)
			{
				needReLoadAll = true;
			}
		}
		foreach (string enabledMod2 in EnabledMods)
		{
			if (Mods[enabledMod2].NeedRestartWhenEnabled && (!LoadedMods.Contains(enabledMod2) | needReLoadAll))
			{
				needRestart = true;
			}
		}
		invalid = false;
		for (int i = 0; i < EnabledMods.Count; i++)
		{
			List<string> dependencies = Mods[EnabledMods[i]].Dependencies;
			if (dependencies == null)
			{
				continue;
			}
			foreach (string item in dependencies)
			{
				bool flag = true;
				for (int j = 0; j < i; j++)
				{
					if (item == EnabledMods[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					invalid = true;
					break;
				}
			}
			if (invalid)
			{
				break;
			}
		}
	}

	public static void SaveModSettings(bool SaveFromEntry = true)
	{
		string contents = JsonConvert.SerializeObject(new ModSettingSave
		{
			enabled_Mods = EnabledMods
		});
		File.WriteAllText(configPath, contents);
		foreach (ModInfo value in Mods.Values)
		{
			if (!SaveFromEntry)
			{
				value.SettingsToEntries();
			}
			value.SaveSetting();
			foreach (ChronoArkPlugin plugin in value.assemblyInfo.Plugins)
			{
				plugin.OnModSettingUpdate();
			}
		}
	}

	public static List<string> ModStatChanged(bool needreloadall = false)
	{
		List<string> list = new List<string>();
		list.AddRange(LoadedMods);
		foreach (string item in list)
		{
			if (!EnabledMods.Contains(item) || needreloadall)
			{
				UnLoadMod(Mods[item]);
			}
		}
		List<string> list2 = new List<string>();
		foreach (string enabledMod in EnabledMods)
		{
			if ((!list.Contains(enabledMod) || needreloadall) && !LoadMod(Mods[enabledMod]))
			{
				list2.Add(enabledMod);
			}
		}
		try
		{
			UpdateModInfo();
			UIManager.inst.Version.text = Application.version;
			if (LoadedMods.Count > 0)
			{
				UIManager.inst.Version.text += $"\nwith mod({LoadedMods.Count})";
			}
		}
		catch
		{
		}
		return list2;
	}

	public static Type GetType(string NameSpacePrefix, string typename)
	{
		if (string.IsNullOrEmpty(typename))
		{
			return null;
		}
		Type type = typeof(SaveManager).Assembly.GetType(NameSpacePrefix + typename);
		if (type == null)
		{
			type = Type.GetType(typename);
		}
		return type;
	}

	public static Type GetType(string typename)
	{
		if (string.IsNullOrEmpty(typename))
		{
			return null;
		}
		return GetType("", typename);
	}

	public static void MakeSaveType()
	{
		List<Type> list = new List<Type>();
		list.AddRange(typeof(SaveManager).Assembly.GetTypes());
		foreach (string loadedMod in LoadedMods)
		{
			foreach (Assembly value in Mods[loadedMod].assemblyInfo.Assemblies.Values)
			{
				list.AddRange(value.GetTypes());
			}
		}
		List<Type> list2 = list.Where((Type t) => t.BaseType == typeof(Passive_Char) || t.BaseType == typeof(EquipBase) || t.BaseType == typeof(ItemEnchant) || t.BaseType == typeof(EquipCurse) || t.BaseType == typeof(BaseEventClass) || t.BaseType == typeof(TileType) || t.BaseType == typeof(SpecialRule) || t.BaseType == typeof(Boss) || t.BaseType == typeof(Border) || t.BaseType == typeof(ItemEvent) || t.BaseType == typeof(BlockEvent) || t.BaseType == typeof(RandomEventBaseScript) || t.BaseType == typeof(Stat) || t.BaseType == typeof(ItemBase) || t.BaseType == typeof(CustomValue)).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			if (list2[num].Name == "Buff" || list2[num].Name == "EquipBase" || list2[num].Name == "Skill_Extended")
			{
				list2.RemoveAt(num);
				num--;
			}
		}
		foreach (string loadedMod2 in LoadedMods)
		{
			foreach (ModDefinition modDefinition in Mods[loadedMod2].assemblyInfo.ModDefinitions)
			{
				foreach (Type item in modDefinition.ExtraSaveType)
				{
					if (item != null && !list2.Contains(item))
					{
						list2.Add(item);
					}
				}
			}
		}
		if (SaveManager.savemanager != null)
		{
			SaveManager.savemanager.PassiveCharTypes = list2.ToArray();
		}
	}

	public static void UpdateModInfo()
	{
		foreach (string loadedMod in LoadedMods)
		{
			Mods[loadedMod].UpdateModInfo();
		}
		MakeSaveType();
		GDEDataManager.BuildDataKeysBySchemaList();
		if (SaveManager.savemanager != null)
		{
			SaveManager.savemanager.StartCoroutine(DataBaseInit());
		}
		else
		{
			PlayData.DataBaseInit();
		}
	}

	public static IEnumerator DataBaseInit()
	{
		PlayData.DataBaseInit();
		yield return null;
	}

	public static bool IsModAddedGDE(string dataKey)
	{
		foreach (string loadedMod in LoadedMods)
		{
			if (getModInfo(loadedMod).gdeinfo.Added.Contains(dataKey))
			{
				return true;
			}
		}
		return false;
	}
}
