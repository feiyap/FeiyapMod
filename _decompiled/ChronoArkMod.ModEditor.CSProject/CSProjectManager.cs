using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using ChronoArkMod.ModEditor.Console;
using I2.Loc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ChronoArkMod.ModEditor.CSProject;

public static class CSProjectManager
{
	public static string ChronoArkPath = Path.Combine(Application.dataPath, "Managed").PathFix();

	private static string _MSBuildPath;

	private static string _dnSpyPath;

	private static string _ConsoleConfig;

	public static List<Process> Processes = new List<Process>();

	public static string ProjectMainFolder
	{
		get
		{
			string text = Path.Combine(ModManager.GetModRootFolder2(), "Mod Projects");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public static string ConfigPath => Path.Combine(Application.persistentDataPath, "ModEditorConfig.json");

	public static string MSBuildPath
	{
		get
		{
			if (_MSBuildPath == null)
			{
				ReadConfig();
			}
			return _MSBuildPath;
		}
		set
		{
			_MSBuildPath = value;
			SetConfig();
		}
	}

	public static string dnSpyPath
	{
		get
		{
			if (_dnSpyPath == null)
			{
				ReadConfig();
			}
			return _dnSpyPath;
		}
		set
		{
			_dnSpyPath = value;
			SetConfig();
		}
	}

	public static string ConsoleConfig
	{
		get
		{
			if (_ConsoleConfig == null)
			{
				ReadConfig();
			}
			return _ConsoleConfig;
		}
		set
		{
			_ConsoleConfig = value;
			SetConfig();
		}
	}

	public static string NowCSProjectPath
	{
		get
		{
			string result = "";
			try
			{
				if (ModEditorV2.instance != null && ModEditorV2.instance.info != null && ModEditorV2.instance.info.EditorConfigDict.ContainsKey("CSProjectPath"))
				{
					result = ModEditorV2.instance.info.EditorConfigDict["CSProjectPath"].Value<string>();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return result;
		}
	}

	public static string NowAssemblyName
	{
		get
		{
			string result = "";
			try
			{
				if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
				{
					result = ModEditorV2.instance.info.EditorConfigDict["AssemblyName"].Value<string>();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return result;
		}
	}

	public static string NowNamespace
	{
		get
		{
			string result = "";
			try
			{
				if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
				{
					result = ModEditorV2.instance.info.EditorConfigDict["Namespace"].Value<string>();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return result;
		}
	}

	public static string NowModItemKeysPath
	{
		get
		{
			string result = "";
			try
			{
				if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
				{
					result = ModEditorV2.instance.info.EditorConfigDict["ModItemKeysPath"].Value<string>();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return result;
		}
	}

	public static string NowTempAssemblyName
	{
		get
		{
			string result = "";
			try
			{
				if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
				{
					result = ModEditorV2.instance.info.EditorConfigDict["TempAssemblyName"].Value<string>();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return result;
		}
	}

	public static void SetConfig()
	{
		Dictionary<string, string> o = new Dictionary<string, string>
		{
			["MSBuildPath"] = _MSBuildPath ?? "",
			["dnSpyPath"] = _dnSpyPath ?? "",
			["ConsoleConfig"] = _ConsoleConfig ?? ""
		};
		File.WriteAllText(ConfigPath, ModEditorUtil.SerializeJson(o));
	}

	public static void ReadConfig()
	{
		try
		{
			if (File.Exists(ConfigPath))
			{
				Dictionary<string, string>? dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(ConfigPath));
				dictionary.TryGetValue("MSBuildPath", out _MSBuildPath);
				dictionary.TryGetValue("dnSpyPath", out _dnSpyPath);
				dictionary.TryGetValue("ConsoleConfig", out _ConsoleConfig);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
		if (_MSBuildPath == null)
		{
			_MSBuildPath = "";
		}
		if (_dnSpyPath == null)
		{
			_dnSpyPath = "";
		}
		if (_ConsoleConfig == null)
		{
			_ConsoleConfig = "";
			_ConsoleConfig += $"[{LogType.Log}ShowLog]";
			_ConsoleConfig += $"[{LogType.Assert}ShowLog]";
			_ConsoleConfig += $"[{LogType.Warning}ShowLog]";
			_ConsoleConfig += $"[{LogType.Error}ShowLog]";
			_ConsoleConfig += $"[{LogType.Exception}ShowLog]";
			_ConsoleConfig += $"[{LogType.Exception}ShowStackTrace]";
		}
		SetConfig();
	}

	public static void CreateCSProject()
	{
		if (ModEditorV2.instance != null && ModEditorV2.instance.info != null)
		{
			string text = ModEditorV2.instance?.info?.BasicInfoDict["id"]?.Value<string>();
			if (!string.IsNullOrEmpty(text))
			{
				text = ModEditorUtil.ValidClassName(text);
				ModEditorV2.instance.info.EditorConfigDict["CSProjectPath"] = Path.Combine(text, text + ".csproj");
				ModEditorV2.instance.info.EditorConfigDict["AssemblyName"] = text;
				ModEditorV2.instance.info.EditorConfigDict["Namespace"] = text;
				Directory.CreateDirectory(Path.Combine(ProjectMainFolder, text));
				string basic = CSProjectStrings.Basic;
				basic = basic.Replace("*****MODITEMKEYS*****", text + "_ModItemKeys.cs");
				basic = basic.Replace("******CHRONOARK*****", ChronoArkPath);
				ModEditorV2.instance.info.EditorConfigDict["ModItemKeysPath"] = text + "_ModItemKeys.cs";
				File.WriteAllText(Path.Combine(ProjectMainFolder, NowCSProjectPath), basic);
				string modDefinitionTemplate = CSProjectStrings.ModDefinitionTemplate;
				modDefinitionTemplate = modDefinitionTemplate.Replace("*****NAMESPACE*****", text);
				modDefinitionTemplate = modDefinitionTemplate.Replace("*****TYPENAME*****", text + "_ModDefinition");
				File.WriteAllText(Path.Combine(ProjectMainFolder, text, text + "_ModDefinition.cs"), modDefinitionTemplate);
				string pluginTemplate = CSProjectStrings.PluginTemplate;
				pluginTemplate = pluginTemplate.Replace("*****NAMESPACE*****", text);
				pluginTemplate = pluginTemplate.Replace("*****TYPENAME*****", text + "_Plugin");
				File.WriteAllText(Path.Combine(ProjectMainFolder, text, text + "_Plugin.cs"), pluginTemplate);
			}
		}
	}

	public static void HotUpdate()
	{
		UpdateCSProject();
		Compile();
	}

	public static void KillProcess()
	{
		ConsoleManager.DestroyConsole();
		Processes.ForEach(delegate(Process p)
		{
			p?.Kill();
		});
	}

	public static void Compile()
	{
		if (!MSBuildPath.IsNullOrEmpty() && !NowCSProjectPath.IsNullOrEmpty())
		{
			Process process = Process.Start(MSBuildPath, "\"" + Path.Combine(ProjectMainFolder, NowCSProjectPath) + "\"");
			Processes.Add(process);
			Job.instance.AddProcess(process.Handle);
		}
	}

	public static IEnumerator CopyAssembly()
	{
		if (!MSBuildPath.IsNullOrEmpty() && !NowCSProjectPath.IsNullOrEmpty())
		{
			string dllpath = Path.Combine(ProjectMainFolder, Path.GetDirectoryName(NowCSProjectPath), "bin", "Debug", NowTempAssemblyName + ".dll");
			float t = 0f;
			yield return new WaitUntil(delegate
			{
				t += Time.fixedDeltaTime;
				return File.Exists(dllpath) || t > 60f;
			});
			if (File.Exists(dllpath))
			{
				File.Copy(dllpath, Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Assemblies", NowAssemblyName + ".dll"), overwrite: true);
			}
		}
	}

	public static void CreateTemplateFile(string Namespace, IEnumerable<string> Summary, string typename, string basetype, string Schema)
	{
		UpdateCSProject();
		if (File.Exists(Path.Combine(ProjectMainFolder, NowCSProjectPath)))
		{
			string text = Path.Combine(ProjectMainFolder, Path.GetDirectoryName(NowCSProjectPath), Schema);
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, ModEditorUtil.ValidClassName(typename) + ".cs");
			if (File.Exists(text2))
			{
				ModEditorV2.instance?.confirmUI.Init("Cannot create script template", "[" + text2 + "] exsits.", null);
				return;
			}
			File.WriteAllText(text2, CSProjectStrings.GetTemplate(Namespace, Summary, typename, basetype));
			UpdateCSProject();
		}
	}

	public static void UpdateCSProject()
	{
		if (NowCSProjectPath.IsNullOrEmpty())
		{
			CreateCSProject();
		}
		if (NowCSProjectPath.IsNullOrEmpty())
		{
			return;
		}
		string path = Path.Combine(ProjectMainFolder, NowCSProjectPath);
		if (!File.Exists(path))
		{
			CreateCSProject();
		}
		if (!NowModItemKeysPath.IsNullOrEmpty())
		{
			string path2 = Path.Combine(ProjectMainFolder, Path.GetDirectoryName(NowCSProjectPath), NowModItemKeysPath);
			string itemKeysBasic = CSProjectStrings.ItemKeysBasic;
			itemKeysBasic = itemKeysBasic.Replace("*****NAMESPACE*****", NowNamespace);
			string text = "";
			foreach (JObject value in ModEditorV2.instance.info.gdata_Add.Values)
			{
				if (value == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, JToken> item in value)
				{
					try
					{
						string text2 = value.gdataGet(item.Key, "_gdeSchema").Value<string>();
						ModEditorPanel_Schema panel = ModEditorV2.instance.GetPanel(text2);
						if (panel != null)
						{
							text += CSProjectStrings.GetSummary(panel.KeyInfo(item.Key));
						}
						text = text + "        public static string " + text2 + "_" + item.Key + " = \"" + item.Key + "\";\n";
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
					}
				}
			}
			itemKeysBasic = itemKeysBasic.Replace("*****ITEMS*****", text);
			string text3 = "";
			string text4 = ModEditorV2.instance?.info?.BasicInfoDict["id"]?.Value<string>();
			foreach (TermData mTerm in ModEditorV2.instance.info.LocalizationMainFile.mTerms)
			{
				text3 += CSProjectStrings.GetSummary(LocalizationScript.KeyInfo(mTerm));
				text3 = text3 + "        public static string " + ModEditorUtil.ValidClassName(mTerm.Term) + " => ModManager.getModInfo(\"" + text4 + "\").localizationInfo.SystemLocalizationUpdate(\"" + mTerm.Term + "\");\n";
			}
			itemKeysBasic = itemKeysBasic.Replace("*****LOCALIZATION*****", text3);
			File.WriteAllText(path2, itemKeysBasic);
		}
		string text5 = ModEditorUtil.ValidClassName(NowAssemblyName + DateTime.Now.ToString());
		ModEditorV2.instance.info.EditorConfigDict["TempAssemblyName"] = text5;
		string text6 = File.ReadAllText(path);
		Match match = Regex.Match(text6, "<AssemblyName>(.*?)</AssemblyName>");
		if (match.Success)
		{
			text6 = text6.Replace(match.Value, "<AssemblyName>" + text5 + "</AssemblyName>");
		}
		string pattern = "<!-- Extra Reference Start-->(.*?)<!-- Extra Reference End-->";
		Match match2 = Regex.Match(text6, pattern, RegexOptions.Singleline);
		if (match2.Success)
		{
			string text7 = "";
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Assemblies"));
			DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.Combine(ProjectMainFolder, Path.GetDirectoryName(NowCSProjectPath)));
			FileInfo[] files = directoryInfo.GetFiles("*.dll", SearchOption.AllDirectories);
			foreach (FileInfo fileInfo in files)
			{
				if (!fileInfo.Name.Contains(NowAssemblyName))
				{
					string extraRefPath = CSProjectStrings.ExtraRefPath;
					string newValue = fileInfo.Name.Replace(".dll", "");
					string relativePath = ModEditorUtil.GetRelativePath(fileInfo.FullName, directoryInfo2.FullName);
					extraRefPath = extraRefPath.Replace("*****REFASSEMBLY*****", newValue);
					extraRefPath = extraRefPath.Replace("*****HINTPATH*****", relativePath);
					text7 = text7 + extraRefPath + "\n";
				}
			}
			text7 = "<!-- Extra Reference Start-->\n" + text7 + "<!-- Extra Reference End-->";
			text6 = text6.Replace(match2.Value, text7);
		}
		string pattern2 = "<ReferencePath>(.*?)</ReferencePath>";
		Match match3 = Regex.Match(text6, pattern2, RegexOptions.Singleline);
		if (match3.Success)
		{
			text6 = text6.Replace(match3.Value, "<ReferencePath>" + ChronoArkPath + "</ReferencePath>");
		}
		string pattern3 = "<!-- Compile ItemGroup Start-->\\s*<ItemGroup>(.*?)</ItemGroup>\\s*<!-- Compile ItemGroup End-->";
		Match match4 = Regex.Match(text6, pattern3, RegexOptions.Singleline);
		if (match4.Success)
		{
			string sourceCode = CSProjectStrings.SourceCode;
			string text8 = "";
			DirectoryInfo directoryInfo3 = new DirectoryInfo(Path.Combine(ProjectMainFolder, Path.GetDirectoryName(NowCSProjectPath)));
			FileInfo[] files = directoryInfo3.GetFiles("*.cs", SearchOption.AllDirectories);
			for (int i = 0; i < files.Length; i++)
			{
				string relativePath2 = ModEditorUtil.GetRelativePath(files[i].FullName, directoryInfo3.FullName);
				text8 += CSProjectStrings.GetSourceCodeXML(relativePath2);
			}
			sourceCode = sourceCode.Replace("*****SOURCECODE*****", text8);
			text6 = text6.Replace(match4.Value, sourceCode);
		}
		File.WriteAllText(Path.Combine(ProjectMainFolder, NowCSProjectPath), text6);
	}

	public static void OpenCSProject()
	{
		if (!NowCSProjectPath.IsNullOrEmpty())
		{
			string text = Path.Combine(ProjectMainFolder, NowCSProjectPath);
			Application.OpenURL("file:///" + text);
		}
	}

	public static void OpenCSProjectFolder()
	{
		if (!NowCSProjectPath.IsNullOrEmpty())
		{
			string path = Path.Combine(ProjectMainFolder, NowCSProjectPath);
			Application.OpenURL("file:///" + Path.GetDirectoryName(path));
		}
	}

	public static void CheckDecompiledCode(string TypeFullName)
	{
		if (dnSpyPath.IsNullOrEmpty())
		{
			return;
		}
		if (File.Exists(dnSpyPath) && dnSpyPath.EndsWith("dnSpy.exe", StringComparison.OrdinalIgnoreCase) && !TypeFullName.IsNullOrEmpty())
		{
			string[] array = TypeFullName.Split(',');
			foreach (string text in array)
			{
				string arguments = "\"" + typeof(SaveManager).Assembly.Location + "\" --select T:" + text;
				Processes.Add(Process.Start(dnSpyPath, arguments));
			}
		}
		if (File.Exists(dnSpyPath) && dnSpyPath.EndsWith("ILSpy.exe", StringComparison.OrdinalIgnoreCase) && !TypeFullName.IsNullOrEmpty())
		{
			string[] array = TypeFullName.Split(',');
			foreach (string text2 in array)
			{
				string arguments2 = "\"" + typeof(SaveManager).Assembly.Location + "\" /separate  /navigateTo:T:" + text2;
				Processes.Add(Process.Start(dnSpyPath, arguments2));
			}
		}
	}
}
