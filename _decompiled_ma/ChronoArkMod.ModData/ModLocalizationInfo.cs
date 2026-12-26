using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace ChronoArkMod.ModData;

public class ModLocalizationInfo
{
	public ModInfo info;

	private LanguageSourceData _MainFile;

	private LanguageSourceData _DBFile;

	private LanguageSourceData _DialogueFile;

	public LanguageSourceData MainFile
	{
		get
		{
			if (_MainFile == null)
			{
				_MainFile = UnityEngine.Object.Instantiate(Resources.Load<LanguageSourceAsset>("LangSystemDB")).SourceData;
				_MainFile.OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Empty;
				Directory.CreateDirectory(Path.Combine(info.DirectoryName, "Localization"));
				string path = Path.Combine(info.DirectoryName, "Localization", "LangSystemDB.csv");
				if (File.Exists(path))
				{
					try
					{
						string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
						_MainFile.Import_CSV(string.Empty, cSVstring);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			return _MainFile;
		}
	}

	public LanguageSourceData DialogueFile
	{
		get
		{
			if (_DialogueFile == null)
			{
				_DialogueFile = UnityEngine.Object.Instantiate(Resources.Load<LanguageSourceAsset>("LangSystemDB")).SourceData;
				_DialogueFile.OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Empty;
				Directory.CreateDirectory(Path.Combine(info.DirectoryName, "Localization"));
				string path = Path.Combine(info.DirectoryName, "Localization", "LangDialogueDB.csv");
				if (File.Exists(path))
				{
					try
					{
						string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
						_DialogueFile.Import_CSV(string.Empty, cSVstring);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			return _DialogueFile;
		}
	}

	public LanguageSourceData DBFile
	{
		get
		{
			if (_DBFile == null)
			{
				_DBFile = UnityEngine.Object.Instantiate(Resources.Load<LanguageSourceAsset>("LangSystemDB")).SourceData;
				_DBFile.OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Empty;
				Directory.CreateDirectory(Path.Combine(info.DirectoryName, "Localization"));
				string path = Path.Combine(info.DirectoryName, "Localization", "LangDataDB.csv");
				if (File.Exists(path))
				{
					try
					{
						string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
						_DBFile.Import_CSV(string.Empty, cSVstring);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			return _DBFile;
		}
	}

	public ModLocalizationInfo(ModInfo modinfo)
	{
		info = modinfo;
	}

	public string SyetemLocalizationUpdate(string key)
	{
		string text = MainFile.GetTranslation(key, LocalizationManager.CurrentLanguage);
		if (text.IsNullOrEmpty())
		{
			text = MainFile.GetTranslation(key, "English");
		}
		if (text.IsNullOrEmpty())
		{
			text = key;
		}
		return text;
	}

	public string SystemLocalizationUpdate(string key)
	{
		return SyetemLocalizationUpdate(key);
	}

	public void LocalizationUpdate()
	{
		foreach (KeyValuePair<string, object> gdata in info.gdeinfo.gdatas)
		{
			LocalizeDataPool localizeDataPool = Resources.Load<LocalizeDataPool>("LocalizeDataPool");
			Dictionary<string, object> dictionary = gdata.Value as Dictionary<string, object>;
			dictionary.TryGetString("_gdeSchema", out var schema);
			MultiString multiString = Array.Find(localizeDataPool.Schemas, (MultiString p) => p.Schema == schema);
			if (multiString == null)
			{
				continue;
			}
			string[] valueArray = multiString.ValueArray;
			foreach (string valueName in valueArray)
			{
				LocalizeUpdate(gdata.Key, valueName, dictionary);
			}
			for (int num2 = 0; num2 < multiString.ListArray.Length; num2++)
			{
				List<string> stringList = info.GetStringList(gdata.Key, multiString.ListArray[num2]);
				if (stringList != null && stringList.Count != 0)
				{
					LocalizeArrayUpdate(gdata.Key, multiString.ListArray[num2], stringList, dictionary);
				}
			}
		}
	}

	public void LocalizeUpdate(string Key, string ValueName, Dictionary<string, object> LocalizeText)
	{
		if (DBFile != null)
		{
			string translation = DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName), LocalizationManager.CurrentLanguage);
			if (translation.IsNullOrEmpty())
			{
				translation = DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName), "English");
			}
			if (!string.IsNullOrEmpty(translation))
			{
				LocalizeText[ValueName] = translation;
			}
		}
	}

	public static string ModDialogueLocalize(string Key)
	{
		string result = "";
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			string text = "";
			text = ModManager.getModInfo(loadedMod).localizationInfo.DialogueLocalizeUpdate(Key);
			if (!text.IsNullOrEmpty())
			{
				result = text;
			}
		}
		return result;
	}

	public string DialogueLocalizeUpdate(string Key)
	{
		string translation = DialogueFile.GetTranslation(Key, LocalizationManager.CurrentLanguage);
		if (translation.IsNullOrEmpty())
		{
			translation = DialogueFile.GetTranslation(Key, "English");
		}
		return translation;
	}

	public void LocalizeArrayUpdate(string Key, string ValueName, List<string> MainList, Dictionary<string, object> LocalizeText)
	{
		List<object> list = new List<object>();
		for (int i = 0; i < MainList.Count; i++)
		{
			try
			{
				string translation = DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName, "_", i), LocalizationManager.CurrentLanguage);
				if (translation.IsNullOrEmpty())
				{
					translation = DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName, "_", i), "English");
				}
				if (string.IsNullOrEmpty(translation))
				{
					list.Add(MainList[i]);
				}
				else
				{
					list.Add(translation);
				}
			}
			catch
			{
				list.Add(MainList[i]);
			}
		}
		LocalizeText[ValueName] = list;
	}
}
