using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillKeyWords : ModEditorSubPanel_Schema
{
	public Transform ToggleAlign;

	public GameObject TogglePrefab;

	internal Dictionary<string, Toggle> Field_Toggle = new Dictionary<string, Toggle>();

	public TextMeshProUGUI AutoDeleteLabel;

	public TMP_InputField AutoDeleteInputfield;

	public TMP_InputField CountingInputfield;

	public ListEditorV2 PlusKeywords_ListEditor;

	public override string SubPanelTitle => "Keywords";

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

	private static Dictionary<string, string> KeyWords_Dictionary => new Dictionary<string, string>
	{
		["NODOD"] = "Cannot be dodged",
		["NotCount"] = ScriptLocalization.Battle_Keyword.Quick,
		["NotChuck"] = ScriptLocalization.Battle_Keyword.Fixed,
		["HealSkill"] = "Healing Skill",
		["Disposable"] = ScriptLocalization.Battle_Keyword.OneTime,
		["NoDrop"] = "Unobtainable",
		["IgnoreTaunt"] = ScriptLocalization.Battle_Keyword.IgnoreTaunt,
		["Except"] = ScriptLocalization.Battle_Keyword.Except,
		["NoBasicSkill"] = ScriptLocalization.Battle_Keyword.NoBasicSkill,
		["Basic"] = ScriptLocalization.Battle_Keyword.Basic,
		["Track"] = ScriptLocalization.Battle_Keyword.Track,
		["Fatal"] = ScriptLocalization.Battle_Keyword.Fatal
	};

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (Field_Toggle.Count == 0)
		{
			ToggleAlign.DestroyAllChildren();
			foreach (KeyValuePair<string, string> item in KeyWords_Dictionary)
			{
				Field_Toggle[item.Key] = CreateToggle(item.Value, item.Key);
			}
		}
		foreach (KeyValuePair<string, Toggle> item2 in Field_Toggle)
		{
			item2.Value.isOn = (base.Main_Schema.Get(item2.Key, includeGame: true) as JValue)?.Value<bool>() ?? false;
		}
		AutoDeleteLabel.text = ScriptLocalization.Battle_Keyword.Autodelete.Replace("{0}", "X");
		int num = (base.Main_Schema.Get("AutoDelete", includeGame: true) as JValue)?.Value<int>() ?? 0;
		AutoDeleteInputfield.text = num.ToString();
		int num2 = (base.Main_Schema.Get("Counting", includeGame: true) as JValue)?.Value<int>() ?? 0;
		CountingInputfield.text = num2.ToString();
		List<string> list = new List<string>();
		foreach (JToken item3 in (base.Main_Schema.Get("PlusKeyWords", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item3 is JValue)
			{
				list.Add((item3 as JValue).Value<string>());
			}
		}
		PlusKeywords_ListEditor.SetDatas(list);
	}

	public Toggle CreateToggle(string Title, string Field)
	{
		GameObject obj = Object.Instantiate(TogglePrefab, ToggleAlign);
		obj.GetComponentInChildren<TextMeshProUGUI>().text = Title;
		obj.GetComponentInChildren<Button>().onClick.RemoveAllListeners();
		obj.GetComponentInChildren<Button>().onClick.AddListener(delegate
		{
			DeleteField(Field);
		});
		Toggle componentInChildren = obj.GetComponentInChildren<Toggle>();
		componentInChildren.onValueChanged.RemoveAllListeners();
		componentInChildren.onValueChanged.AddListener(delegate(bool v)
		{
			ChangeField(Field, v);
		});
		return componentInChildren;
	}

	public override void ClearInfo()
	{
		PlusKeywords_ListEditor.Reset();
		base.ClearInfo();
	}

	public void AutoDeleteChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("AutoDelete", result);
		}
	}

	public void AutoDeleteDelete()
	{
		DeleteField("AutoDelete");
	}

	public void CountingChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("Counting", result);
		}
	}

	public void CountingDelete()
	{
		DeleteField("Counting");
	}

	public void ChangePlusKeywords()
	{
		List<string> list = PlusKeywords_ListEditor.Get<string>();
		ChangeField("PlusKeyWords", list);
	}

	public void DeletePlusKeywords()
	{
		DeleteField("PlusKeyWords");
	}

	public void AddPlusKeyWords()
	{
		string nowKeyID = (ModEditorV2.instance.GetPanel(GDESchemaKeys.SkillKeyword) as SkillPlusKeyWordSmallPanel).NowKeyID;
		if (!nowKeyID.IsNullOrEmpty())
		{
			PlusKeywords_ListEditor.AddData(nowKeyID);
			ChangePlusKeywords();
		}
	}
}
