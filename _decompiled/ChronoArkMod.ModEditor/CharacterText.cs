using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterText : ModEditorSubPanel_Schema
{
	private List<CharacterTextChange> changes = new List<CharacterTextChange>();

	public Transform TextChangeAlign;

	public GameObject TextChangePrefab;

	public TextMeshProUGUI PharosLeaderLabel;

	public TMP_InputField PharosLeader_0;

	public TMP_InputField PharosLeader_1;

	public TMP_InputField PharosLeader_2;

	public TextMeshProUGUI WitchLabel;

	public TMP_InputField Witch_0;

	public TMP_InputField Witch_1;

	public TMP_InputField MasterText;

	public override string SubPanelTitle => "Text";

	public override bool interactable
	{
		get
		{
			if (!base.NowKeyID.IsNullOrEmpty())
			{
				return base.info != null;
			}
			return false;
		}
	}

	public static Dictionary<string, string> Field_Text => new Dictionary<string, string>
	{
		["Text_Battle_Idle"] = "Idling in Battle",
		["Text_Battle_ND"] = "Reaching Death's Door",
		["Text_Battle_AllyND"] = "Reaching Death's Door (Other Ally)",
		["Text_Battle_Kill"] = "Killing Enemy",
		["Text_Battle_Start"] = "Battle Start",
		["Text_Battle_Cri"] = "Dealing Critical Damage",
		["Text_Battle_Healed"] = "Healed",
		["Text_Field_Idle"] = "Idling in Field",
		["Text_Field_GetItem"] = "Getting Items from Chests",
		["Text_Field_Potion_P"] = "Using Healing Potion in Field",
		["Text_Character"] = "Other Texts"
	};

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (interactable)
		{
			if (changes.Count == 0)
			{
				foreach (KeyValuePair<string, string> item3 in Field_Text)
				{
					CharacterTextChange component = Object.Instantiate(TextChangePrefab, TextChangeAlign).GetComponent<CharacterTextChange>();
					component.Main = this;
					component.Field = item3.Key;
					component.Label.text = item3.Value;
					changes.Add(component);
				}
			}
			foreach (CharacterTextChange change in changes)
			{
				change.UpdateInfo();
			}
			List<string> list = new List<string>();
			if (base.Main_Schema.Get("Text_PharosLeader", includeGame: true) is JArray jArray)
			{
				foreach (JToken item4 in jArray)
				{
					string item = "";
					if (item4 is JValue)
					{
						string text = (item4 as JValue).Value<string>();
						if (!text.IsNullOrEmpty())
						{
							item = text;
						}
					}
					list.Add(item);
				}
			}
			list.Add("");
			list.Add("");
			list.Add("");
			PharosLeader_0.text = list[0];
			PharosLeader_1.text = list[1];
			PharosLeader_2.text = list[2];
			List<string> list2 = new List<string>();
			if (base.Main_Schema.Get("Text_Witch", includeGame: true) is JArray jArray2)
			{
				foreach (JToken item5 in jArray2)
				{
					string item2 = "";
					if (item5 is JValue)
					{
						string text2 = (item5 as JValue).Value<string>();
						if (!text2.IsNullOrEmpty())
						{
							item2 = text2;
						}
					}
					list2.Add(item2);
				}
			}
			list2.Add("");
			list2.Add("");
			Witch_0.text = list2[0];
			Witch_1.text = list2[1];
			MasterText.text = (base.Main_Schema.Get("Text_MasterTarget", includeGame: true) as JValue)?.Value<string>() ?? "";
		}
		PharosLeaderLabel.text = "About " + LocalizeManager.DBFile.GetTranslation("Enemy/S3_Boss_Pope_name");
		WitchLabel.text = "About " + LocalizeManager.DBFile.GetTranslation("Enemy/S1_WitchBoss_name") + " (using Curse to your character)";
	}

	public void ChangePharosLeader(string s)
	{
		List<string> list = new List<string> { PharosLeader_0.text, PharosLeader_1.text, PharosLeader_2.text };
		ChangeField("Text_PharosLeader", list);
	}

	public void DeletePharosLeader()
	{
		DeleteField("Text_PharosLeader");
	}

	public void ChangeWitch(string s)
	{
		List<string> list = new List<string> { Witch_0.text, Witch_1.text };
		ChangeField("Text_Witch", list);
	}

	public void DeleteWitch()
	{
		DeleteField("Text_Witch");
	}

	public void ChangeMaster(string s)
	{
		ChangeField("Text_MasterTarget", s);
	}

	public void DeleteMaster()
	{
		DeleteField("Text_MasterTarget");
	}
}
