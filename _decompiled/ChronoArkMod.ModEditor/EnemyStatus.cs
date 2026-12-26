using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class EnemyStatus : ModEditorSubPanel_Schema
{
	public Transform InputfieldAlign;

	public GameObject InputfieldPrefab;

	internal Dictionary<string, TMP_InputField> Status_InputField = new Dictionary<string, TMP_InputField>();

	public TextMeshProUGUI PreCauculated;

	public ListEditorV2 PlusActCount_ListEditor;

	public TMP_InputField PlusActCount_InputField;

	public override string SubPanelTitle => "Status";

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

	private static Dictionary<string, string> Status_Dictionary => new Dictionary<string, string>
	{
		["atk"] = ScriptLocalization.UI_Collections_CharacterInfo.ATK,
		["reg"] = ScriptLocalization.UI_Collections_CharacterInfo.HEAL,
		["def"] = ScriptLocalization.UI_Collections_MonsterInfo.DEF,
		["cri"] = ScriptLocalization.UI_Collections_CharacterInfo.CRI,
		["dodge"] = ScriptLocalization.UI_Collections_MonsterInfo.DODGE,
		["hit"] = ScriptLocalization.UI_Collections_CharacterInfo.HIT,
		["RES_CC"] = ScriptLocalization.UI_Collections_MonsterInfo.CC + " " + ScriptLocalization.UI_Collections_MonsterInfo.Resist,
		["RES_DEBUFF"] = ScriptLocalization.UI_Collections_MonsterInfo.DEBUFF + " " + ScriptLocalization.UI_Collections_MonsterInfo.Resist,
		["RES_DOT"] = ScriptLocalization.UI_Collections_MonsterInfo.DOT + " " + ScriptLocalization.UI_Collections_MonsterInfo.Resist,
		["maxhp"] = "HP",
		["spd"] = ScriptLocalization.System_StatDesc.Spd.Replace("{0}", "")
	};

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (Status_InputField.Count == 0)
		{
			InputfieldAlign.DestroyAllChildren();
			foreach (KeyValuePair<string, string> item in Status_Dictionary)
			{
				Status_InputField[item.Key] = CreateInputField(item.Value, item.Key);
			}
		}
		foreach (KeyValuePair<string, TMP_InputField> item2 in Status_InputField)
		{
			item2.Value.text = ((base.Main_Schema.Get(item2.Key, includeGame: true) as JValue)?.Value<int>() ?? 0).ToString();
			if (item2.Key == "hit" && item2.Value.text == "0")
			{
				ChangeField("hit", 100);
			}
		}
		List<string> list = new List<string>();
		foreach (JToken item3 in (base.Main_Schema.Get("PlusActCount", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item3 is JValue)
			{
				string text = (item3 as JValue).Value<int>().ToString();
				if (!text.IsNullOrEmpty())
				{
					list.Add(text);
				}
			}
		}
		PlusActCount_ListEditor.SetDatas(list);
		int num = (base.Main_Schema.Get("spd", includeGame: true) as JValue)?.Value<int>() ?? 0;
		PreCauculated.text = $"{3 - num} ~ {5 - num}";
	}

	public TMP_InputField CreateInputField(string Title, string Field)
	{
		GameObject obj = Object.Instantiate(InputfieldPrefab, InputfieldAlign);
		obj.GetComponentInChildren<TextMeshProUGUI>().text = Title;
		obj.GetComponentInChildren<Button>().onClick.RemoveAllListeners();
		obj.GetComponentInChildren<Button>().onClick.AddListener(delegate
		{
			DeleteField(Field);
		});
		TMP_InputField componentInChildren = obj.GetComponentInChildren<TMP_InputField>();
		componentInChildren.onEndEdit.RemoveAllListeners();
		componentInChildren.onEndEdit.AddListener(delegate(string v)
		{
			if (int.TryParse(v, out var result))
			{
				ChangeField(Field, result);
			}
		});
		return componentInChildren;
	}

	public override void ClearInfo()
	{
		PlusActCount_ListEditor.Reset();
		base.ClearInfo();
	}

	public void ChangePlusActCount()
	{
		List<string> source = PlusActCount_ListEditor.Get<string>();
		ChangeField("PlusActCount", source.Select((string s) => int.TryParse(s, out var result) ? result : 0));
	}

	public void AddPlusActCount()
	{
		string text = PlusActCount_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			PlusActCount_ListEditor.AddData(text);
			ChangePlusActCount();
		}
	}

	public void PlusActCountDelete()
	{
		DeleteField("PlusActCount");
	}
}
