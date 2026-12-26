using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class ItemItem_Consume : ItemSubPanel
{
	public TMP_Dropdown FieldUseDropDown;

	public GameObject Target;

	public TMP_Dropdown Target_Dropdown;

	public TMP_InputField BattleUseInputfield;

	public TMP_InputField StackInputfield;

	public TMP_InputField PriceInputfield;

	public TMP_Dropdown itemClassDropDown;

	private static Dictionary<string, string> Target_Dictionary_ForConsume => new Dictionary<string, string>
	{
		["null"] = "",
		[GDEItemKeys.s_targettype_ally] = ScriptLocalization.Battle_Target.Ally,
		[GDEItemKeys.s_targettype_deathally] = ScriptLocalization.UI_ResultUI.Dead
	};

	public override void UpdateItemInfo()
	{
		itemClassDropDown.ClearOptions();
		itemClassDropDown.AddOptions(ModEditorInfo.GetGameKey(GDESchemaKeys.ItemClass));
		int valueWithoutNotify = itemClassDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("itemClass", includeGame: true) as JValue)?.Value<string>());
		itemClassDropDown.SetValueWithoutNotify(valueWithoutNotify);
		string text = itemClassDropDown.options[itemClassDropDown.value].text;
		base.SchemaPanel.ChangeField("itemClass", text);
		int num = (base.SchemaPanel.Get("Stack", includeGame: true) as JValue)?.Value<int>() ?? 0;
		StackInputfield.text = num.ToString();
		int num2 = (base.SchemaPanel.Get("Price", includeGame: true) as JValue)?.Value<int>() ?? 0;
		PriceInputfield.text = num2.ToString();
		string text2 = (base.SchemaPanel.Get("BattleUse", includeGame: true) as JValue)?.Value<string>();
		BattleUseInputfield.text = text2;
		base.SchemaPanel.ChangeField("active_battle", !BattleUseInputfield.text.IsNullOrEmpty());
		FieldUseDropDown.ClearOptions();
		string text3 = base.SchemaPanel.GetFromGameData("FieldUse")?.Value<string>();
		List<string> list = new List<string> { "" };
		if (!text3.IsNullOrEmpty())
		{
			list.Add(text3);
		}
		list.AddRange(from t in base.info.GetScripts<UseitemBase>()
			select t.FullName);
		FieldUseDropDown.AddOptions(list);
		int valueWithoutNotify2 = FieldUseDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("FieldUse", includeGame: true) as JValue)?.Value<string>());
		FieldUseDropDown.SetValueWithoutNotify(valueWithoutNotify2);
		base.SchemaPanel.ChangeField("active_field", FieldUseDropDown.value != 0);
		Target.SetActive(FieldUseDropDown.value != 0);
		Target_Dropdown.ClearOptions();
		Target_Dropdown.AddOptions(Target_Dictionary_ForConsume.Values.ToList());
		int valueWithoutNotify3 = 0;
		string target = (base.SchemaPanel.Get("Target", includeGame: true) as JValue)?.Value<string>();
		if (target != null && Target_Dictionary_ForConsume.ContainsKey(target))
		{
			valueWithoutNotify3 = Target_Dropdown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == Target_Dictionary_ForConsume[target]);
		}
		Target_Dropdown.SetValueWithoutNotify(valueWithoutNotify3);
	}

	public void FieldUseChange(int index)
	{
		string text = FieldUseDropDown.options[index].text;
		base.SchemaPanel.ChangeField("FieldUse", text);
		base.SchemaPanel.ChangeField("Target", "null");
	}

	public void FieldUseDelete()
	{
		base.confirmUI.Init("Delete [" + base.SchemaPanel.NowKeyID + "] [FieldUse,Target]?", "", delegate
		{
			base.SchemaPanel.Remove("FieldUse");
			base.SchemaPanel.Remove("Target");
			UpdateInfo();
		});
	}

	public void TargetChange(int index)
	{
		string text = Target_Dropdown.options[index].text;
		string key = Target_Dictionary_ForConsume.First((KeyValuePair<string, string> kvp) => kvp.Value == text).Key;
		base.SchemaPanel.ChangeField("Target", key);
	}

	public void TargetDelete()
	{
		base.SchemaPanel.DeleteField("Target");
	}

	public void BattleUse_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Use in Battle(Skill)", GDESchemaKeys.Skill, delegate(string s)
		{
			BattleUseInputfield.text = s;
			BattleUseChange(s);
		}, "Name", empty_option: true);
	}

	public void BattleUseChange(string NewBattleUse)
	{
		base.SchemaPanel.ChangeField("BattleUse", NewBattleUse);
	}

	public void BattleUseDelete()
	{
		base.SchemaPanel.DeleteField("BattleUse");
	}

	public void StackChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			base.SchemaPanel.ChangeField("Stack", result);
		}
	}

	public void StackDelete()
	{
		base.SchemaPanel.DeleteField("Stack");
	}

	public void PriceChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			base.SchemaPanel.ChangeField("Price", result);
		}
	}

	public void PriceDelete()
	{
		base.SchemaPanel.DeleteField("Price");
	}

	public void itemClassChange(int index)
	{
		string text = itemClassDropDown.options[index].text;
		base.SchemaPanel.ChangeField("itemClass", text);
	}

	public void itemClassDelete()
	{
		base.SchemaPanel.DeleteField("itemClass");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.SchemaPanel.KeyInfo(base.SchemaPanel.NowKeyID), base.SchemaPanel.NowKeyID, "UseitemBase", GDESchemaKeys.Item_Consume);
	}
}
