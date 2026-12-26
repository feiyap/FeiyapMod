using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod.ModData;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BasicInfoInit : ModEditorSubPanel
{
	public TextMeshProUGUI ModID;

	public TMP_Dropdown LoadModDropdown;

	public TMP_InputField NewModInputField;

	public GameObject Detail;

	public TMP_InputField TitleInputField;

	public TMP_InputField AuthorInputField;

	public TMP_InputField DescriptionInputField;

	public TMP_InputField VersionInputField;

	public Image CoverImage;

	public string SavedCover;

	public Toggle KeyIDWithModIDToggle;

	public override string SubPanelTitle => "Basic";

	public override void ClearInfo()
	{
		base.ClearInfo();
		ModID.text = "";
		Detail.SetActive(value: false);
		TitleInputField.text = "";
		AuthorInputField.text = "";
		DescriptionInputField.text = "";
		VersionInputField.text = "";
		CoverImage.sprite = null;
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		try
		{
			if (base.info == null)
			{
				ModID.text = "";
				Detail.SetActive(value: false);
			}
			else
			{
				Detail.SetActive(value: true);
				ModID.text = (base.info.BasicInfoDict["id"] as JValue)?.Value<string>();
				TitleInputField.text = (base.info.BasicInfoDict["Title"] as JValue)?.Value<string>();
				AuthorInputField.text = (base.info.BasicInfoDict["Author"] as JValue)?.Value<string>();
				DescriptionInputField.text = (base.info.BasicInfoDict["Description"] as JValue)?.Value<string>();
				VersionInputField.text = (base.info.BasicInfoDict["Version"] as JValue)?.Value<string>();
				KeyIDWithModIDToggle.SetNoCallback(base.info.KeyIDWithModID);
				if (CoverImage.sprite == null)
				{
					string text = (base.info.BasicInfoDict["Cover"] as JValue)?.Value<string>();
					if (!text.IsNullOrEmpty())
					{
						CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, text)));
					}
				}
			}
			LoadModDropdown.ClearOptions();
			List<string> list = (from modinfo in ModManager.Mods.Values
				where !modinfo.FromWorkShop
				select modinfo.id).ToList();
			foreach (string loadedMod in ModManager.LoadedMods)
			{
				if (list.Contains(loadedMod))
				{
					list.Remove(loadedMod);
					list.Insert(0, loadedMod);
					Debug.Log(loadedMod);
				}
			}
			LoadModDropdown.AddOptions(list);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void LoadMod()
	{
		string id = LoadModDropdown.options[LoadModDropdown.value].text;
		foreach (string dependency in ModManager.getModInfo(id).Dependencies)
		{
			if (!ModManager.LoadedMods.Contains(dependency))
			{
				base.confirmUI.Init("Please load dependencies of [" + id + "] first", "", null);
				return;
			}
		}
		base.confirmUI.Init("Load [" + id + "]", "Changes that are not saved will be lost.", delegate
		{
			string directoryName = ModManager.getModInfo(id).DirectoryName;
			base.info = new ModEditorInfo(directoryName);
		});
	}

	public void CreateNewMod()
	{
		string id = NewModInputField.text;
		if (id.IsNullOrEmpty())
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "", null);
			return;
		}
		if (ModManager.AllModIDs.Contains(id))
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "Mod with id [" + id + "] exists", null);
			return;
		}
		if (!ModEditorUtil.IsValidClassName(id))
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "Mod id [" + id + "] is invalid", null);
			return;
		}
		string str = ModEditorUtil.ValidFileName(id);
		if (str.IsNullOrEmpty())
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "Mod id [" + id + "] is invalid", null);
		}
		str = ModEditorUtil.ValidFolderName(id);
		if (str.IsNullOrEmpty())
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "Mod id [" + id + "] is invalid", null);
		}
		if (Path.GetDirectoryName(Path.Combine(ModManager.GetModRootFolder2(), str)).PathFix() != ModManager.GetModRootFolder2())
		{
			base.confirmUI.Init("Cannot Create [" + id + "]", "Mod id [" + id + "] is invalid", null);
		}
		base.confirmUI.Init("Create [" + id + "]", "Changes that are not saved will be lost.", delegate
		{
			base.info = ModEditorInfo.CreateNew(id);
		});
	}

	public void TitleChange(string NewTitle)
	{
		base.info.BasicInfoDict["Title"] = NewTitle;
		UpdateInfo();
	}

	public void AuthorChange(string NewAuthor)
	{
		base.info.BasicInfoDict["Author"] = NewAuthor;
		UpdateInfo();
	}

	public void DescriptionChange(string NewDescription)
	{
		base.info.BasicInfoDict["Description"] = NewDescription;
		UpdateInfo();
	}

	public void VersionChange(string NewVersion)
	{
		base.info.BasicInfoDict["Version"] = NewVersion;
		UpdateInfo();
	}

	public static void CoverSave(string SavedCover, string ModIDText, ModEditorInfo info)
	{
		if (!SavedCover.IsNullOrEmpty())
		{
			string path = ModEditorUtil.ValidFileName(ModIDText) + "Cover.png";
			string directoryPath = info.DirectoryPath;
			Directory.CreateDirectory(directoryPath);
			string dest = Path.Combine(directoryPath, path);
			ModEditorUtil.CopyFile(SavedCover, dest, overwrite: true);
		}
	}

	public void CoverChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = ModEditorUtil.ValidFileName(ModID.text) + "Cover.png";
			base.info.SaveTasks.Add(new ModEditorInfo.ModEditorSaveTask
			{
				Key = "ModCover",
				NonGDE = true,
				Del = delegate
				{
					CoverSave(SavedCover, ModID.text, base.info);
				}
			});
			CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedCover = text;
			base.info.BasicInfoDict["Cover"] = text2;
			UpdateInfo();
			if (new FileInfo(text).Length >= 1048576)
			{
				base.confirmUI.Init("Cover is too large", "In order to upload to the Workshop,\n it is recommended to use images that are less than 1MB in size", null);
			}
		}
	}

	public void OnKeyIDWithModIDChange(bool value)
	{
		base.info.KeyIDWithModID = value;
		UpdateInfo();
	}
}
