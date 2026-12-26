using System;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class EnemyQueueSmallPanel_Main : ModEditorPanel_SchemaSmall
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public ListEditorV2 Enemys_ListEditor;

	public TMP_InputField Enemys_InputField;

	public ListEditorV2 Wave2_ListEditor;

	public TMP_InputField Wave2_InputField;

	public ListEditorV2 Wave3_ListEditor;

	public TMP_InputField Wave3_InputField;

	public ListEditorV2 EnemyQueueInStage_ListEditor_N;

	public TMP_Dropdown EnemyQueueInStage_Dropdown_N;

	public ListEditorV2 EnemyQueueInStage_ListEditor_H;

	public TMP_Dropdown EnemyQueueInStage_Dropdown_H;

	public ListEditorV2 EnemyQueueInStage_ListEditor_B;

	public TMP_Dropdown EnemyQueueInStage_Dropdown_B;

	public TMP_InputField CustomeFogTurnInputfield;

	public TMP_InputField Wave2TurnInputfield;

	public TMP_InputField Wave3TurnInputfield;

	public Toggle CustomBGMToggle;

	public Toggle UseCustomPositionToggle;

	public Transform PositionAlign;

	public GameObject PositionPrefab;

	public Vector3[] PositionNow = new Vector3[0];

	public List<TMP_InputField[]> PositionInputfield = new List<TMP_InputField[]>();

	public override string PanelTitle => "Queue";

	public override string Schema => GDESchemaKeys.EnemyQueue;

	public override bool interactable => base.info != null;

	public static Dictionary<string, string> EnemyQueueInStage_Options => new Dictionary<string, string>
	{
		[GDEItemKeys.Stage_Stage1_1] = ScriptLocalization.UI_Field_StageName._1,
		[GDEItemKeys.Stage_Stage1_2] = ScriptLocalization.UI_Field_StageName._1 + "2",
		[GDEItemKeys.Stage_Stage2_1] = ScriptLocalization.UI_Field_StageName._2,
		[GDEItemKeys.Stage_Stage2_2] = ScriptLocalization.UI_Field_StageName._2 + "2",
		[GDEItemKeys.Stage_Stage_Crimson] = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson,
		[GDEItemKeys.Stage_Stage3] = ScriptLocalization.UI_Field_StageName._3,
		[GDEItemKeys.Stage_Stage4] = ScriptLocalization.UI_Collections_MonsterInfo.Stage4
	};

	public override IEnumerable<string> KeyInfo(string Key)
	{
		return new string[0];
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		try
		{
			if (base.NowKeyID.IsNullOrEmpty())
			{
				KeyID.text = "";
				Detail.SetActive(value: false);
				return;
			}
			KeyID.text = base.NowKeyID;
			Detail.SetActive(value: true);
			List<string> list = new List<string>();
			foreach (JToken item2 in (Get("Enemys", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item2 is JValue)
				{
					string text = (item2 as JValue).Value<string>();
					if (!text.IsNullOrEmpty())
					{
						list.Add(text);
					}
				}
			}
			Enemys_ListEditor.SetDatas(list);
			List<string> list2 = new List<string>();
			foreach (JToken item3 in (Get("Wave2", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item3 is JValue)
				{
					string text2 = (item3 as JValue).Value<string>();
					if (!text2.IsNullOrEmpty())
					{
						list2.Add(text2);
					}
				}
			}
			Wave2_ListEditor.SetDatas(list2);
			List<string> list3 = new List<string>();
			foreach (JToken item4 in (Get("Wave3", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item4 is JValue)
				{
					string text3 = (item4 as JValue).Value<string>();
					if (!text3.IsNullOrEmpty())
					{
						list3.Add(text3);
					}
				}
			}
			Wave3_ListEditor.SetDatas(list3);
			EnemyQueueInStage_Dropdown_N.ClearOptions();
			EnemyQueueInStage_Dropdown_N.AddOptions(EnemyQueueInStage_Options.Values.ToList());
			EnemyQueueInStage_Dropdown_H.ClearOptions();
			EnemyQueueInStage_Dropdown_H.AddOptions(EnemyQueueInStage_Options.Values.ToList());
			EnemyQueueInStage_Dropdown_B.ClearOptions();
			EnemyQueueInStage_Dropdown_B.AddOptions(EnemyQueueInStage_Options.Values.ToList());
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<string> hashSet2 = new HashSet<string>();
			HashSet<string> hashSet3 = new HashSet<string>();
			foreach (string key in EnemyQueueInStage_Options.Keys)
			{
				foreach (JToken item5 in ModEditorInfo.GameData.gdataGet(key, "FieldEnemy") as JArray)
				{
					if (item5 is JValue && item5.Value<string>() == base.NowKeyID)
					{
						hashSet.Add(key);
						break;
					}
				}
				foreach (JToken item6 in ModEditorInfo.GameData.gdataGet(key, "EventEnemy") as JArray)
				{
					if (item6 is JValue && item6.Value<string>() == base.NowKeyID)
					{
						hashSet2.Add(key);
						break;
					}
				}
				foreach (JToken item7 in ModEditorInfo.GameData.gdataGet(key, "Bosses") as JArray)
				{
					if (item7 is JValue && item7.Value<string>() == base.NowKeyID)
					{
						hashSet3.Add(key);
						break;
					}
				}
			}
			foreach (string myKey in GetEnemyQueueInStageDel_N(base.NowKeyID, Create: true).myKeys)
			{
				hashSet.Add(myKey);
			}
			EnemyQueueInStage_ListEditor_N.SetDatas(hashSet.Select((string s) => EnemyQueueInStage_Options[s]).ToList());
			foreach (string myKey2 in GetEnemyQueueInStageDel_H(base.NowKeyID, Create: true).myKeys)
			{
				hashSet2.Add(myKey2);
			}
			EnemyQueueInStage_ListEditor_H.SetDatas(hashSet2.Select((string s) => EnemyQueueInStage_Options[s]).ToList());
			foreach (string myKey3 in GetEnemyQueueInStageDel_B(base.NowKeyID, Create: true).myKeys)
			{
				hashSet3.Add(myKey3);
			}
			EnemyQueueInStage_ListEditor_B.SetDatas(hashSet3.Select((string s) => EnemyQueueInStage_Options[s]).ToList());
			int num = (Get("CustomeFogTurn", includeGame: true) as JValue)?.Value<int>() ?? 0;
			CustomeFogTurnInputfield.text = num.ToString();
			CustomBGMToggle.isOn = (Get("CustomBGM", includeGame: true) as JValue)?.Value<bool>() ?? false;
			int num2 = (Get("Wave2Turn", includeGame: true) as JValue)?.Value<int>() ?? 0;
			Wave2TurnInputfield.text = num2.ToString();
			int num3 = (Get("Wave3Turn", includeGame: true) as JValue)?.Value<int>() ?? 0;
			Wave3TurnInputfield.text = num3.ToString();
			UseCustomPositionToggle.isOn = (Get("UseCustomPosition", includeGame: true) as JValue)?.Value<bool>() ?? false;
			if (PositionNow.Length == 0)
			{
				List<Vector3> list4 = new List<Vector3>();
				foreach (JToken item8 in (Get("Pos", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
				{
					if (item8 is JObject && item8 is JObject jObject)
					{
						Vector3 item = default(Vector3);
						if (jObject.ContainsKey("x"))
						{
							item.x = jObject["x"].Value<float>();
						}
						if (jObject.ContainsKey("y"))
						{
							item.y = jObject["y"].Value<float>();
						}
						if (jObject.ContainsKey("z"))
						{
							item.z = jObject["z"].Value<float>();
						}
						list4.Add(item);
					}
				}
				PositionNow = list4.ToArray();
			}
			List<Vector3> list5 = PositionNow.ToList();
			if (list5.Count > list.Count)
			{
				list5 = list5.Take(list.Count).ToList();
			}
			for (int num4 = list5.Count; num4 < list.Count; num4++)
			{
				list5.Add(default(Vector3));
			}
			PositionNow = list5.ToArray();
			List<Transform> list6 = new List<Transform>();
			PositionInputfield.Clear();
			for (int num5 = 0; num5 < PositionAlign.childCount; num5++)
			{
				Transform child = PositionAlign.GetChild(num5);
				if (num5 >= PositionNow.Length)
				{
					list6.Add(child);
				}
				else
				{
					PositionInputfield.Add(child.GetComponentsInChildren<TMP_InputField>());
				}
			}
			foreach (Transform item9 in list6)
			{
				Debug.Log("???");
				UnityEngine.Object.Destroy(item9.gameObject);
			}
			for (int num6 = PositionAlign.childCount; num6 < PositionNow.Length; num6++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(PositionPrefab, PositionAlign);
				PositionInputfield.Add(gameObject.GetComponentsInChildren<TMP_InputField>());
			}
			for (int num7 = 0; num7 < PositionNow.Length; num7++)
			{
				PositionInputfield[num7][0].text = PositionNow[num7].x.ToString();
				PositionInputfield[num7][1].text = PositionNow[num7].y.ToString();
				PositionInputfield[num7][2].text = PositionNow[num7].z.ToString();
			}
			List<Dictionary<string, float>> list7 = new List<Dictionary<string, float>>();
			Vector3[] positionNow = PositionNow;
			for (int num8 = 0; num8 < positionNow.Length; num8++)
			{
				Vector3 vector = positionNow[num8];
				list7.Add(new Dictionary<string, float>
				{
					["x"] = vector.x,
					["y"] = vector.y,
					["z"] = vector.z
				});
			}
			ChangeField("Pos", list7);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void ClearInfo()
	{
		Enemys_ListEditor.Reset();
		base.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		LoadKeyIDInputField.text = "";
		PositionNow = new Vector3[0];
		PositionAlign.DestroyAllChildren();
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadEnemyQueue_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Enemy Queue", GDESchemaKeys.EnemyQueue, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
		});
	}

	public void ChangeEnemys()
	{
		List<string> list = Enemys_ListEditor.Get<string>();
		ChangeField("Enemys", list);
	}

	public void AddEnemys()
	{
		string text = Enemys_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Enemys_ListEditor.AddData(text);
			ChangeEnemys();
		}
	}

	public void EnemysDelete()
	{
		DeleteField("Enemys");
	}

	public void Choose_Enemys()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Monster, GDESchemaKeys.Enemy, delegate(string s)
		{
			Enemys_InputField.text = s;
		}, "name");
	}

	public void ChangeWave2()
	{
		List<string> list = Wave2_ListEditor.Get<string>();
		ChangeField("Wave2", list);
	}

	public void AddWave2()
	{
		string text = Wave2_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Wave2_ListEditor.AddData(text);
			ChangeWave2();
		}
	}

	public void Wave2Delete()
	{
		DeleteField("Wave2");
	}

	public void Choose_Wave2()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Monster, GDESchemaKeys.Enemy, delegate(string s)
		{
			Wave2_InputField.text = s;
		}, "name");
	}

	public void ChangeWave3()
	{
		List<string> list = Wave3_ListEditor.Get<string>();
		ChangeField("Wave3", list);
	}

	public void AddWave3()
	{
		string text = Wave3_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Wave3_ListEditor.AddData(text);
			ChangeWave3();
		}
	}

	public void Wave3Delete()
	{
		DeleteField("Wave3");
	}

	public void Choose_Wave3()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Monster, GDESchemaKeys.Enemy, delegate(string s)
		{
			Wave3_InputField.text = s;
		}, "name");
	}

	public string GetEnemyQueueInStageDelPath_N(string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = base.NowKeyID;
		}
		return ModEditorUtil.ValidFileName(Key) + "_EnemyQueueInStage_N.json";
	}

	public ModEditorChangeDel GetEnemyQueueInStageDel_N(string Key, bool Create = false)
	{
		string enemyQueueInStageDelPath_N = GetEnemyQueueInStageDelPath_N(Key);
		if (base.info.gdata_ModEditorJson.TryGetValue(enemyQueueInStageDelPath_N, out var value) && value != null)
		{
			return value;
		}
		if (Create)
		{
			ModEditorChangeDel modEditorChangeDel = new ModEditorChangeDel();
			modEditorChangeDel.myField = "FieldEnemy";
			modEditorChangeDel.myValues["Queue_Key"] = Key;
			modEditorChangeDel.MyChangeType = "EnemyQueueInStage";
			base.info.gdata_ModEditorJson[enemyQueueInStageDelPath_N] = modEditorChangeDel;
			modEditorChangeDel.InitInEditor(base.info);
			return modEditorChangeDel;
		}
		return null;
	}

	public void EnemyQueueInStageDelDelete_N()
	{
		base.info.gdata_ModEditorJson[GetEnemyQueueInStageDelPath_N()] = null;
	}

	public void ChangeEnemyQueueInStage_N()
	{
		List<string> list = EnemyQueueInStage_ListEditor_N.Get<string>();
		ModEditorChangeDel enemyQueueInStageDel_N = GetEnemyQueueInStageDel_N(base.NowKeyID, Create: true);
		enemyQueueInStageDel_N.myKeys.Clear();
		foreach (string item in list)
		{
			foreach (KeyValuePair<string, string> enemyQueueInStage_Option in EnemyQueueInStage_Options)
			{
				if (enemyQueueInStage_Option.Value == item && !enemyQueueInStage_Option.Key.IsNullOrEmpty())
				{
					enemyQueueInStageDel_N.myKeys.Add(enemyQueueInStage_Option.Key);
					break;
				}
			}
		}
		UpdateInfo();
	}

	public void DeleteEnemyQueueInStage_N()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Appears in Stage]", "", delegate
		{
			EnemyQueueInStageDelDelete_N();
			UpdateInfo();
		});
	}

	public void AddEnemyQueueInStage_N()
	{
		string text = EnemyQueueInStage_Dropdown_N.options[EnemyQueueInStage_Dropdown_N.value].text;
		EnemyQueueInStage_ListEditor_N.AddData(text);
		ChangeEnemyQueueInStage_N();
	}

	public string GetEnemyQueueInStageDelPath_H(string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = base.NowKeyID;
		}
		return ModEditorUtil.ValidFileName(Key) + "_EnemyQueueInStage_H.json";
	}

	public ModEditorChangeDel GetEnemyQueueInStageDel_H(string Key, bool Create = false)
	{
		string enemyQueueInStageDelPath_H = GetEnemyQueueInStageDelPath_H(Key);
		if (base.info.gdata_ModEditorJson.TryGetValue(enemyQueueInStageDelPath_H, out var value) && value != null)
		{
			return value;
		}
		if (Create)
		{
			ModEditorChangeDel modEditorChangeDel = new ModEditorChangeDel();
			modEditorChangeDel.myField = "EventEnemy";
			modEditorChangeDel.myValues["Queue_Key"] = Key;
			modEditorChangeDel.MyChangeType = "EnemyQueueInStage";
			base.info.gdata_ModEditorJson[enemyQueueInStageDelPath_H] = modEditorChangeDel;
			modEditorChangeDel.InitInEditor(base.info);
			return modEditorChangeDel;
		}
		return null;
	}

	public void EnemyQueueInStageDelDelete_H()
	{
		base.info.gdata_ModEditorJson[GetEnemyQueueInStageDelPath_H()] = null;
	}

	public void ChangeEnemyQueueInStage_H()
	{
		List<string> list = EnemyQueueInStage_ListEditor_H.Get<string>();
		ModEditorChangeDel enemyQueueInStageDel_H = GetEnemyQueueInStageDel_H(base.NowKeyID, Create: true);
		enemyQueueInStageDel_H.myKeys.Clear();
		foreach (string item in list)
		{
			foreach (KeyValuePair<string, string> enemyQueueInStage_Option in EnemyQueueInStage_Options)
			{
				if (enemyQueueInStage_Option.Value == item && !enemyQueueInStage_Option.Key.IsNullOrEmpty())
				{
					enemyQueueInStageDel_H.myKeys.Add(enemyQueueInStage_Option.Key);
					break;
				}
			}
		}
		UpdateInfo();
	}

	public void DeleteEnemyQueueInStage_H()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Appears in Stage]", "", delegate
		{
			EnemyQueueInStageDelDelete_H();
			UpdateInfo();
		});
	}

	public void AddEnemyQueueInStage_H()
	{
		string text = EnemyQueueInStage_Dropdown_H.options[EnemyQueueInStage_Dropdown_H.value].text;
		EnemyQueueInStage_ListEditor_H.AddData(text);
		ChangeEnemyQueueInStage_H();
	}

	public string GetEnemyQueueInStageDelPath_B(string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = base.NowKeyID;
		}
		return ModEditorUtil.ValidFileName(Key) + "_EnemyQueueInStage_B.json";
	}

	public ModEditorChangeDel GetEnemyQueueInStageDel_B(string Key, bool Create = false)
	{
		string enemyQueueInStageDelPath_B = GetEnemyQueueInStageDelPath_B(Key);
		if (base.info.gdata_ModEditorJson.TryGetValue(enemyQueueInStageDelPath_B, out var value) && value != null)
		{
			return value;
		}
		if (Create)
		{
			ModEditorChangeDel modEditorChangeDel = new ModEditorChangeDel();
			modEditorChangeDel.myField = "Bosses";
			modEditorChangeDel.myValues["Queue_Key"] = Key;
			modEditorChangeDel.MyChangeType = "EnemyQueueInStage";
			base.info.gdata_ModEditorJson[enemyQueueInStageDelPath_B] = modEditorChangeDel;
			modEditorChangeDel.InitInEditor(base.info);
			return modEditorChangeDel;
		}
		return null;
	}

	public void EnemyQueueInStageDelDelete_B()
	{
		base.info.gdata_ModEditorJson[GetEnemyQueueInStageDelPath_B()] = null;
	}

	public void ChangeEnemyQueueInStage_B()
	{
		List<string> list = EnemyQueueInStage_ListEditor_B.Get<string>();
		ModEditorChangeDel enemyQueueInStageDel_B = GetEnemyQueueInStageDel_B(base.NowKeyID, Create: true);
		enemyQueueInStageDel_B.myKeys.Clear();
		foreach (string item in list)
		{
			foreach (KeyValuePair<string, string> enemyQueueInStage_Option in EnemyQueueInStage_Options)
			{
				if (enemyQueueInStage_Option.Value == item && !enemyQueueInStage_Option.Key.IsNullOrEmpty())
				{
					enemyQueueInStageDel_B.myKeys.Add(enemyQueueInStage_Option.Key);
					break;
				}
			}
		}
		UpdateInfo();
	}

	public void DeleteEnemyQueueInStage_B()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Appears in Stage]", "", delegate
		{
			EnemyQueueInStageDelDelete_B();
			UpdateInfo();
		});
	}

	public void AddEnemyQueueInStage_B()
	{
		string text = EnemyQueueInStage_Dropdown_B.options[EnemyQueueInStage_Dropdown_B.value].text;
		EnemyQueueInStage_ListEditor_B.AddData(text);
		ChangeEnemyQueueInStage_B();
	}

	public void CustomeFogTurnChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("CustomeFogTurn", result);
		}
	}

	public void CustomeFogTurnDelete()
	{
		DeleteField("CustomeFogTurn");
	}

	public void Wave2TurnChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("Wave2Turn", result);
		}
	}

	public void Wave2TurnDelete()
	{
		DeleteField("Wave2Turn");
	}

	public void Wave3TurnChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("Wave3Turn", result);
		}
	}

	public void Wave3TurnDelete()
	{
		DeleteField("Wave3Turn");
	}

	public void CustomBGMChange(bool NewCustomBGM)
	{
		ChangeField("CustomBGM", NewCustomBGM);
	}

	public void CustomBGMDelete()
	{
		DeleteField("CustomBGM");
	}

	public void UseCustomPositionChange(bool NewUseCustomPosition)
	{
		ChangeField("UseCustomPosition", NewUseCustomPosition);
	}

	public void UseCustomPositionDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [UseCustomPosition,Pos]?", "", delegate
		{
			Remove("UseCustomPosition");
			Remove("Pos");
			UpdateInfo();
		});
	}

	public void PositionChange(TMP_InputField tMP_InputField)
	{
		for (int i = 0; i < PositionNow.Length; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (!(PositionInputfield[i][j] == tMP_InputField))
				{
					continue;
				}
				if (float.TryParse(tMP_InputField.text, out var result))
				{
					switch (j)
					{
					case 0:
						PositionNow[i].x = result;
						break;
					case 1:
						PositionNow[i].y = result;
						break;
					case 2:
						PositionNow[i].z = result;
						break;
					}
				}
				UpdateInfo();
				return;
			}
		}
	}

	public void GoToBattle()
	{
		base.confirmUI.Init("Save & TestBattle[" + base.NowKeyID + "]?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving", delegate
		{
			base.info?.Save();
			PlayData.init();
			ModEditorV2.TestBattleQueue = base.NowKeyID;
			SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive).completed += delegate
			{
				ModEditorV2.instance.RootGameObject.SetActive(value: false);
				SceneManager.SetActiveScene(SceneManager.GetSceneByName("Battle"));
				UIManager.inst?.TimeMoney?.SetActive(value: true);
				UIManager.inst?.PartyInven?.gameObject.SetActive(value: true);
			};
		});
	}
}
