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

public class ItemItem_Passive : ItemSubPanel
{
	public TMP_Dropdown passive_scriptDropDown;

	public Toggle OffToggle;

	public GameObject NoDrop;

	public Toggle NoDropToggle;

	public Toggle UnchangeableToggle;

	public Toggle LastAreaNoDropToggle;

	public Toggle LastBattleNoDropToggle;

	public override void UpdateItemInfo()
	{
		passive_scriptDropDown.ClearOptions();
		string text = base.SchemaPanel.GetFromGameData("passive_script")?.Value<string>();
		List<string> list = new List<string> { "" };
		if (!text.IsNullOrEmpty())
		{
			list.Add(text);
		}
		list.AddRange(from t in base.info.GetScripts<PassiveItemBase>()
			select t.FullName);
		passive_scriptDropDown.AddOptions(list);
		int valueWithoutNotify = passive_scriptDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("passive_script", includeGame: true) as JValue)?.Value<string>());
		passive_scriptDropDown.SetValueWithoutNotify(valueWithoutNotify);
		OffToggle.SetNoCallback((base.SchemaPanel.Get("Off", includeGame: true) as JValue)?.Value<bool>() ?? false);
		NoDropToggle.SetNoCallback((base.SchemaPanel.Get("NoDrop", includeGame: true) as JValue)?.Value<bool>() ?? false);
		NoDrop.SetActive(!OffToggle.isOn);
		UnchangeableToggle.SetNoCallback((base.SchemaPanel.Get("Unchangeable", includeGame: true) as JValue)?.Value<bool>() ?? false);
		LastAreaNoDropToggle.SetNoCallback((base.SchemaPanel.Get("LastAreaNoDrop", includeGame: true) as JValue)?.Value<bool>() ?? false);
		LastBattleNoDropToggle.SetNoCallback((base.SchemaPanel.Get("LastBattleNoDrop", includeGame: true) as JValue)?.Value<bool>() ?? false);
	}

	public void passive_scriptChange(int index)
	{
		string text = passive_scriptDropDown.options[index].text;
		base.SchemaPanel.ChangeField("passive_script", text);
	}

	public void passive_scriptDelete()
	{
		base.SchemaPanel.DeleteField("passive_script");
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

	public void UnchangeableChange(bool NewUnchangeable)
	{
		base.SchemaPanel.ChangeField("Unchangeable", NewUnchangeable);
	}

	public void UnchangeableDelete()
	{
		base.SchemaPanel.DeleteField("Unchangeable");
	}

	public void LastAreaNoDropChange(bool NewLastAreaNoDrop)
	{
		base.SchemaPanel.ChangeField("LastAreaNoDrop", NewLastAreaNoDrop);
	}

	public void LastAreaNoDropDelete()
	{
		base.SchemaPanel.DeleteField("LastAreaNoDrop");
	}

	public void LastBattleNoDropChange(bool NewLastBattleNoDrop)
	{
		base.SchemaPanel.ChangeField("LastBattleNoDrop", NewLastBattleNoDrop);
	}

	public void LastBattleNoDropDelete()
	{
		base.SchemaPanel.DeleteField("LastBattleNoDrop");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.SchemaPanel.KeyInfo(base.SchemaPanel.NowKeyID), base.SchemaPanel.NowKeyID, "PassiveItemBase", GDESchemaKeys.Item_Passive);
	}
}
