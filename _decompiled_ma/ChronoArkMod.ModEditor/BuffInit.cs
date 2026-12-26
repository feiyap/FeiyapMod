using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod.ModData;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BuffInit : ModEditorSubPanel_Schema
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField NameInputField;

	public TMP_InputField DescriptionInputField;

	public Image IconImage;

	public string SavedIconImage;

	public SkillEffectSmallPanel TickPanel;

	public Toggle UseTick;

	public Toggle HideToggle;

	public Toggle IsFieldBuffToggle;

	public Toggle CantdisableToggle;

	public TMP_InputField MaxStackInputfield;

	public TMP_InputField LifeTimeInputfield;

	public TMP_Dropdown ClassNameDropDown;

	public Toggle DebuffToggle;

	public GameObject Debuff;

	public GameObject TagPlus;

	public TMP_Dropdown BuffTagDropDown;

	public TMP_InputField TagPerInputfield;

	public override string SubPanelTitle => "Basic";

	public override bool interactable => base.info != null;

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
			DescriptionInputField.text = (base.Main_Schema.Get("Description", includeGame: true) as JValue)?.Value<string>();
			if (IconImage.sprite == null)
			{
				string text = (base.Main_Schema.Get("Icon", includeGame: true) as JValue)?.Value<string>();
				if (!text.IsNullOrEmpty())
				{
					Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
					if (sprite != null)
					{
						IconImage.sprite = sprite;
					}
					else
					{
						IconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text)));
					}
				}
			}
			string text2 = (base.Main_Schema.Get("Tick", includeGame: true) as JValue)?.Value<string>();
			if (!text2.IsNullOrEmpty() && text2 != "null" && text2 != GDEItemKeys.SkillEffect_SE_Null)
			{
				TickPanel.QuickLoad(text2);
				UseTick.SetNoCallback(value: true);
			}
			else
			{
				TickPanel.QuickDelete();
				UseTick.SetNoCallback(value: false);
			}
			HideToggle.isOn = (base.Main_Schema.Get("Hide", includeGame: true) as JValue)?.Value<bool>() ?? false;
			IsFieldBuffToggle.isOn = (base.Main_Schema.Get("IsFieldBuff", includeGame: true) as JValue)?.Value<bool>() ?? false;
			CantdisableToggle.isOn = (base.Main_Schema.Get("Cantdisable", includeGame: true) as JValue)?.Value<bool>() ?? false;
			int num = (base.Main_Schema.Get("MaxStack", includeGame: true) as JValue)?.Value<int>() ?? 0;
			MaxStackInputfield.text = num.ToString();
			int num2 = (base.Main_Schema.Get("LifeTime", includeGame: true) as JValue)?.Value<int>() ?? 0;
			LifeTimeInputfield.text = num2.ToString();
			ClassNameDropDown.ClearOptions();
			string text3 = base.Main_Schema.GetFromGameData("ClassName")?.Value<string>();
			List<string> list = new List<string> { "" };
			if (!text3.IsNullOrEmpty())
			{
				list.Add(text3);
			}
			list.AddRange(from t in base.info.GetScripts<Buff>()
				select t.FullName);
			ClassNameDropDown.AddOptions(list);
			int value = ClassNameDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("ClassName", includeGame: true) as JValue)?.Value<string>());
			ClassNameDropDown.value = value;
			DebuffToggle.SetNoCallback((base.Main_Schema.Get("Debuff", includeGame: true) as JValue)?.Value<bool>() ?? false);
			Debuff.SetActive(DebuffToggle.isOn);
			BuffTagDropDown.ClearOptions();
			BuffTagDropDown.options.Add(new TMP_Dropdown.OptionData("null"));
			BuffTagDropDown.AddOptions(ModEditorInfo.GetGameKey(GDESchemaKeys.BuffTag));
			int num3 = BuffTagDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("BuffTag", includeGame: true) as JValue)?.Value<string>());
			BuffTagDropDown.SetValueWithoutNotify(num3);
			string text4 = BuffTagDropDown.options[BuffTagDropDown.value].text;
			ChangeField("BuffTag", text4);
			TagPlus.SetActive(num3 != 0);
			int num4 = (base.Main_Schema.Get("TagPer", includeGame: true) as JValue)?.Value<int>() ?? 0;
			TagPerInputfield.text = num4.ToString();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		TickPanel.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		LoadKeyIDInputField.text = "";
		IconImage.sprite = null;
		SavedIconImage = "";
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadChoose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Buff", GDESchemaKeys.Buff, delegate(string s)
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

	public void DescriptionChange(string NewDescription)
	{
		ChangeField("Description", NewDescription);
	}

	public void DescriptionDelete()
	{
		DeleteField("Description");
	}

	public void IconImageSave()
	{
		if (!SavedIconImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "_Icon.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedIconImage, dest, overwrite: true);
		}
	}

	public void IconImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "_Icon.png");
			AddSaveTask("Icon", text2, text);
			IconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedIconImage = text;
			ChangeField("Icon", text2);
		}
	}

	public void IconImageDelete()
	{
		DeleteField("Icon", delegate
		{
			SavedIconImage = "";
			IconImage.sprite = null;
		});
	}

	public void ChooseGameIcon()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Buff Icon", GDESchemaKeys.Buff, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "Icon")?.Value<string>());
			if (text != base.Main_Schema.Get("Icon", includeGame: true)?.Value<string>())
			{
				base.Main_Schema.RemoveSaveTask("Icon");
				IconImage.sprite = null;
				SavedIconImage = "";
				ChangeField("Icon", text);
			}
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void UseTickChange(bool value)
	{
		if (value)
		{
			string text = (base.Main_Schema.GetFromGameData("Tick") as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty() && text != "null" && text != GDEItemKeys.SkillEffect_SE_Null)
			{
				TickPanel.QuickLoad(text);
			}
			else
			{
				TickPanel.QuickLoad("SE_Tick_" + base.NowKeyID);
			}
			ChangeField("Tick", TickPanel.NowKeyID);
			UpdateInfo();
			return;
		}
		base.confirmUI.Init("Delete " + TickPanel.Schema + " [" + TickPanel.NowKeyID + "]?", "", delegate
		{
			TickPanel.QuickDelete();
			ChangeField("Tick", "null");
			UpdateInfo();
		});
		UpdateInfo();
	}

	public void HideChange(bool NewHide)
	{
		ChangeField("Hide", NewHide);
	}

	public void HideDelete()
	{
		DeleteField("Hide");
	}

	public void IsFieldBuffChange(bool NewIsFieldBuff)
	{
		ChangeField("IsFieldBuff", NewIsFieldBuff);
	}

	public void IsFieldBuffDelete()
	{
		DeleteField("IsFieldBuff");
	}

	public void CantdisableChange(bool NewCantdisable)
	{
		ChangeField("Cantdisable", NewCantdisable);
	}

	public void CantdisableDelete()
	{
		DeleteField("Cantdisable");
	}

	public void MaxStackChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("MaxStack", result);
		}
	}

	public void MaxStackDelete()
	{
		DeleteField("MaxStack");
	}

	public void LifeTimeChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("LifeTime", result);
		}
	}

	public void LifeTimeDelete()
	{
		DeleteField("LifeTime");
	}

	public void ClassNameChange(int index)
	{
		string text = ClassNameDropDown.options[index].text;
		ChangeField("ClassName", text);
	}

	public void ClassNameDelete()
	{
		DeleteField("ClassName");
	}

	public void DebuffChange(bool NewDebuff)
	{
		ChangeField("Debuff", NewDebuff);
		ChangeField("BuffTag", "null");
		ChangeField("TagPer", 0);
	}

	public void DebuffDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Debuff,BuffTag,TagPer]?", "", delegate
		{
			base.Main_Schema.Remove("Debuff");
			base.Main_Schema.Remove("BuffTag");
			base.Main_Schema.Remove("TagPer");
			UpdateInfo();
		});
	}

	public void BuffTagChange(int index)
	{
		string text = BuffTagDropDown.options[index].text;
		ChangeField("BuffTag", text);
		ChangeField("TagPer", 0);
	}

	public void BuffTagDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [BuffTag,TagPer]?", "", delegate
		{
			base.Main_Schema.Remove("BuffTag");
			base.Main_Schema.Remove("TagPer");
			UpdateInfo();
		});
	}

	public void TagPerChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("TagPer", result);
		}
	}

	public void TagPerDelete()
	{
		DeleteField("TagPer");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), base.NowKeyID, "Buff", GDESchemaKeys.Buff);
	}
}
