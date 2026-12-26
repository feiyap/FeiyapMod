using System;
using System.Collections.Generic;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class SkillPlusKeyWordSmallPanel : ModEditorPanel_SchemaSmall
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadInputfield;

	public TMP_InputField NameInputField;

	public TMP_InputField DescInputField;

	public override string PanelTitle => "SkillKeyword";

	public override string Schema => GDESchemaKeys.SkillKeyword;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("Name", includeGame: false, Key)?.Value<string>();
		yield return Get("Desc", includeGame: false, Key)?.Value<string>();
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
			}
			else
			{
				KeyID.text = base.NowKeyID;
				Detail.SetActive(value: true);
				NameInputField.text = (Get("Name", includeGame: true) as JValue)?.Value<string>();
				DescInputField.text = (Get("Desc", includeGame: true) as JValue)?.Value<string>();
			}
			LoadInputfield.text = "";
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void LoadButtonClick()
	{
		Load(LoadInputfield.text);
	}

	public void Load_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load SkillKeyword", GDESchemaKeys.SkillKeyword, delegate(string s)
		{
			LoadInputfield.text = s;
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

	public void DescriptionChange(string NewDesc)
	{
		ChangeField("Desc", NewDesc);
	}

	public void DescriptionDelete()
	{
		DeleteField("Desc");
	}
}
