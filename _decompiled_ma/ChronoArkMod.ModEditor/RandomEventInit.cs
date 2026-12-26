using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class RandomEventInit : ModEditorSubPanel_Schema
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField NameInputField;

	public TMP_InputField DescInputField;

	public TMP_InputField Desc_2StageInputField;

	public TMP_InputField Desc_3StageInputField;

	public TMP_InputField EventDetailsInputField;

	public ListEditorV2 RandomEventInStage_ListEditor;

	public TMP_Dropdown RandomEventInStage_Dropdown;

	public ListEditorV2 UseButtonListEditor;

	public TMP_InputField UseButtonInputField;

	public ListEditorV2 UseButtonTooltipListEditor;

	public TMP_InputField UseButtonTooltipInputField;

	public ListEditorV2 OrderStringsListEditor;

	public TMP_InputField OrderStringsInputField;

	public TMP_Dropdown ClassNameDropDown;

	public override string SubPanelTitle => "Basic";

	public override bool interactable => base.info != null;

	public static Dictionary<string, string> RandomEventInStage_Options => new Dictionary<string, string>
	{
		[GDEItemKeys.Stage_Stage1_1] = ScriptLocalization.UI_Field_StageName._1,
		[GDEItemKeys.Stage_Stage1_2] = ScriptLocalization.UI_Field_StageName._1 + "2",
		[GDEItemKeys.Stage_Stage2_1] = ScriptLocalization.UI_Field_StageName._2,
		[GDEItemKeys.Stage_Stage2_2] = ScriptLocalization.UI_Field_StageName._2 + "2",
		[GDEItemKeys.Stage_Stage3] = ScriptLocalization.UI_Field_StageName._3
	};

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
			NameInputField.text = (base.Main_Schema.Get("Name", includeGame: true) as JValue)?.Value<string>();
			DescInputField.text = (base.Main_Schema.Get("Desc", includeGame: true) as JValue)?.Value<string>();
			Desc_2StageInputField.text = (base.Main_Schema.Get("Desc_2Stage", includeGame: true) as JValue)?.Value<string>();
			Desc_3StageInputField.text = (base.Main_Schema.Get("Desc_3Stage", includeGame: true) as JValue)?.Value<string>();
			EventDetailsInputField.text = (base.Main_Schema.Get("EventDetails", includeGame: true) as JValue)?.Value<string>();
			RandomEventInStage_Dropdown.ClearOptions();
			RandomEventInStage_Dropdown.AddOptions(RandomEventInStage_Options.Values.ToList());
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string key in RandomEventInStage_Options.Keys)
			{
				foreach (JToken item in ModEditorInfo.GameData.gdataGet(key, "RandomEventList") as JArray)
				{
					if (item is JValue && item.Value<string>() == base.NowKeyID)
					{
						hashSet.Add(key);
						break;
					}
				}
			}
			foreach (string myKey in GetRandomEventInStageDel(base.NowKeyID, Create: true).myKeys)
			{
				hashSet.Add(myKey);
			}
			RandomEventInStage_ListEditor.SetDatas(hashSet.Select((string s) => RandomEventInStage_Options[s]).ToList());
			List<string> list = new List<string>();
			foreach (JToken item2 in (base.Main_Schema.Get("UseButton", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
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
			UseButtonListEditor.SetDatas(list);
			List<string> list2 = new List<string>();
			foreach (JToken item3 in (base.Main_Schema.Get("UseButtonTooltip", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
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
			UseButtonTooltipListEditor.SetDatas(list2);
			List<string> list3 = new List<string>();
			foreach (JToken item4 in (base.Main_Schema.Get("OrderStrings", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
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
			OrderStringsListEditor.SetDatas(list3);
			ClassNameDropDown.ClearOptions();
			string text4 = base.Main_Schema.GetFromGameData("Script")?.Value<string>();
			List<string> list4 = new List<string> { "" };
			if (!text4.IsNullOrEmpty())
			{
				list4.Add(text4);
			}
			list4.AddRange(from t in base.info.GetScripts<RandomEventBaseScript>()
				select t.FullName);
			ClassNameDropDown.AddOptions(list4);
			int value = ClassNameDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("Script", includeGame: true) as JValue)?.Value<string>());
			ClassNameDropDown.value = value;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		LoadKeyIDInputField.text = "";
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadChoose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Random Event", GDESchemaKeys.RandomEvent, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
		});
	}

	public void NameChange(string NewName)
	{
		ChangeField("Name", NewName);
	}

	public void NameDelete()
	{
		DeleteField("Name");
	}

	public void DescChange(string NewDesc)
	{
		ChangeField("Desc", NewDesc);
	}

	public void DescDelete()
	{
		DeleteField("Desc");
	}

	public void Desc_2StageChange(string NewDesc_2Stage)
	{
		ChangeField("Desc_2Stage", NewDesc_2Stage);
	}

	public void Desc_2StageDelete()
	{
		DeleteField("Desc_2Stage");
	}

	public void Desc_3StageChange(string NewDesc_3Stage)
	{
		ChangeField("Desc_3Stage", NewDesc_3Stage);
	}

	public void Desc_3StageDelete()
	{
		DeleteField("Desc_3Stage");
	}

	public void EventDetailsChange(string NewEventDetails)
	{
		ChangeField("EventDetails", NewEventDetails);
	}

	public void EventDetailsDelete()
	{
		DeleteField("EventDetails");
	}

	public string GetRandomEventInStageDelPath(string Key = null)
	{
		if (Key.IsNullOrEmpty())
		{
			Key = base.NowKeyID;
		}
		return ModEditorUtil.ValidFileName(Key) + "_RandomEventInStage.json";
	}

	public ModEditorChangeDel GetRandomEventInStageDel(string Key, bool Create = false)
	{
		string randomEventInStageDelPath = GetRandomEventInStageDelPath(Key);
		if (base.info.gdata_ModEditorJson.TryGetValue(randomEventInStageDelPath, out var value) && value != null)
		{
			return value;
		}
		if (Create)
		{
			ModEditorChangeDel modEditorChangeDel = new ModEditorChangeDel();
			modEditorChangeDel.myField = "RandomEventList";
			modEditorChangeDel.myValues["RE_Key"] = Key;
			modEditorChangeDel.MyChangeType = "RandomEventInStage";
			base.info.gdata_ModEditorJson[randomEventInStageDelPath] = modEditorChangeDel;
			modEditorChangeDel.InitInEditor(base.info);
			return modEditorChangeDel;
		}
		return null;
	}

	public void RandomEventInStageDelDelete()
	{
		base.info.gdata_ModEditorJson[GetRandomEventInStageDelPath()] = null;
	}

	public void ChangeRandomEventInStage()
	{
		List<string> list = RandomEventInStage_ListEditor.Get<string>();
		ModEditorChangeDel randomEventInStageDel = GetRandomEventInStageDel(base.NowKeyID, Create: true);
		randomEventInStageDel.myKeys.Clear();
		foreach (string item in list)
		{
			foreach (KeyValuePair<string, string> randomEventInStage_Option in RandomEventInStage_Options)
			{
				if (randomEventInStage_Option.Value == item && !randomEventInStage_Option.Key.IsNullOrEmpty())
				{
					randomEventInStageDel.myKeys.Add(randomEventInStage_Option.Key);
					break;
				}
			}
		}
		UpdateInfo();
	}

	public void DeleteRandomEventInStage()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Appears in Stage]", "", delegate
		{
			RandomEventInStageDelDelete();
			UpdateInfo();
		});
	}

	public void AddRandomEventInStage()
	{
		string text = RandomEventInStage_Dropdown.options[RandomEventInStage_Dropdown.value].text;
		RandomEventInStage_ListEditor.AddData(text);
		ChangeRandomEventInStage();
	}

	public void ChangeUseButtonItem()
	{
		List<string> list = UseButtonListEditor.Get<string>();
		ChangeField("UseButton", list);
	}

	public void DeleteUseButtonItem()
	{
		DeleteField("UseButton");
	}

	public void AddUseButtonItem()
	{
		string text = UseButtonInputField.text;
		if (!text.IsNullOrEmpty())
		{
			UseButtonListEditor.AddData(text);
			ChangeUseButtonItem();
		}
	}

	public void ChangeUseButtonTooltipItem()
	{
		List<string> list = UseButtonTooltipListEditor.Get<string>();
		ChangeField("UseButtonTooltip", list);
	}

	public void DeleteUseButtonTooltipItem()
	{
		DeleteField("UseButtonTooltip");
	}

	public void AddUseButtonTooltipItem()
	{
		string text = UseButtonTooltipInputField.text;
		if (!text.IsNullOrEmpty())
		{
			UseButtonTooltipListEditor.AddData(text);
			ChangeUseButtonTooltipItem();
		}
	}

	public void ChangeOrderStringsItem()
	{
		List<string> list = OrderStringsListEditor.Get<string>();
		ChangeField("OrderStrings", list);
	}

	public void DeleteOrderStringsItem()
	{
		DeleteField("OrderStrings");
	}

	public void AddOrderStringsItem()
	{
		string text = OrderStringsInputField.text;
		if (!text.IsNullOrEmpty())
		{
			OrderStringsListEditor.AddData(text);
			ChangeOrderStringsItem();
		}
	}

	public void ClassNameChange(int index)
	{
		string text = ClassNameDropDown.options[index].text;
		ChangeField("Script", text);
	}

	public void ClassNameDelete()
	{
		DeleteField("Script");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), base.NowKeyID, "RandomEventBaseScript", GDESchemaKeys.RandomEvent);
	}
}
