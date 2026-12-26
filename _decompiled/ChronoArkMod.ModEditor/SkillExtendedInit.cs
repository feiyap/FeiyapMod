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

public class SkillExtendedInit : ModEditorSubPanel_Schema
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField NameInputField;

	public TMP_InputField DescriptionInputField;

	public Image IconImage;

	public string SavedIconImage;

	public Toggle WithIconToggle;

	public bool NowWithIcon;

	public GameObject IconContent;

	public TMP_Dropdown ClassNameDropDown;

	public Toggle DropToggle;

	public GameObject DropContent;

	public Toggle DebuffToggle;

	public TMP_InputField EnforceStringInputField;

	public GameObject NeedCharacter;

	public TMP_InputField NeedCharacterInputfield;

	public TMP_InputField ParticleInputfield;

	public GameObject AlwaysParticle;

	public Toggle AlwaysParticleToggle;

	public Toggle IsOnesInitToggle;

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
			DescriptionInputField.text = (base.Main_Schema.Get("Des", includeGame: true) as JValue)?.Value<string>();
			if (IconImage.sprite == null)
			{
				string text = (base.Main_Schema.Get("IsIcon", includeGame: true) as JValue)?.Value<string>();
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
			if (IconImage.sprite == null && !NowWithIcon)
			{
				IconContent.SetActive(value: false);
				WithIconToggle.SetNoCallback(value: false);
			}
			else
			{
				IconContent.SetActive(value: true);
				WithIconToggle.SetNoCallback(value: true);
			}
			ClassNameDropDown.ClearOptions();
			string text2 = base.Main_Schema.GetFromGameData("ClassName")?.Value<string>();
			List<string> list = new List<string> { "" };
			if (!text2.IsNullOrEmpty())
			{
				list.Add(text2);
			}
			list.AddRange(from t in base.info.GetScripts<Skill_Extended>()
				select t.FullName);
			ClassNameDropDown.AddOptions(list);
			int valueWithoutNotify = ClassNameDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("ClassName", includeGame: true) as JValue)?.Value<string>());
			ClassNameDropDown.SetValueWithoutNotify(valueWithoutNotify);
			DropToggle.SetNoCallback((base.Main_Schema.Get("Drop", includeGame: true) as JValue)?.Value<bool>() ?? false);
			DropContent.SetActive(DropToggle.isOn);
			DebuffToggle.SetNoCallback((base.Main_Schema.Get("Debuff", includeGame: true) as JValue)?.Value<bool>() ?? false);
			EnforceStringInputField.text = (base.Main_Schema.Get("EnforceString", includeGame: true) as JValue)?.Value<string>();
			NeedCharacter.SetActive(DropToggle.isOn && !DebuffToggle.isOn);
			string text3 = (base.Main_Schema.Get("NeedCharacter", includeGame: true) as JValue)?.Value<string>();
			NeedCharacterInputfield.text = text3;
			ParticleInputfield.text = (base.Main_Schema.Get("Particle", includeGame: true) as JValue)?.Value<string>();
			AlwaysParticle.SetActive(!ParticleInputfield.text.IsNullOrEmpty());
			AlwaysParticleToggle.isOn = (base.Main_Schema.Get("AlwaysParticle", includeGame: true) as JValue)?.Value<bool>() ?? false;
			IsOnesInitToggle.isOn = (base.Main_Schema.Get("IsOnesInit", includeGame: true) as JValue)?.Value<bool>() ?? false;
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
		IconImage.sprite = null;
		SavedIconImage = "";
		NowWithIcon = false;
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadChoose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Skill Extended", GDESchemaKeys.SkillExtended, delegate(string s)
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
		ChangeField("Des", NewDescription);
	}

	public void DescriptionDelete()
	{
		DeleteField("Des");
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
			AddSaveTask("IsIcon", text2, text);
			IconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedIconImage = text;
			ChangeField("IsIcon", text2);
		}
	}

	public void ChooseGameIcon()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("SkillExtended Icon", GDESchemaKeys.SkillExtended, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "IsIcon")?.Value<string>());
			if (text != base.Main_Schema.Get("IsIcon", includeGame: true)?.Value<string>())
			{
				base.Main_Schema.RemoveSaveTask("IsIcon");
				IconImage.sprite = null;
				SavedIconImage = "";
				ChangeField("IsIcon", text);
			}
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void IconImageDelete()
	{
		DeleteField("IsIcon", delegate
		{
			SavedIconImage = "";
			IconImage.sprite = null;
		});
	}

	public void WithIconChange(bool v)
	{
		NowWithIcon = v;
		IconImageMakeEmpty();
	}

	public void IconImageMakeEmpty()
	{
		base.Main_Schema.Remove("IsIcon");
		SavedIconImage = "";
		IconImage.sprite = null;
		ChangeField("IsIcon", "");
		UpdateInfo();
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

	public void DropChange(bool NewDrop)
	{
		ChangeField("Drop", NewDrop);
		ChangeField("EnforceString", "");
		ChangeField("NeedCharacter", "");
	}

	public void DropDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Drop,EnforceString,NeedCharacter]?", "", delegate
		{
			base.Main_Schema.Remove("Drop");
			base.Main_Schema.Remove("EnforceString");
			base.Main_Schema.Remove("NeedCharacter");
			UpdateInfo();
		});
	}

	public void DebuffChange(bool NewDebuff)
	{
		ChangeField("Debuff", NewDebuff);
		ChangeField("NeedCharacter", "");
	}

	public void DebuffDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Debuff,NeedCharacter]?", "", delegate
		{
			base.Main_Schema.Remove("Debuff");
			base.Main_Schema.Remove("NeedCharacter");
			UpdateInfo();
		});
	}

	public void EnforceStringChange(string NewEnforceString)
	{
		ChangeField("EnforceString", NewEnforceString);
	}

	public void EnforceStringDelete()
	{
		DeleteField("EnforceString");
	}

	public void NeedCharacter_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("NeedCharacter", GDESchemaKeys.Character, delegate(string s)
		{
			NeedCharacterInputfield.text = s;
			NeedCharacterChange(s);
		}, "name", empty_option: true);
	}

	public void NeedCharacterChange(string NewNeedCharacter)
	{
		ChangeField("NeedCharacter", NewNeedCharacter);
	}

	public void NeedCharacterDelete()
	{
		DeleteField("NeedCharacter");
	}

	public void Particle_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Particle of SkillExtended", GDESchemaKeys.SkillExtended, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "Particle")?.Value<string>());
			ParticleInputfield.text = text;
			ParticleChange(text);
		});
	}

	public void ParticleChange(string NewParticle)
	{
		ChangeField("Particle", NewParticle);
		if (NewParticle.IsNullOrEmpty())
		{
			ChangeField("AlwaysParticle", false);
		}
	}

	public void ParticleDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Particle,AlwaysParticle]?", "", delegate
		{
			base.Main_Schema.Remove("Particle");
			base.Main_Schema.Remove("AlwaysParticle");
			UpdateInfo();
		});
	}

	public void AlwaysParticleChange(bool NewAlwaysParticle)
	{
		ChangeField("AlwaysParticle", NewAlwaysParticle);
	}

	public void AlwaysParticleDelete()
	{
		DeleteField("AlwaysParticle");
	}

	public void IsOnesInitChange(bool NewIsOnesInit)
	{
		ChangeField("IsOnesInit", NewIsOnesInit);
	}

	public void IsOnesInitDelete()
	{
		DeleteField("IsOnesInit");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), base.NowKeyID, "Skill_Extended", GDESchemaKeys.SkillExtended);
	}
}
