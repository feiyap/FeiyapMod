using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModData;
using Newtonsoft.Json.Linq;
using Steamworks;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BasicInfoWorkshop : ModEditorSubPanel
{
	public TMP_InputField WorkShopIdInputField;

	public TMP_InputField ChangeNoteInputField;

	public TMP_Dropdown VisibilityDropDown;

	public ListEditorV2 TagList_ListEditor;

	public TMP_InputField TagList_InputField;

	public ListEditorV2 Dependencies_ListEditor;

	public TMP_Dropdown Dependencies_Dropdown;

	public Toggle OnlyUploadFilesToggle;

	public override string SubPanelTitle => "Workshop";

	public override bool interactable => ModEditorV2.instance?.info != null;

	public override void UpdateInfo()
	{
		if (!interactable)
		{
			return;
		}
		if (SteamManager.Initialized)
		{
			string personaName = SteamFriends.GetPersonaName();
			if (!personaName.IsNullOrEmpty())
			{
				base.info.BasicInfoDict["Uploader"] = personaName;
			}
		}
		WorkShopIdInputField.text = (base.info.BasicInfoDict["WorkShopId"] as JValue)?.Value<string>();
		ChangeNoteInputField.text = (base.info.BasicInfoDict["ChangeNote"] as JValue)?.Value<string>();
		VisibilityDropDown.ClearOptions();
		VisibilityDropDown.AddOptions(new List<string> { "Public", "Private", "FriendsOnly" });
		int valueWithoutNotify = VisibilityDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.info.BasicInfoDict["Visibility"] as JValue)?.Value<string>());
		VisibilityDropDown.SetValueWithoutNotify(valueWithoutNotify);
		string text = VisibilityDropDown.options[VisibilityDropDown.value].text;
		base.info.BasicInfoDict["Visibility"] = text;
		OnlyUploadFilesToggle.SetNoCallback((base.info.BasicInfoDict["OnlyUploadFiles"] as JValue)?.Value<bool>() ?? false);
		List<string> list = new List<string>();
		foreach (JToken item in (base.info.BasicInfoDict["TagList"] as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item is JValue)
			{
				string text2 = (item as JValue).Value<string>();
				if (!text2.IsNullOrEmpty())
				{
					list.Add(text2);
				}
			}
		}
		TagList_ListEditor.SetDatas(list);
		Dependencies_Dropdown.ClearOptions();
		Dependencies_Dropdown.AddOptions(ModManager.LoadedMods.Where((string id) => id != (base.info.BasicInfoDict["id"] as JValue).Value<string>()).ToList());
		List<string> list2 = new List<string>();
		foreach (JToken item2 in (base.info.BasicInfoDict["Dependencies"] as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item2 is JValue)
			{
				string text3 = (item2 as JValue).Value<string>();
				if (!text3.IsNullOrEmpty())
				{
					list2.Add(text3);
				}
			}
		}
		Dependencies_ListEditor.SetDatas(list2);
	}

	public void WorkShopIdChange(string New)
	{
		base.info.BasicInfoDict["WorkShopId"] = New;
		UpdateInfo();
	}

	public void ChangeNoteChange(string New)
	{
		base.info.BasicInfoDict["ChangeNote"] = New;
		UpdateInfo();
	}

	public void VisibilityChange(int index)
	{
		string text = VisibilityDropDown.options[index].text;
		base.info.BasicInfoDict["Visibility"] = text;
		UpdateInfo();
	}

	public void ChangeTagList()
	{
		List<string> o = TagList_ListEditor.Get<string>();
		base.info.BasicInfoDict["TagList"] = JArray.FromObject(o);
		UpdateInfo();
	}

	public void AddTagList()
	{
		string text = TagList_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			TagList_ListEditor.AddData(text);
			ChangeTagList();
		}
	}

	public void ChangeDependencies()
	{
		List<string> o = Dependencies_ListEditor.Get<string>();
		base.info.BasicInfoDict["Dependencies"] = JArray.FromObject(o);
		UpdateInfo();
	}

	public void AddDependencies()
	{
		string text = Dependencies_Dropdown.options[Dependencies_Dropdown.value].text;
		if (!text.IsNullOrEmpty())
		{
			Dependencies_ListEditor.AddData(text);
			ChangeDependencies();
		}
	}

	public void OnlyUploadFilesChange(bool NewOnlyUploadFiles)
	{
		base.info.BasicInfoDict["OnlyUploadFiles"] = NewOnlyUploadFiles;
		UpdateInfo();
	}

	public void UploadToWorkshop()
	{
		base.confirmUI.Init("Save & Upload To Steam Workshop?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving", delegate
		{
			base.info?.Save();
			ModInfo modInfo = ModManager.getModInfo(base.info.ModID);
			if (modInfo.isUploaderPlaying)
			{
				UnityAction applyDelegate = delegate
				{
					if (modInfo.WorkShopId.IsNullOrEmpty())
					{
						SteamWorkShop.CreateItem(modInfo.DirectoryName, modInfo, EWorkshopFileType.k_EWorkshopFileTypeFirst, modInfo.Visibility, modInfo.ChangeNote, base.confirmUI);
					}
					else
					{
						SteamWorkShop.UploadItemUpdate(modInfo.DirectoryName, modInfo, EWorkshopFileType.k_EWorkshopFileTypeFirst, modInfo.Visibility, modInfo.ChangeNote, base.confirmUI);
					}
				};
				base.confirmUI.Init("Upload", modInfo.Title, applyDelegate);
			}
		});
	}
}
