using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public abstract class ModEditorPanel_Schema : ModEditorPanel
{
	private string _NowKeyID;

	private Dictionary<string, string> _AddKeyAndPath;

	private Dictionary<string, string> _ReplaceKeyAndPath;

	private List<string> _TranslationField;

	public UnityEvent DeleteEvent;

	public abstract string Schema { get; }

	public virtual bool IsDirty => false;

	internal string NowKeyID
	{
		get
		{
			return _NowKeyID;
		}
		set
		{
			ClearInfo();
			_NowKeyID = value;
			UpdateInfo();
		}
	}

	public List<string> GameKeys => ModEditorInfo.GetGameKey(Schema);

	internal Dictionary<string, string> AddKeyAndPath
	{
		get
		{
			if (_AddKeyAndPath == null)
			{
				_AddKeyAndPath = new Dictionary<string, string>();
				foreach (KeyValuePair<string, JObject> item in base.info.gdata_Add)
				{
					foreach (string item2 in ModEditorUtil.GetKeyFromJObject(item.Value, Schema))
					{
						_AddKeyAndPath[item2] = item.Key;
					}
				}
			}
			return _AddKeyAndPath;
		}
	}

	internal Dictionary<string, string> ReplaceKeyAndPath
	{
		get
		{
			if (_ReplaceKeyAndPath == null)
			{
				_ReplaceKeyAndPath = new Dictionary<string, string>();
				foreach (KeyValuePair<string, JObject> item in base.info.gdata_Replace)
				{
					foreach (string item2 in ModEditorUtil.GetKeyFromJObject(item.Value, Schema))
					{
						_ReplaceKeyAndPath[item2] = item.Key;
					}
				}
			}
			return _ReplaceKeyAndPath;
		}
	}

	public List<string> TranslationField
	{
		get
		{
			if (_TranslationField == null && ModEditorInfo.localizeDataPool != null)
			{
				_TranslationField = new List<string>();
				foreach (MultiString item in ModEditorInfo.localizeDataPool.Schemas.Where((MultiString s) => s.Schema == Schema))
				{
					_TranslationField.AddRange(item.ValueArray);
					_TranslationField.AddRange(item.ListArray);
				}
			}
			return _TranslationField;
		}
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
	}

	public override void ClearInfo()
	{
		_NowKeyID = "";
		_AddKeyAndPath = null;
		_ReplaceKeyAndPath = null;
		base.ClearInfo();
	}

	public void GetTranslation(JToken jToken, string Field, string Key)
	{
		if (TranslationField != null && !TranslationField.Contains(Field))
		{
			return;
		}
		if (jToken is JValue && (jToken as JValue).Type == JTokenType.String)
		{
			string translation = LocalizeManager.DBFile.GetTranslation(Schema + "/" + Key + "_" + Field);
			if (!translation.IsNullOrEmpty())
			{
				(jToken as JValue).Value = translation;
			}
		}
		if (!(jToken is JArray))
		{
			return;
		}
		JArray jArray = (JArray)jToken;
		for (int i = 0; i < jArray.Count; i++)
		{
			string translation2 = LocalizeManager.DBFile.GetTranslation(Schema + "/" + Key + "_" + Field + "_" + i);
			if (!translation2.IsNullOrEmpty())
			{
				jArray[i] = translation2;
			}
		}
	}

	public void GetTranslation(JToken jToken, string Field)
	{
		GetTranslation(jToken, Field, NowKeyID);
	}

	public JToken GetFromGameData(string Field, string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = NowKeyID;
		}
		JToken jToken = ModEditorInfo.GameData.gdataGet(Key, Field);
		if (jToken != null)
		{
			GetTranslation(jToken, Field, Key);
			return jToken;
		}
		return null;
	}

	public void Delete()
	{
		base.confirmUI.Init("Delete " + Schema + " [" + NowKeyID + "]?", "", delegate
		{
			RemoveAllSaveTask();
			DeleteEvent?.Invoke();
			if (AddKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Add.TryGetValue(AddKeyAndPath[NowKeyID], out var value);
				value.Remove(NowKeyID);
			}
			if (ReplaceKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Replace.TryGetValue(ReplaceKeyAndPath[NowKeyID], out var value2);
				value2.Remove(NowKeyID);
			}
			NowKeyID = "";
		});
	}

	public JToken Get(string Field, bool includeGame, string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = NowKeyID;
		}
		try
		{
			if (AddKeyAndPath.ContainsKey(Key))
			{
				base.info.gdata_Add.TryGetValue(AddKeyAndPath[Key], out var value);
				return value.gdataGet(Key, Field);
			}
			if (ReplaceKeyAndPath.ContainsKey(Key))
			{
				base.info.gdata_Replace.TryGetValue(ReplaceKeyAndPath[Key], out var value2);
				if (value2.ContainsKey(Key))
				{
					JToken jToken = value2.gdataGet(Key, Field);
					if (jToken != null)
					{
						return jToken;
					}
					if (includeGame)
					{
						return GetFromGameData(Field, Key);
					}
				}
			}
			if (includeGame)
			{
				return GetFromGameData(Field, Key);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return null;
	}

	public void AddSaveTask(string field, UnityAction unityAction, string key = null)
	{
		base.info.SaveTasks.Add(new ModEditorInfo.ModEditorSaveTask
		{
			Key = (key ?? NowKeyID),
			Field = field,
			Del = unityAction
		});
	}

	public void AddSaveTask(string field, string newpath, string oldpath, string key = null)
	{
		base.info.SaveTasks.Add(new ModEditorInfo.ModEditorSaveTask
		{
			Key = (key ?? NowKeyID),
			Field = field,
			NewFilePath_part = newpath,
			FilePath = oldpath
		});
	}

	public void RemoveSaveTask(string field, string key = null)
	{
		base.info.SaveTasks.RemoveAll((ModEditorInfo.ModEditorSaveTask x) => x.Key == (key ?? NowKeyID) && x.Field == field && !x.NonGDE);
	}

	public void RemoveAllSaveTask(string key = null)
	{
		base.info.SaveTasks.RemoveAll((ModEditorInfo.ModEditorSaveTask x) => x.Key == (key ?? NowKeyID) && !x.NonGDE);
	}

	public void Remove(string Field)
	{
		try
		{
			if (AddKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Add.TryGetValue(AddKeyAndPath[NowKeyID], out var value);
				value.gdataRemove(NowKeyID, Field);
			}
			if (ReplaceKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Replace.TryGetValue(ReplaceKeyAndPath[NowKeyID], out var value2);
				value2.gdataRemove(NowKeyID, Field);
			}
			RemoveSaveTask(Field);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void Set(string Field, JToken jToken)
	{
		try
		{
			if (AddKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Add.TryGetValue(AddKeyAndPath[NowKeyID], out var value);
				value.gdataSet(NowKeyID, Field, jToken);
			}
			if (ReplaceKeyAndPath.ContainsKey(NowKeyID))
			{
				base.info.gdata_Replace.TryGetValue(ReplaceKeyAndPath[NowKeyID], out var value2);
				value2.gdataSet(NowKeyID, Field, jToken);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void ChangeField(string Field, object New)
	{
		JToken jToken = JToken.FromObject(New);
		if (!JToken.DeepEquals(jToken, Get(Field, includeGame: true)))
		{
			if (JToken.DeepEquals(jToken, GetFromGameData(Field)))
			{
				Remove(Field);
			}
			else
			{
				Set(Field, jToken);
			}
			UpdateInfo();
		}
	}

	public void DeleteField(string Field, UnityAction del = null)
	{
		base.confirmUI.Init("Delete [" + NowKeyID + "] [" + Field + "]?", "", delegate
		{
			Remove(Field);
			if (del != null)
			{
				del();
			}
			UpdateInfo();
		});
	}

	public void Load(string Key)
	{
		if (ModEditorUtil.ValidFolderName(Key).IsNullOrEmpty())
		{
			base.confirmUI.Init("Cannot Load " + Schema + " [" + Key + "]", "KeyID [" + Key + "] is invalid", null);
			return;
		}
		string FileName = ModEditorUtil.ValidFileName(Key);
		if (FileName.IsNullOrEmpty())
		{
			base.confirmUI.Init("Cannot Load " + Schema + " [" + Key + "]", "KeyID [" + Key + "] is invalid", null);
		}
		else if (ModEditorInfo.GameData.ContainsKey(Key) && !GameKeys.Contains(Key))
		{
			base.confirmUI.Init("[" + Key + "] is not [" + Schema + "]", " Conflict with the KeyID of the original game.", null);
		}
		else if (!ReplaceKeyAndPath.ContainsKey(Key) && !AddKeyAndPath.ContainsKey(Key) && !ModEditorUtil.IsValidClassName(Key))
		{
			base.confirmUI.Init("Cannot Create [" + Key + "]", "KeyID [" + Key + "] is invalid", null);
		}
		else
		{
			if (base.info.gdata_Add.Any(delegate(KeyValuePair<string, JObject> kvp)
			{
				JObject value = kvp.Value;
				if (value != null && value.ContainsKey(Key))
				{
					string text = (kvp.Value[Key]["_gdeSchema"] as JValue)?.Value<string>();
					if (text != null && text != Schema)
					{
						base.confirmUI.Init("[" + Key + "] is not [" + Schema + "]", " Conflict with the KeyID of Your Mod [" + text + "].", null);
						return true;
					}
				}
				return false;
			}))
			{
				return;
			}
			base.confirmUI.Init("Load " + Schema + " [" + Key + "]", "Changes that are not saved will be lost.", delegate
			{
				FileName += ".json";
				if (GameKeys.Contains(Key))
				{
					if (!ReplaceKeyAndPath.ContainsKey(Key))
					{
						if (!base.info.gdata_Replace.ContainsKey(FileName))
						{
							base.info.gdata_Replace[FileName] = new JObject();
						}
						base.info.gdata_Replace[FileName].gdataSet(Key, "_gdeSchema", Schema);
					}
				}
				else if (!AddKeyAndPath.ContainsKey(Key))
				{
					if (!base.info.gdata_Add.ContainsKey(FileName))
					{
						base.info.gdata_Add[FileName] = new JObject();
						if (base.info.KeyIDWithModID)
						{
							Key = base.info.ModID + "_" + Key;
						}
					}
					base.info.gdata_Add[FileName].gdataSet(Key, "_gdeSchema", Schema);
				}
				NowKeyID = Key;
			});
		}
	}

	public abstract IEnumerable<string> KeyInfo(string Key);
}
