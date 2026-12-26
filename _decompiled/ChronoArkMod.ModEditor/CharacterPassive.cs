using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod.ModData;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class CharacterPassive : ModEditorSubPanel_Schema
{
	public TMP_InputField PassiveNameInputField;

	public TMP_InputField PassiveDesInputField;

	public TMP_Dropdown PassiveClassNameDropDown;

	public Image PassiveIconImage;

	public string SavedPassiveIcon;

	public TMP_InputField FixedBasicSkill_MainInputfield;

	public Toggle PassiveUnlockLV1Toggle;

	public override string SubPanelTitle => ScriptLocalization.UI_Collections_CharacterInfo.Passive;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		PassiveNameInputField.text = (base.Main_Schema.Get("PassiveName", includeGame: true) as JValue)?.Value<string>();
		PassiveDesInputField.text = (base.Main_Schema.Get("PassiveDes", includeGame: true) as JValue)?.Value<string>();
		PassiveClassNameDropDown.ClearOptions();
		string text = base.Main_Schema.GetFromGameData("PassiveClassName")?.Value<string>();
		List<string> list = new List<string> { "" };
		if (!text.IsNullOrEmpty())
		{
			list.Add(text);
		}
		list.AddRange(from t in base.info.GetScripts<Passive_Char>(new Type[3]
			{
				typeof(Buff),
				typeof(Skill_Extended),
				typeof(EquipBase)
			})
			select t.FullName);
		PassiveClassNameDropDown.AddOptions(list);
		int value = PassiveClassNameDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("PassiveClassName", includeGame: true) as JValue)?.Value<string>());
		PassiveClassNameDropDown.value = value;
		if (PassiveIconImage == null)
		{
			return;
		}
		if (PassiveIconImage.sprite == null)
		{
			string text2 = (base.Main_Schema.Get("PassiveIcon", includeGame: true) as JValue)?.Value<string>();
			if (!text2.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text2, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					PassiveIconImage.sprite = sprite;
				}
				else
				{
					PassiveIconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text2)));
				}
			}
		}
		FixedBasicSkill_MainInputfield.text = (base.Main_Schema.Get("FixedBasicSkill", includeGame: true) as JValue)?.Value<string>();
		if (FixedBasicSkill_MainInputfield.text.IsNullOrEmpty())
		{
			FixedBasicSkill_MainInputfield.text = "null";
		}
		PassiveUnlockLV1Toggle.isOn = (base.Main_Schema.Get("PassiveUnlockLV1", includeGame: true) as JValue)?.Value<bool>() ?? false;
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		PassiveIconImage.sprite = null;
		SavedPassiveIcon = "";
	}

	public void PassiveNameChange(string NewPassiveName)
	{
		ChangeField("PassiveName", NewPassiveName);
	}

	public void PassiveNameDelete()
	{
		DeleteField("PassiveName");
	}

	public void PassiveDesChange(string NewPassiveDes)
	{
		ChangeField("PassiveDes", NewPassiveDes);
	}

	public void PassiveDesDelete()
	{
		DeleteField("PassiveDes");
	}

	public void PassiveClassNameChange(int index)
	{
		string text = PassiveClassNameDropDown.options[index].text;
		ChangeField("PassiveClassName", text);
	}

	public void PassiveClassNameDelete()
	{
		DeleteField("PassiveClassName");
	}

	public static void PassiveIconSave(string NowKeyID, string SavedPassiveIcon)
	{
		if (!SavedPassiveIcon.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(NowKeyID) + "PassiveIcon.png");
			string text = Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedPassiveIcon, dest, overwrite: true);
		}
	}

	public void PassiveIconChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "PassiveIcon.png");
			AddSaveTask("PassiveIcon", text2, text);
			PassiveIconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedPassiveIcon = text;
			ChangeField("PassiveIcon", text2);
		}
	}

	public void PassiveIconDelete()
	{
		DeleteField("PassiveIcon", delegate
		{
			SavedPassiveIcon = "";
			PassiveIconImage.sprite = null;
		});
	}

	public void FixedBasicSkill_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Unchangable Fixed Ability", GDESchemaKeys.Skill, delegate(string s)
		{
			FixedBasicSkill_MainInputfield.text = s;
			FixedBasicSkillChange(s);
		}, "Name", empty_option: false, null_option: true);
	}

	public void FixedBasicSkillChange(string NewFixedBasicSkill)
	{
		ChangeField("FixedBasicSkill", NewFixedBasicSkill);
	}

	public void FixedBasicSkillDelete()
	{
		DeleteField("FixedBasicSkill");
	}

	public void PassiveUnlockLV1Change(bool NewPassiveUnlockLV1)
	{
		ChangeField("PassiveUnlockLV1", NewPassiveUnlockLV1);
	}

	public void PassiveUnlockLV1Delete()
	{
		DeleteField("PassiveUnlockLV1");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), "P_" + base.NowKeyID, "Passive_Char", GDESchemaKeys.Character);
	}
}
