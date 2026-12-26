using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using ChronoArkMod;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEDataManager
{
	private static Dictionary<string, object> _masterData = null;

	private static Dictionary<string, HashSet<string>> dataKeysBySchema = null;

	private static Dictionary<string, Dictionary<string, object>> _modifiedData = null;

	private static string masterDataPath;

	private static string modifiedDataPath = Path.Combine(Application.persistentDataPath, "gde_mod_data.bytes");

	public static Dictionary<string, object> masterData
	{
		get
		{
			if (_masterData == null)
			{
				_masterData = new Dictionary<string, object>();
			}
			return _masterData;
		}
		set
		{
			if (value == null)
			{
				_masterData.Clear();
			}
			else
			{
				_masterData = value;
			}
		}
	}

	public static Dictionary<string, Dictionary<string, object>> ModifiedData
	{
		get
		{
			if (_modifiedData == null)
			{
				_modifiedData = new Dictionary<string, Dictionary<string, object>>();
			}
			return _modifiedData;
		}
		set
		{
			_modifiedData = value;
		}
	}

	public static Dictionary<string, object> DataDictionary => masterData;

	public static bool Init(bool encrypted = false)
	{
		bool flag = true;
		try
		{
			masterDataPath = Application.streamingAssetsPath + "/gdata.json";
			TextAsset dataAsset = new TextAsset(File.ReadAllText(masterDataPath));
			string text = masterDataPath;
			flag = Init(dataAsset, encrypted);
			masterDataPath = text;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			flag = false;
		}
		ModManager.UpdateModInfo();
		return flag;
	}

	public static bool Init(TextAsset dataAsset, bool encrypted = false)
	{
		bool flag = true;
		if (dataAsset == null)
		{
			flag = false;
			Debug.LogError("GDEInit: TextAsset is null!");
			return flag;
		}
		masterDataPath = dataAsset.name;
		try
		{
			string empty = string.Empty;
			empty = ((!encrypted) ? dataAsset.text : DecryptGDEData(dataAsset.bytes));
			return InitFromText(empty);
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return false;
		}
	}

	public static string DecryptGDEData(byte[] encryptedContent)
	{
		GDECrypto gDECrypto = null;
		TextAsset obj = (TextAsset)Resources.Load("gde_meta_data", typeof(TextAsset));
		byte[] buffer = Convert.FromBase64String(obj.text);
		Resources.UnloadAsset(obj);
		using (MemoryStream serializationStream = new MemoryStream(buffer))
		{
			gDECrypto = (GDECrypto)new BinaryFormatter().Deserialize(serializationStream);
		}
		string result = string.Empty;
		if (gDECrypto != null)
		{
			result = gDECrypto.Decrypt(encryptedContent);
		}
		return result;
	}

	public static void BuildDataKeysBySchemaList()
	{
		LocalizeDataPool localizeDataPool = Resources.Load<LocalizeDataPool>("LocalizeDataPool");
		dataKeysBySchema = new Dictionary<string, HashSet<string>>();
		foreach (KeyValuePair<string, object> masterDatum in masterData)
		{
			if (masterDatum.Key.StartsWith("_gdeSchema_"))
			{
				continue;
			}
			Dictionary<string, object> dictionary = masterDatum.Value as Dictionary<string, object>;
			dictionary.TryGetString("_gdeSchema", out var schema);
			string[] valueArray;
			if (dataKeysBySchema.TryGetValue(schema, out var value))
			{
				value.Add(masterDatum.Key);
				if (!Application.isPlaying)
				{
					continue;
				}
				MultiString multiString = Array.Find(localizeDataPool.Schemas, (MultiString p) => p.Schema == schema);
				if (multiString == null)
				{
					continue;
				}
				valueArray = multiString.ValueArray;
				foreach (string valueName in valueArray)
				{
					LocalizeUpdate(masterDatum.Key, valueName, dictionary);
				}
				for (int num2 = 0; num2 < multiString.ListArray.Length; num2++)
				{
					dictionary.TryGetStringList(multiString.ListArray[num2], out var value2);
					if (value2 != null && value2.Count != 0)
					{
						LocalizeArrayUpdate(masterDatum.Key, multiString.ListArray[num2], value2, dictionary);
					}
				}
				continue;
			}
			value = new HashSet<string>();
			value.Add(masterDatum.Key);
			dataKeysBySchema.Add(schema, value);
			if (!Application.isPlaying)
			{
				continue;
			}
			MultiString multiString2 = Array.Find(localizeDataPool.Schemas, (MultiString p) => p.Schema == schema);
			if (multiString2 == null)
			{
				continue;
			}
			valueArray = multiString2.ValueArray;
			foreach (string valueName2 in valueArray)
			{
				LocalizeUpdate(masterDatum.Key, valueName2, dictionary);
			}
			for (int num3 = 0; num3 < multiString2.ListArray.Length; num3++)
			{
				dictionary.TryGetStringList(multiString2.ListArray[num3], out var value3);
				if (value3 != null && value3.Count != 0)
				{
					LocalizeArrayUpdate(masterDatum.Key, multiString2.ListArray[num3], value3, dictionary);
				}
			}
		}
		foreach (KeyValuePair<string, Dictionary<string, object>> modifiedDatum in ModifiedData)
		{
			if (modifiedDatum.Value.TryGetString("_gdeSchema", out var value4, modifiedDatum.Key) && dataKeysBySchema.TryGetValue(value4, out var value5))
			{
				value5.Add(modifiedDatum.Key);
			}
		}
	}

	public static void LocalizeUpdate(string Key, string ValueName, Dictionary<string, object> LocalizeText)
	{
		if (LocalizeManager.DBFile == null)
		{
			return;
		}
		string translation = LocalizeManager.DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName));
		if (string.IsNullOrEmpty(translation))
		{
			return;
		}
		if (LocalizeText[ValueName] is string)
		{
			if (!string.IsNullOrWhiteSpace((string)LocalizeText[ValueName]))
			{
				LocalizeText[ValueName] = translation;
			}
		}
		else
		{
			LocalizeText[ValueName] = translation;
		}
	}

	public static void LocalizeArrayUpdate(string Key, string ValueName, List<string> MainList, Dictionary<string, object> LocalizeText)
	{
		List<object> list = new List<object>();
		for (int i = 0; i < MainList.Count; i++)
		{
			try
			{
				string translation = LocalizeManager.DBFile.GetTranslation(string.Concat(LocalizeText["_gdeSchema"], "/", Key, "_", ValueName, "_", i));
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
			}
		}
		try
		{
			LocalizeText[ValueName] = list;
		}
		catch
		{
		}
	}

	public static bool Get(string key, out Dictionary<string, object> data)
	{
		if (masterData == null || key == null)
		{
			data = null;
			return false;
		}
		object value;
		bool result = masterData.TryGetValue(key, out value);
		data = value as Dictionary<string, object>;
		return result;
	}

	public static bool GetAllDataBySchema(string schema, out Dictionary<string, object> data)
	{
		if (masterData == null)
		{
			data = null;
			return false;
		}
		bool result = true;
		data = new Dictionary<string, object>();
		if (dataKeysBySchema.TryGetValue(schema, out var value))
		{
			foreach (string item in value)
			{
				if (Get(item, out var data2))
				{
					data.Add(item.Clone().ToString(), data2.DeepCopy());
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public static List<T> GetAllItems<T>() where T : IGDEData
	{
		List<T> list = new List<T>();
		if (GetAllDataKeysBySchema(list.SchemaName(), out var dataKeys))
		{
			for (int i = 0; i < dataKeys.Count; i++)
			{
				list.Add((T)Activator.CreateInstance(typeof(T), dataKeys[i]));
			}
		}
		return list;
	}

	public static bool GetAllDataKeysBySchema(string schema, out List<string> dataKeys)
	{
		if (masterData == null)
		{
			dataKeys = null;
			return false;
		}
		if (dataKeysBySchema != null && dataKeysBySchema.TryGetValue(schema, out var value))
		{
			dataKeys = value.ToList();
			return true;
		}
		dataKeys = null;
		return false;
	}

	public static T GetRandom<T>() where T : IGDEData
	{
		T val = null;
		if (GetAllDataKeysBySchema(val.SchemaName(), out var dataKeys))
		{
			string text = dataKeys.Random();
			return (T)Activator.CreateInstance(typeof(T), text);
		}
		return val;
	}

	public static void UpdateItem(string Key, object ItemDict)
	{
		bool num = !masterData.ContainsKey(Key);
		masterData.TryAddOrUpdateValue(Key, ItemDict);
		if (num)
		{
			BuildDataKeysBySchemaList();
		}
	}

	public static void UpdateItem(IGDEData item, bool rebuildKeys = false)
	{
	}

	private static string GetDataFilePath()
	{
		if (string.IsNullOrEmpty(masterDataPath))
		{
			throw new Exception("Can't find path because masterDataPath is null or empty. Has a data set been loaded?");
		}
		return string.Empty;
	}

	private static string GetRelativePathFromFullPath(string fullPath)
	{
		return fullPath.Replace(Environment.CurrentDirectory, string.Empty).TrimStart(Path.DirectorySeparatorChar);
	}

	public static void SaveToDisk()
	{
	}

	public static void SetUnityObject<T>(string key, string field, T val) where T : UnityEngine.Object
	{
	}

	public static void SetUnityObjectList<T>(string key, string field, List<T> val) where T : UnityEngine.Object
	{
	}

	public static void SetUnityObjectTwoDList<T>(string key, string field, List<List<T>> val) where T : UnityEngine.Object
	{
	}

	public static bool InitFromText(string dataString)
	{
		bool result = true;
		try
		{
			masterData = Json.Deserialize(dataString) as Dictionary<string, object>;
			LoadModData();
			BuildDataKeysBySchemaList();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			result = false;
		}
		return result;
	}

	public static void ResetToDefault(string itemName, string fieldName = "")
	{
		Dictionary<string, object> value;
		if (string.IsNullOrEmpty(fieldName))
		{
			ModifiedData.Remove(itemName);
		}
		else if (ModifiedData.TryGetValue(itemName, out value))
		{
			value.Remove(fieldName);
		}
	}

	public static void Save()
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			new BinaryFormatter().Serialize(memoryStream, ModifiedData);
			File.WriteAllBytes(modifiedDataPath, memoryStream.ToArray());
		}
		catch (Exception exception)
		{
			Debug.LogError("Error saving modified data, see the following exception for details.");
			Debug.LogException(exception);
		}
	}

	public static void ClearSaved()
	{
		if (File.Exists(modifiedDataPath))
		{
			File.Delete(modifiedDataPath);
		}
		ModifiedData.Clear();
	}

	public static void RegisterItem(string schema, string key)
	{
		if (!Application.isPlaying && !ModifiedData.TryGetValue(key, out var value))
		{
			value = new Dictionary<string, object>();
			value.TryAddOrUpdateValue("_gdeSchema", schema);
			ModifiedData.TryAddOrUpdateValue(key, value);
			dataKeysBySchema.TryGetValue(schema, out var value2);
			if (value2 != null)
			{
				value2.Add(key);
				return;
			}
			value2 = new HashSet<string>();
			value2.Add(key);
			dataKeysBySchema.Add(schema, value2);
		}
	}

	public static void LoadModData()
	{
		try
		{
			if (File.Exists(modifiedDataPath))
			{
				using (MemoryStream serializationStream = new MemoryStream(File.ReadAllBytes(modifiedDataPath)))
				{
					ModifiedData = new BinaryFormatter().Deserialize(serializationStream) as Dictionary<string, Dictionary<string, object>>;
					return;
				}
			}
			ModifiedData = new Dictionary<string, Dictionary<string, object>>();
		}
		catch (Exception exception)
		{
			Debug.LogError("Error loading modified data, see the following exception for details.");
			Debug.LogException(exception);
		}
	}

	public static string GetString(string key, string field, string defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetString(key, field, defaultVal);
			}
			catch
			{
			}
		}
		string result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null)
			{
				result = value2.ToString();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<string> GetStringList(string key, string field, List<string> defaultVal = null)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetStringList(key, field, defaultVal);
			}
			catch
			{
			}
		}
		List<string> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<string>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<string>> GetStringTwoDList(string key, string field, List<List<string>> defaultVal = null)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetStringTwoDList(key, field, defaultVal);
			}
			catch
			{
			}
		}
		List<List<string>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<List<string>>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static int GetInt(string key, string field, int defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetInt(key, field, defaultVal);
			}
			catch
			{
			}
		}
		int result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = Convert.ToInt32(value2);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<int> GetIntList(string key, string field, List<int> defaultVal = null)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetIntList(key, field, defaultVal);
			}
			catch
			{
			}
		}
		List<int> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<int>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<int>> GetIntTwoDList(string key, string field, List<List<int>> defaultVal = null)
	{
		List<List<int>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<List<int>>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static float GetFloat(string key, string field, float defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetFloat(key, field, defaultVal);
			}
			catch
			{
			}
		}
		float result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = Convert.ToSingle(value2);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<float> GetFloatList(string key, string field, List<float> defaultVal = null)
	{
		List<float> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<float>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<float>> GetFloatTwoDList(string key, string field, List<List<float>> defaultVal = null)
	{
		List<List<float>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<List<float>>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static bool GetBool(string key, string field, bool defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetBool(key, field, defaultVal);
			}
			catch
			{
			}
		}
		bool result = defaultVal;
		try
		{
			if (!string.IsNullOrEmpty(key) && ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = Convert.ToBoolean(value2);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<bool> GetBoolList(string key, string field, List<bool> defaultVal = null)
	{
		List<bool> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<bool>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<bool>> GetBoolTwoDList(string key, string field, List<List<bool>> defaultVal = null)
	{
		List<List<bool>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2))
			{
				result = value2 as List<List<bool>>;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static Color GetColor(string key, string field, Color defaultVal)
	{
		Color result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(GDEColor)))
			{
				result = (GDEColor)value2;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<Color> GetColorList(string key, string field, List<Color> defaultVal = null)
	{
		List<Color> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<GDEColor>)))
			{
				result = (value2 as List<GDEColor>).ConvertAll((Converter<GDEColor, Color>)((GDEColor x) => x));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<Color>> GetColorTwoDList(string key, string field, List<List<Color>> defaultVal = null)
	{
		List<List<Color>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<List<GDEColor>>)))
			{
				result = (value2 as List<List<GDEColor>>).ConvertAll((List<GDEColor> x) => x.ConvertAll((Converter<GDEColor, Color>)((GDEColor y) => y)));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static Vector2 GetVector2(string key, string field, Vector2 defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetVector2(key, field, defaultVal);
			}
			catch
			{
			}
		}
		Vector2 result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(GDEV2)))
			{
				result = (GDEV2)value2;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<Vector2> GetVector2List(string key, string field, List<Vector2> defaultVal = null)
	{
		List<Vector2> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<GDEV2>)))
			{
				result = (value2 as List<GDEV2>).ConvertAll((Converter<GDEV2, Vector2>)((GDEV2 x) => x));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<Vector2>> GetVector2TwoDList(string key, string field, List<List<Vector2>> defaultVal = null)
	{
		List<List<Vector2>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(List<List<GDEV2>>)))
			{
				result = (value2 as List<List<GDEV2>>).ConvertAll((List<GDEV2> x) => x?.ConvertAll((Converter<GDEV2, Vector2>)((GDEV2 y) => y)));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static Vector3 GetVector3(string key, string field, Vector3 defaultVal)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetVector3(key, field, defaultVal);
			}
			catch
			{
			}
		}
		Vector3 result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(GDEV3)))
			{
				result = (GDEV3)value2;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<Vector3> GetVector3List(string key, string field, List<Vector3> defaultVal = null)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				defaultVal = ModManager.getModInfo(loadedMod).GetVector3List(key, field, defaultVal);
			}
			catch
			{
			}
		}
		List<Vector3> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(List<GDEV3>)))
			{
				result = (value2 as List<GDEV3>).ConvertAll((Converter<GDEV3, Vector3>)((GDEV3 x) => x));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<Vector3>> GetVector3TwoDList(string key, string field, List<List<Vector3>> defaultVal = null)
	{
		List<List<Vector3>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<List<GDEV3>>)))
			{
				result = (value2 as List<List<GDEV3>>).ConvertAll((List<GDEV3> x) => x.ConvertAll((Converter<GDEV3, Vector3>)((GDEV3 y) => y)));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static Vector4 GetVector4(string key, string field, Vector4 defaultVal)
	{
		Vector4 result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2.GetType().IsAssignableFrom(typeof(GDEV4)))
			{
				result = (GDEV4)value2;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<Vector4> GetVector4List(string key, string field, List<Vector4> defaultVal = null)
	{
		List<Vector4> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<GDEV4>)))
			{
				result = (value2 as List<GDEV4>).ConvertAll((Converter<GDEV4, Vector4>)((GDEV4 x) => x));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<List<Vector4>> GetVector4TwoDList(string key, string field, List<List<Vector4>> defaultVal = null)
	{
		List<List<Vector4>> result = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field) && value.TryGetValue(field, out var value2) && value2 != null && value2.GetType().IsAssignableFrom(typeof(List<List<GDEV4>>)))
			{
				result = (value2 as List<List<GDEV4>>).ConvertAll((List<GDEV4> x) => x.ConvertAll((Converter<GDEV4, Vector4>)((GDEV4 y) => y)));
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static T GetUnityObject<T>(string key, string field, T defaultVal, string Schemaname) where T : UnityEngine.Object
	{
		string text = GetString(key, field, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			return Resources.Load<T>(text);
		}
		return defaultVal;
	}

	public static List<T> GetUnityObjectList<T>(string key, string field, List<T> defaultVal = null) where T : UnityEngine.Object
	{
		List<string> stringList = GetStringList(key, field);
		List<T> list = defaultVal;
		if (stringList != null)
		{
			list = new List<T>();
			foreach (string item in stringList)
			{
				if (!string.IsNullOrEmpty(item))
				{
					list.Add(Resources.Load<T>(item));
				}
				else
				{
					list.Add(null);
				}
			}
		}
		return list;
	}

	public static List<List<T>> GetUnityObjectTwoDList<T>(string key, string field, List<List<T>> defaultVal = null) where T : UnityEngine.Object
	{
		List<List<string>> stringTwoDList = GetStringTwoDList(key, field);
		List<List<T>> list = defaultVal;
		if (stringTwoDList != null)
		{
			list = new List<List<T>>();
			foreach (List<string> item in stringTwoDList)
			{
				List<T> list2 = new List<T>();
				foreach (string item2 in item)
				{
					if (!string.IsNullOrEmpty(item2))
					{
						list2.Add(Resources.Load<T>(item2));
					}
					else
					{
						list2.Add(null);
					}
				}
				list.Add(list2);
			}
		}
		return list;
	}

	public static T GetCustom<T>(string key, string field, T defaultVal) where T : IGDEData
	{
		T result = defaultVal;
		try
		{
			string text = ((defaultVal != null) ? defaultVal.Key : string.Empty);
			string text2 = GetString(key, field, text);
			if (text2 != text)
			{
				result = (T)Activator.CreateInstance(typeof(T), text2);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	public static List<T> GetCustomList<T>(string key, string field, List<T> defaultVal) where T : IGDEData
	{
		try
		{
			List<string> list = new List<string>();
			if (defaultVal != null)
			{
				list = defaultVal.ConvertAll((T v) => v.Key);
			}
			foreach (string loadedMod in ModManager.LoadedMods)
			{
				list = ModManager.getModInfo(loadedMod).GetStringList(key, field, list);
				if (list == null)
				{
					list = new List<string>();
				}
			}
			List<T> list2 = new List<T>();
			foreach (string item in list)
			{
				list2.Add((T)Activator.CreateInstance(typeof(T), item));
			}
			if (list2.Count != 0)
			{
				defaultVal = list2;
			}
		}
		catch
		{
		}
		List<T> list3 = defaultVal;
		try
		{
			if (ModifiedData.TryGetValue(key, out var value) && value.ContainsKey(field))
			{
				list3 = new List<T>();
				List<string> stringList = GetStringList(key, field);
				if (stringList != null)
				{
					foreach (string item2 in stringList)
					{
						list3.Add((T)Activator.CreateInstance(typeof(T), item2));
					}
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return list3;
	}

	public static bool HasKeyField(string key, string field)
	{
		if (ModifiedData.TryGetValue(key, out var value))
		{
			return value.ContainsKey(field);
		}
		bool result = false;
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			try
			{
				ModInfo modInfo = ModManager.getModInfo(loadedMod);
				if (modInfo != null)
				{
					if (modInfo.gdeinfo.gDEChangeDelBases.Any((ModGDEInfo.GDEChangeDelBase D) => D.Match(key, field)))
					{
						result = true;
						break;
					}
					if (modInfo.gdeinfo.gdatas.TryGetFromKeyField(key, field, out var _))
					{
						result = true;
						break;
					}
				}
			}
			catch
			{
			}
		}
		return result;
	}

	public static List<List<T>> GetCustomTwoDList<T>(string key, string field, List<List<T>> defaultVal) where T : IGDEData
	{
		List<List<T>> list = defaultVal;
		try
		{
			if (HasKeyField(key, field))
			{
				list = new List<List<T>>();
				List<List<string>> stringTwoDList = GetStringTwoDList(key, field);
				if (stringTwoDList != null)
				{
					foreach (List<string> item in stringTwoDList)
					{
						List<T> list2 = new List<T>();
						foreach (string item2 in item)
						{
							list2.Add((T)Activator.CreateInstance(typeof(T), item2));
						}
						list.Add(list2);
					}
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return list;
	}

	private static void SaveValue(string key, string field, object val)
	{
		if (!ModifiedData.TryGetValue(key, out var value))
		{
			value = new Dictionary<string, object>();
		}
		value.TryAddOrUpdateValue(field, val);
		ModifiedData.TryAddOrUpdateValue(key, value);
	}

	public static void SetString(string key, string field, string val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetStringList(string key, string field, List<string> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetStringTwoDList(string key, string field, List<List<string>> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetInt(string key, string field, int val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetIntList(string key, string field, List<int> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetIntTwoDList(string key, string field, List<List<int>> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetFloat(string key, string field, float val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetFloatList(string key, string field, List<float> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetFloatTwoDList(string key, string field, List<List<float>> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetBool(string key, string field, bool val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetBoolList(string key, string field, List<bool> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetBoolTwoDList(string key, string field, List<List<bool>> val)
	{
		try
		{
			SaveValue(key, field, val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetColor(string key, string field, Color val)
	{
		try
		{
			SaveValue(key, field, (GDEColor)val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetColorList(string key, string field, List<Color> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((Converter<Color, GDEColor>)((Color x) => x)));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetColorTwoDList(string key, string field, List<List<Color>> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((List<Color> x) => x.ConvertAll((Converter<Color, GDEColor>)((Color y) => y))));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector2(string key, string field, Vector2 val)
	{
		try
		{
			SaveValue(key, field, (GDEV2)val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector2List(string key, string field, List<Vector2> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((Converter<Vector2, GDEV2>)((Vector2 x) => x)));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector2TwoDList(string key, string field, List<List<Vector2>> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((List<Vector2> x) => x.ConvertAll((Converter<Vector2, GDEV2>)((Vector2 y) => y))));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector3(string key, string field, Vector3 val)
	{
		try
		{
			SaveValue(key, field, (GDEV3)val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector3List(string key, string field, List<Vector3> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((Converter<Vector3, GDEV3>)((Vector3 x) => x)));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector3TwoDList(string key, string field, List<List<Vector3>> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((List<Vector3> x) => x.ConvertAll((Converter<Vector3, GDEV3>)((Vector3 y) => y))));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector4(string key, string field, Vector4 val)
	{
		try
		{
			SaveValue(key, field, (GDEV4)val);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector4List(string key, string field, List<Vector4> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((Converter<Vector4, GDEV4>)((Vector4 x) => x)));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetVector4TwoDList(string key, string field, List<List<Vector4>> val)
	{
		try
		{
			SaveValue(key, field, val.ConvertAll((List<Vector4> x) => x.ConvertAll((Converter<Vector4, GDEV4>)((Vector4 y) => y))));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void SetCustom<T>(string key, string field, T val) where T : IGDEData
	{
		if (val != null)
		{
			SetString(key, field, val.Key);
		}
		else
		{
			SetString(key, field, string.Empty);
		}
	}

	public static void SetCustomList<T>(string key, string field, List<T> val) where T : IGDEData
	{
		List<string> customKeys = new List<string>();
		val?.ForEach(delegate(T x)
		{
			if (x != null)
			{
				customKeys.Add(x.Key);
			}
			else
			{
				customKeys.Add(string.Empty);
			}
		});
		SetStringList(key, field, customKeys);
	}

	public static void SetCustomTwoDList<T>(string key, string field, List<List<T>> val) where T : IGDEData
	{
		List<List<string>> list = new List<List<string>>();
		if (val != null)
		{
			foreach (List<T> item in val)
			{
				List<string> subListKeys = new List<string>();
				item?.ForEach(delegate(T x)
				{
					if (x != null)
					{
						subListKeys.Add(x.Key);
					}
					else
					{
						subListKeys.Add(string.Empty);
					}
				});
				list.Add(subListKeys);
			}
		}
		SetStringTwoDList(key, field, list);
	}
}
