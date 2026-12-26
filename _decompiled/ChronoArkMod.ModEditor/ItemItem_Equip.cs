using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ItemItem_Equip : ItemSubPanel
{
	public TMP_Dropdown ItemclassDropDown;

	public TMP_Dropdown Equip_ScriptDropDown;

	public Toggle OffToggle;

	public GameObject NoDrop;

	public Toggle NoDropToggle;

	public override void UpdateItemInfo()
	{
		ItemclassDropDown.ClearOptions();
		ItemclassDropDown.AddOptions(ModEditorInfo.GetGameKey(GDESchemaKeys.ItemClass));
		int valueWithoutNotify = ItemclassDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("Itemclass", includeGame: true) as JValue)?.Value<string>());
		ItemclassDropDown.SetValueWithoutNotify(valueWithoutNotify);
		string text = ItemclassDropDown.options[ItemclassDropDown.value].text;
		base.SchemaPanel.ChangeField("Itemclass", text);
		Equip_ScriptDropDown.ClearOptions();
		string text2 = base.SchemaPanel.GetFromGameData("Equip_Script")?.Value<string>();
		List<string> list = new List<string> { "" };
		if (!text2.IsNullOrEmpty())
		{
			list.Add(text2);
		}
		list.AddRange(from t in base.info.GetScripts<EquipBase>()
			select t.FullName);
		Equip_ScriptDropDown.AddOptions(list);
		int valueWithoutNotify2 = Equip_ScriptDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("Equip_Script", includeGame: true) as JValue)?.Value<string>());
		Equip_ScriptDropDown.SetValueWithoutNotify(valueWithoutNotify2);
		OffToggle.SetNoCallback((base.SchemaPanel.Get("Off", includeGame: true) as JValue)?.Value<bool>() ?? false);
		NoDropToggle.SetNoCallback((base.SchemaPanel.Get("NoDrop", includeGame: true) as JValue)?.Value<bool>() ?? false);
		NoDrop.SetActive(!OffToggle.isOn);
	}

	public void ItemclassChange(int index)
	{
		string text = ItemclassDropDown.options[index].text;
		base.SchemaPanel.ChangeField("Itemclass", text);
	}

	public void ItemclassDelete()
	{
		base.SchemaPanel.DeleteField("Itemclass");
	}

	public void Equip_ScriptChange(int index)
	{
		string text = Equip_ScriptDropDown.options[index].text;
		base.SchemaPanel.ChangeField("Equip_Script", text);
	}

	public void Equip_ScriptDelete()
	{
		base.SchemaPanel.DeleteField("Equip_Script");
	}

	public void OffChange(bool NewOff)
	{
		base.SchemaPanel.ChangeField("Off", NewOff);
		NoDropChange(NewOff);
	}

	public void OffDelete()
	{
		base.confirmUI.Init("Delete [" + base.SchemaPanel.NowKeyID + "] [Off,NoDrop]?", "", delegate
		{
			base.SchemaPanel.Remove("Off");
			base.SchemaPanel.Remove("NoDrop");
			UpdateInfo();
		});
	}

	public void NoDropChange(bool NewNoDrop)
	{
		base.SchemaPanel.ChangeField("NoDrop", NewNoDrop);
	}

	public void NoDropDelete()
	{
		base.SchemaPanel.DeleteField("NoDrop");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.SchemaPanel.KeyInfo(base.SchemaPanel.NowKeyID), base.SchemaPanel.NowKeyID, "EquipBase", GDESchemaKeys.Item_Equip);
	}
}
