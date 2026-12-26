using System;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterSkinSmallPanel_Main : ModEditorPanel_SchemaSmall
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField SkinNameInputField;

	public TMP_InputField CharacterInputfield;

	public TMP_InputField SkinDescInputField;

	public TMP_InputField TempCharacterInputfield;

	public ListEditorV2 SkillSkins_ListEditor;

	public TMP_InputField VFXChangeSkill_InputField;

	public override string PanelTitle => "Skin";

	public override string Schema => GDESchemaKeys.Character_Skin;

	public override bool interactable => base.info != null;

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
			SkinNameInputField.text = (Get("SkinName", includeGame: true) as JValue)?.Value<string>();
			CharacterInputfield.text = (Get("Character", includeGame: true) as JValue)?.Value<string>();
			SkinDescInputField.text = (Get("SkinDesc", includeGame: true) as JValue)?.Value<string>();
			List<string> list = new List<string>();
			foreach (JToken item in (Get("VFXChangeSkill", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item is JValue)
				{
					string text = (item as JValue).Value<string>();
					if (!text.IsNullOrEmpty())
					{
						list.Add(text);
					}
				}
			}
			SkillSkins_ListEditor.SetDatas(list);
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
		SkillSkins_ListEditor.Reset();
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadSkin_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Skin", GDESchemaKeys.Character_Skin, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
		}, "SkinName");
	}

	public void SkinNameChange(string NewName)
	{
		ChangeField("SkinName", NewName);
	}

	public void SkinNameDelete()
	{
		DeleteField("SkinName");
	}

	public void Character_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Related Character", GDESchemaKeys.Character, delegate(string s)
		{
			CharacterInputfield.text = s;
			CharacterChange(s);
		}, "name");
	}

	public void CharacterChange(string NewCharacter)
	{
		ChangeField("Character", NewCharacter);
	}

	public void CharacterDelete()
	{
		DeleteField("Character");
	}

	public void SkinDescChange(string NewName)
	{
		ChangeField("SkinDesc", NewName);
	}

	public void SkinDescDelete()
	{
		DeleteField("SkinDesc");
	}

	public void TempCharacter_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Temporary Character", GDESchemaKeys.Character, delegate(string s)
		{
			TempCharacterInputfield.text = s;
		}, "name");
	}

	public void CopyToSkin()
	{
		if (!string.IsNullOrEmpty(TempCharacterInputfield.text))
		{
			base.confirmUI.Init("Save&Copy to skin?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving", delegate
			{
				base.info?.Save();
				ModEditorPanel_Schema panel = ModEditorV2.instance.GetPanel(GDESchemaKeys.Character);
				CopyField(panel, "BattleChar");
				CopyField(panel, "FaceOriginChar");
				CopyField(panel, "FaceSmallChar");
				CopyField(panel, "face", "FaceSprite");
				CopyField(panel, "Text_Battle_Idle");
				CopyField(panel, "Text_Battle_ND");
				CopyField(panel, "Text_Battle_AllyND");
				CopyField(panel, "Text_Battle_Kill");
				CopyField(panel, "Text_Battle_Start");
				CopyField(panel, "Text_Battle_Cri");
				CopyField(panel, "Text_Battle_Healed");
				CopyField(panel, "Text_Field_Idle");
				CopyField(panel, "Text_Field_GetItem");
				CopyField(panel, "Text_Field_Potion_P");
				CopyField(panel, "Text_PharosLeader");
				CopyField(panel, "CampSD");
				CopyDel("CampSD");
				CopyDel("BattleChar");
				CopyDel("FaceOriginChar");
				CopyDel("FaceSmallChar");
			});
		}
	}

	public void CopyField(ModEditorPanel_Schema panel, string fieldname, string NewFieldName = null)
	{
		JToken jToken = panel.Get(fieldname, includeGame: true, TempCharacterInputfield.text);
		if (jToken != null)
		{
			ChangeField(NewFieldName ?? fieldname, jToken);
		}
	}

	public void CopyDel(string fieldname)
	{
		ModEditorChangeDel del = base.info.GetDel(TempCharacterInputfield.text, fieldname);
		if (del != null)
		{
			ModEditorChangeDel del2 = base.info.GetDel(base.NowKeyID, fieldname, Create: true);
			del2.myValues = del.myValues.DeepCopy();
			del2.MyChangeType = del.MyChangeType;
		}
		else
		{
			base.info.DeleteDel(base.NowKeyID, fieldname);
		}
	}

	public void DeleteDels()
	{
		base.info.DeleteDel(base.NowKeyID, "CampSD");
		base.info.DeleteDel(base.NowKeyID, "BattleChar");
		base.info.DeleteDel(base.NowKeyID, "FaceOriginChar");
		base.info.DeleteDel(base.NowKeyID, "FaceSmallChar");
	}

	public void ChangeVFXChangeSkill()
	{
		List<string> list = SkillSkins_ListEditor.Get<string>();
		ChangeField("VFXChangeSkill", list);
	}

	public void AddVFXChangeSkill()
	{
		string text = VFXChangeSkill_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			SkillSkins_ListEditor.AddData(text);
			ChangeVFXChangeSkill();
		}
	}

	public void Choose_VFXChangeSkill()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Skill Skin", GDESchemaKeys.VFXSkill, delegate(string s)
		{
			VFXChangeSkill_InputField.text = s;
		}, "Name", empty_option: false, null_option: false, onlygame: false, CantName: true);
	}

	public void Delete_VFXChangeSkill()
	{
		DeleteField("VFXChangeSkill");
	}
}
