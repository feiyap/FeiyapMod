using System;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterCampDialogueSmallPanel_Main : ModEditorPanel_SchemaSmall
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField CharAInputfield;

	public TMP_InputField CharBInputfield;

	public ListEditorV2 DialogueTextListEditor;

	public override string PanelTitle => "Camp Dialogue";

	public override string Schema => GDESchemaKeys.SimpleCampDialogue;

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
			CharAInputfield.text = (Get("CharA", includeGame: true) as JValue)?.Value<string>();
			CharBInputfield.text = (Get("CharB", includeGame: true) as JValue)?.Value<string>();
			List<CampDialogueTexts> list = new List<CampDialogueTexts>();
			foreach (JToken item in (Get("Dialogues", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (!(item is JValue))
				{
					continue;
				}
				string text = (item as JValue).Value<string>();
				if (!text.IsNullOrEmpty())
				{
					CampDialogueTexts campDialogueTexts = new CampDialogueTexts();
					if (text.Contains("[A]"))
					{
						campDialogueTexts.isCharA = true;
						campDialogueTexts.Text = text.Replace("[A]", "");
					}
					else
					{
						campDialogueTexts.isCharA = false;
						campDialogueTexts.Text = text.Replace("[B]", "");
					}
					list.Add(campDialogueTexts);
				}
			}
			DialogueTextListEditor.SetDatas(list);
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
		DialogueTextListEditor.Reset();
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadCampDialogue_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Camp Dialogue", GDESchemaKeys.SimpleCampDialogue, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
		}, "Name", empty_option: false, null_option: false, onlygame: false, CantName: true);
	}

	public void CharA_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Related Character A", GDESchemaKeys.Character, delegate(string s)
		{
			CharAInputfield.text = s;
			CharAChange(s);
		}, "name");
	}

	public void CharAChange(string NewCharacter)
	{
		ChangeField("CharA", NewCharacter);
	}

	public void CharADelete()
	{
		DeleteField("CharA");
	}

	public void CharB_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Related Character B", GDESchemaKeys.Character, delegate(string s)
		{
			CharBInputfield.text = s;
			CharBChange(s);
		}, "name");
	}

	public void CharBChange(string NewCharacter)
	{
		ChangeField("CharB", NewCharacter);
	}

	public void CharBDelete()
	{
		DeleteField("CharB");
	}

	public void ChangeDialogueText()
	{
		IEnumerable<string> enumerable = from e in DialogueTextListEditor.Get<CampDialogueTexts>()
			select e.ToString();
		ChangeField("Dialogues", enumerable);
	}

	public void AddDialogueText()
	{
		DialogueTextListEditor.AddData(new CampDialogueTexts());
		ChangeDialogueText();
	}

	public void Delete_DialogueText()
	{
		DeleteField("Dialogues");
	}
}
