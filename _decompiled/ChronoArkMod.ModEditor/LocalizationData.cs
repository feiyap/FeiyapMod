using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class LocalizationData : ModEditorSubPanel
{
	private LanguageSourceData DBFile;

	private Dictionary<string, string[]> value = new Dictionary<string, string[]>();

	private Dictionary<string, string[]> list = new Dictionary<string, string[]>();

	public override string SubPanelTitle => "Data Localize";

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		_ = interactable;
	}

	public override void ClearInfo()
	{
		DBFile = null;
		base.ClearInfo();
	}

	public void Load()
	{
		DBFile = UnityEngine.Object.Instantiate(Resources.Load<LanguageSourceAsset>("LangSystemDB")).SourceData;
		DBFile.OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Empty;
		Directory.CreateDirectory(Path.Combine(base.info.DirectoryPath, "Localization"));
		string path = Path.Combine(base.info.DirectoryPath, "Localization", "LangDataDB.csv");
		if (File.Exists(path))
		{
			try
			{
				string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
				DBFile.Import_CSV(string.Empty, cSVstring);
				return;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				try
				{
					string cSVstring2 = "Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]\n";
					DBFile.Import_CSV(string.Empty, cSVstring2);
					return;
				}
				catch (Exception exception2)
				{
					Debug.LogException(exception2);
					return;
				}
			}
		}
		try
		{
			string cSVstring3 = "Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]\n";
			DBFile.Import_CSV(string.Empty, cSVstring3);
		}
		catch (Exception exception3)
		{
			Debug.LogException(exception3);
		}
	}

	public void SetTranslation(string TermKey, string Translation, string Language = "")
	{
		if (Language.IsNullOrEmpty())
		{
			Language = LocalizationManager.CurrentLanguage;
		}
		if (DBFile != null)
		{
			DBFile.AddTerm(TermKey).SetTranslation(DBFile.GetLanguageIndex(Language), Translation);
		}
	}

	public bool TryGetTranslation(string TermKey, out string Translation, string Language = "")
	{
		if (Language.IsNullOrEmpty())
		{
			Language = LocalizationManager.CurrentLanguage;
		}
		if (DBFile == null)
		{
			Translation = "";
			return false;
		}
		if (DBFile.TryGetTranslation(TermKey, out Translation))
		{
			return !string.IsNullOrEmpty(Translation);
		}
		return false;
	}

	public void InitializeFromGdata()
	{
		if (value.Count == 0 || list.Count == 0)
		{
			value.Clear();
			list.Clear();
			MultiString[] schemas = ModEditorInfo.localizeDataPool.Schemas;
			foreach (MultiString multiString in schemas)
			{
				value.TryAddOrUpdateValue(multiString.Schema, multiString.ValueArray);
				list.TryAddOrUpdateValue(multiString.Schema, multiString.ListArray);
			}
		}
		foreach (JObject value in base.info.gdata_Add.Values)
		{
			UpdateFromGdata(value);
		}
		foreach (JObject value2 in base.info.gdata_Replace.Values)
		{
			UpdateFromGdata(value2);
		}
	}

	public void UpdateFromGdata(JObject j)
	{
		foreach (KeyValuePair<string, JToken> item in j)
		{
			if (!(item.Value is JObject))
			{
				continue;
			}
			JObject jObject = (JObject)item.Value;
			if (jObject == null || !jObject.TryGetValue("_gdeSchema", out JToken jToken) || !(jToken is JValue))
			{
				continue;
			}
			string text = (jToken as JValue).Value<string>();
			if (text.IsNullOrEmpty())
			{
				continue;
			}
			string[] array2;
			if (value.TryGetValue(text, out var array))
			{
				array2 = array;
				foreach (string text2 in array2)
				{
					if (jObject.TryGetValue(text2, out JToken jToken2) && jToken2 is JValue)
					{
						string text3 = (jToken2 as JValue).Value<string>();
						if (text3 != null)
						{
							string termKey = text + "/" + item.Key + "_" + text2;
							SetTranslation(termKey, text3);
						}
					}
				}
			}
			if (!list.TryGetValue(text, out var array3))
			{
				continue;
			}
			array2 = array3;
			foreach (string text4 in array2)
			{
				if (!jObject.TryGetValue(text4, out JToken jToken3) || !(jToken3 is JArray))
				{
					continue;
				}
				for (int k = 0; k < (jToken3 as JArray).Count; k++)
				{
					string text5 = (jToken3 as JArray)[k].Value<string>();
					if (text5 != null)
					{
						string termKey2 = text + "/" + item.Key + "_" + text4 + "_" + k;
						SetTranslation(termKey2, text5);
					}
				}
			}
		}
	}

	public void ExportCSV()
	{
		Directory.CreateDirectory(Path.Combine(base.info.DirectoryPath, "Localization"));
		try
		{
			string path = Path.Combine(base.info.DirectoryPath, "Localization", "LangDataDB.csv");
			string contents = DBFile.Export_CSV("");
			File.WriteAllText(path, contents);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void LoadAndExport()
	{
		Load();
		InitializeFromGdata();
		ExportCSV();
	}

	public void CSVtoGdata()
	{
		Load();
		if (value.Count == 0 || list.Count == 0)
		{
			value.Clear();
			list.Clear();
			MultiString[] schemas = ModEditorInfo.localizeDataPool.Schemas;
			foreach (MultiString multiString in schemas)
			{
				value.TryAddOrUpdateValue(multiString.Schema, multiString.ValueArray);
				list.TryAddOrUpdateValue(multiString.Schema, multiString.ListArray);
			}
		}
		foreach (JObject value in base.info.gdata_Add.Values)
		{
			UpdateToGdata(value);
		}
		foreach (JObject value2 in base.info.gdata_Replace.Values)
		{
			UpdateToGdata(value2);
		}
		ModEditorV2.instance?.UpdateInfo();
	}

	public void OpenCSV()
	{
		string text = Path.Combine(base.info.DirectoryPath, "Localization", "LangDataDB.csv");
		if (File.Exists(text))
		{
			Application.OpenURL("file:///" + text);
		}
		else
		{
			base.confirmUI.Init("Can't Find LangDataDB.csv", "", null);
		}
	}

	public void OpenLocalizationfolder()
	{
		string text = Path.Combine(base.info.DirectoryPath, "Localization");
		Application.OpenURL("file:///" + text);
	}

	public void UpdateToGdata(JObject j)
	{
		foreach (KeyValuePair<string, JToken> item in j)
		{
			if (!(item.Value is JObject))
			{
				continue;
			}
			JObject jObject = (JObject)item.Value;
			if (jObject == null || !jObject.TryGetValue("_gdeSchema", out JToken jToken) || !(jToken is JValue))
			{
				continue;
			}
			string text = (jToken as JValue).Value<string>();
			if (text.IsNullOrEmpty())
			{
				continue;
			}
			string[] array2;
			if (value.TryGetValue(text, out var array))
			{
				array2 = array;
				foreach (string text2 in array2)
				{
					string termKey = text + "/" + item.Key + "_" + text2;
					if (TryGetTranslation(termKey, out var Translation))
					{
						jObject[text2] = Translation;
					}
				}
			}
			if (!list.TryGetValue(text, out var array3))
			{
				continue;
			}
			array2 = array3;
			foreach (string text3 in array2)
			{
				if (!jObject.TryGetValue(text3, out JToken jToken2) || !(jToken2 is JArray))
				{
					continue;
				}
				for (int k = 0; k < (jToken2 as JArray).Count; k++)
				{
					string termKey2 = text + "/" + item.Key + "_" + text3 + "_" + k;
					if (TryGetTranslation(termKey2, out var Translation2))
					{
						jToken2[k] = Translation2;
					}
				}
			}
		}
	}
}
