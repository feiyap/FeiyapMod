using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public abstract class ModEditorSubPanel_Schema : ModEditorSubPanel
{
	public ModEditorPanel_Schema Main_Schema => Main as ModEditorPanel_Schema;

	public string Schema => Main_Schema.Schema;

	public override bool interactable
	{
		get
		{
			if (base.info != null)
			{
				return !NowKeyID.IsNullOrEmpty();
			}
			return false;
		}
	}

	internal string NowKeyID
	{
		get
		{
			return Main_Schema.NowKeyID;
		}
		set
		{
			Main_Schema.NowKeyID = value;
		}
	}

	public List<string> GameKeys => Main_Schema.GameKeys;

	public void AddSaveTask(string field, UnityAction unityAction, string key = null)
	{
		Main_Schema.AddSaveTask(field, unityAction, key);
	}

	public void AddSaveTask(string field, string newpath, string oldpath, string key = null)
	{
		Main_Schema.AddSaveTask(field, newpath, oldpath, key);
	}

	public void ChangeField(string Field, object New)
	{
		JToken jToken = JToken.FromObject(New);
		if (!JToken.DeepEquals(jToken, Main_Schema.Get(Field, includeGame: true)))
		{
			if (JToken.DeepEquals(jToken, Main_Schema.GetFromGameData(Field)))
			{
				Main_Schema.Remove(Field);
			}
			else
			{
				Main_Schema.Set(Field, jToken);
			}
			UpdateInfo();
		}
	}

	public void DeleteField(string Field, UnityAction del = null)
	{
		base.confirmUI.Init("Delete [" + NowKeyID + "] [" + Field + "]?", "", delegate
		{
			Main_Schema.Remove(Field);
			if (del != null)
			{
				del();
			}
			UpdateInfo();
		});
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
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
		else if (!Main_Schema.ReplaceKeyAndPath.ContainsKey(Key) && !Main_Schema.AddKeyAndPath.ContainsKey(Key) && !ModEditorUtil.IsValidClassName(Key))
		{
			base.confirmUI.Init("Cannot Create [" + Key + "]", "KeyID [" + Key + "] is invalid", null);
		}
		else if (ModEditorInfo.GameData.ContainsKey(Key) && !GameKeys.Contains(Key))
		{
			base.confirmUI.Init("[" + Key + "] is not [" + Schema + "]", " Conflict with the KeyID of the original game.", null);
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
					if (!Main_Schema.ReplaceKeyAndPath.ContainsKey(Key))
					{
						if (!base.info.gdata_Replace.ContainsKey(FileName))
						{
							base.info.gdata_Replace[FileName] = new JObject();
						}
						base.info.gdata_Replace[FileName].gdataSet(Key, "_gdeSchema", Schema);
					}
				}
				else if (!Main_Schema.AddKeyAndPath.ContainsKey(Key))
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
}
