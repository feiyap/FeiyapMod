using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BasicInfoOption : ModEditorSubPanel
{
	public ListEditorV2 ModSettingEntryInfoEditor;

	public Toggle NeedRestartWhenSettingChangedToggle;

	public Toggle NeedReloadAllWhenEnabledToggle;

	public Toggle NeedRestartWhenEnabledToggle;

	public override string SubPanelTitle => "Mod " + ScriptLocalization.UI_Mod.Option;

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		NeedRestartWhenSettingChangedToggle.SetNoCallback((base.info.BasicInfoDict["NeedRestartWhenSettingChanged"] as JValue)?.Value<bool>() ?? false);
		NeedReloadAllWhenEnabledToggle.SetNoCallback((base.info.BasicInfoDict["NeedReloadAllWhenEnabled"] as JValue)?.Value<bool>() ?? false);
		NeedRestartWhenEnabledToggle.SetNoCallback((base.info.BasicInfoDict["NeedRestartWhenEnabled"] as JValue)?.Value<bool>() ?? false);
		List<ModSettingEntryInfo> list = new List<ModSettingEntryInfo>();
		if (base.info.BasicInfoDict.TryGetValue("ModSettingEntries", out JToken value))
		{
			foreach (JToken item in (value as JArray)?.ToList() ?? new List<JToken>())
			{
				ModSettingEntryInfo modSettingEntryInfo = new ModSettingEntryInfo();
				if (item is JObject)
				{
					JObject jObject = item as JObject;
					modSettingEntryInfo.SettingType = jObject["SettingType"].Value<string>() ?? "ToggleSetting";
					modSettingEntryInfo.SettingKey = jObject["SettingKey"].Value<string>() ?? "";
					modSettingEntryInfo.DisplayName = jObject["DisplayName"].Value<string>() ?? "";
					modSettingEntryInfo.Description = jObject["Description"].Value<string>() ?? "";
					switch (modSettingEntryInfo.SettingType)
					{
					case "ToggleSetting":
						modSettingEntryInfo.InitValue_Toggle = jObject["InitValue"].Value<bool>();
						break;
					case "SliderSetting":
						modSettingEntryInfo.InitValue_Slider = jObject["InitValue"].Value<float>();
						modSettingEntryInfo.Max_Slider = jObject["Max"].Value<float>();
						modSettingEntryInfo.Min_Slider = jObject["Min"].Value<float>();
						modSettingEntryInfo.StepSize_Slider = jObject["StepSize"].Value<float>();
						break;
					case "DropdownSetting":
						modSettingEntryInfo.InitValue_Dropdown = jObject["InitValue"].Value<int>();
						modSettingEntryInfo.Options_Dropdown = ((jObject["Options"] as JArray)?.ToList() ?? new List<JToken>()).Select((JToken jt) => (jt as JValue)?.Value<string>() ?? "").ToList();
						break;
					case "InputFieldSetting":
						modSettingEntryInfo.InitValue_InputField = jObject["InitValue"].Value<string>() ?? "";
						break;
					case "InputFieldSetting_Int":
						modSettingEntryInfo.InitValue_InputFieldInt = jObject["InitValue"].Value<int>();
						break;
					}
				}
				list.Add(modSettingEntryInfo);
			}
		}
		ModSettingEntryInfoEditor.SetDatas(list);
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void ChangeModSetting()
	{
		List<ModSettingEntryInfo> list = ModSettingEntryInfoEditor.Get<ModSettingEntryInfo>();
		List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
		foreach (ModSettingEntryInfo item in list)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["SettingType"] = item.SettingType;
			dictionary["SettingKey"] = item.SettingKey;
			dictionary["DisplayName"] = item.DisplayName;
			dictionary["Description"] = item.Description;
			switch (item.SettingType)
			{
			case "ToggleSetting":
				dictionary["InitValue"] = item.InitValue_Toggle;
				break;
			case "SliderSetting":
				dictionary["InitValue"] = item.InitValue_Slider;
				dictionary["Max"] = item.Max_Slider;
				dictionary["Min"] = item.Min_Slider;
				dictionary["StepSize"] = item.StepSize_Slider;
				break;
			case "DropdownSetting":
				dictionary["InitValue"] = item.InitValue_Dropdown;
				dictionary["Options"] = item.Options_Dropdown;
				break;
			case "InputFieldSetting":
				dictionary["InitValue"] = item.InitValue_InputField;
				break;
			case "InputFieldSetting_Int":
				dictionary["InitValue"] = item.InitValue_InputFieldInt;
				break;
			}
			list2.Add(dictionary);
		}
		Debug.Log(list2.Count);
		JToken jToken = JToken.FromObject(list2);
		if (base.info.BasicInfoDict.TryGetValue("ModSettingEntries", out JToken value))
		{
			if (!JToken.DeepEquals(jToken, value))
			{
				base.info.BasicInfoDict["ModSettingEntries"] = jToken;
				Debug.Log(ModSettingEntryInfoEditor.Get<ModSettingEntryInfo>().Count);
				UpdateInfo();
			}
		}
		else
		{
			base.info.BasicInfoDict["ModSettingEntries"] = jToken;
			Debug.Log(ModSettingEntryInfoEditor.Get<ModSettingEntryInfo>().Count);
			UpdateInfo();
		}
	}

	public void AddModSetting()
	{
		ModSettingEntryInfoEditor.AddData(new ModSettingEntryInfo
		{
			SettingType = "ToggleSetting"
		});
		Debug.Log(ModSettingEntryInfoEditor.Get<ModSettingEntryInfo>().Count);
		ChangeModSetting();
	}

	public void NeedRestartWhenSettingChangedChange(bool NewNeedRestartWhenSettingChanged)
	{
		base.info.BasicInfoDict["NeedRestartWhenSettingChanged"] = NewNeedRestartWhenSettingChanged;
		UpdateInfo();
	}

	public void NeedReloadAllWhenEnabledChange(bool NewNeedReloadAllWhenEnabled)
	{
		base.info.BasicInfoDict["NeedReloadAllWhenEnabled"] = NewNeedReloadAllWhenEnabled;
		UpdateInfo();
	}

	public void NeedRestartWhenEnabledChange(bool NewNeedRestartWhenEnabled)
	{
		base.info.BasicInfoDict["NeedRestartWhenEnabled"] = NewNeedRestartWhenEnabled;
		UpdateInfo();
	}
}
