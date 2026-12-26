using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillSkillEffect : ModEditorSubPanel_Schema
{
	public SkillEffectSmallPanel EffectTargetPanel;

	public Toggle UseEffectTarget;

	public SkillEffectSmallPanel EffectSelfPanel;

	public Toggle UseEffectSelf;

	public ListEditorV2 SkillExtendedScript_ListEditor;

	public TMP_Dropdown SkillExtendedScriptDropdown;

	public ListEditorV2 SkillExtendedItem_ListEditor;

	public TMP_InputField SkillExtendedItem_InputField;

	public TMP_InputField PlusSkillViewInputfield;

	public override string SubPanelTitle => "Skill Effect";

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

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		string text = (base.Main_Schema.Get("Effect_Target", includeGame: true) as JValue)?.Value<string>();
		if (!text.IsNullOrEmpty() && text != "null" && text != GDEItemKeys.SkillEffect_SE_Null)
		{
			EffectTargetPanel.QuickLoad(text);
			UseEffectTarget.SetNoCallback(value: true);
		}
		else
		{
			EffectTargetPanel.QuickDelete();
			UseEffectTarget.SetNoCallback(value: false);
		}
		string text2 = (base.Main_Schema.Get("Effect_Self", includeGame: true) as JValue)?.Value<string>();
		if (!text2.IsNullOrEmpty() && text2 != "null" && text2 != GDEItemKeys.SkillEffect_SE_Null)
		{
			EffectSelfPanel.QuickLoad(text2);
			UseEffectSelf.SetNoCallback(value: true);
		}
		else
		{
			EffectSelfPanel.QuickDelete();
			UseEffectSelf.SetNoCallback(value: false);
		}
		SkillExtendedScriptDropdown.ClearOptions();
		JArray jArray = base.Main_Schema.GetFromGameData("SkillExtended") as JArray;
		List<string> list = new List<string>();
		if (jArray != null)
		{
			foreach (JToken item in jArray)
			{
				if (item is JValue)
				{
					string text3 = (item as JValue).Value<string>();
					if (!text3.IsNullOrEmpty())
					{
						list.Add(text3);
					}
				}
			}
		}
		list.AddRange(from t in base.info.GetScripts<Skill_Extended>()
			select t.FullName);
		SkillExtendedScriptDropdown.AddOptions(list);
		List<string> list2 = new List<string>();
		foreach (JToken item2 in (base.Main_Schema.Get("SkillExtended", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item2 is JValue)
			{
				string text4 = (item2 as JValue).Value<string>();
				if (!text4.IsNullOrEmpty())
				{
					list2.Add(text4);
				}
			}
		}
		SkillExtendedScript_ListEditor.SetDatas(list2);
		List<string> list3 = new List<string>();
		foreach (JToken item3 in (base.Main_Schema.Get("SKillExtendedItem", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item3 is JValue)
			{
				string text5 = (item3 as JValue).Value<string>();
				if (!text5.IsNullOrEmpty())
				{
					list3.Add(text5);
				}
			}
		}
		SkillExtendedItem_ListEditor.SetDatas(list3);
		string text6 = (base.Main_Schema.Get("PlusSkillView", includeGame: true) as JValue)?.Value<string>();
		if (text6.IsNullOrEmpty())
		{
			text6 = "";
		}
		if (text6 == "null")
		{
			text6 = "";
			PlusSkillViewChange("");
		}
		PlusSkillViewInputfield.text = text6;
	}

	public override void ClearInfo()
	{
		EffectTargetPanel.ClearInfo();
		EffectSelfPanel.ClearInfo();
		base.ClearInfo();
	}

	public void UseEffectTargetChange(bool value)
	{
		if (value)
		{
			string text = (base.Main_Schema.GetFromGameData("Effect_Target") as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty() && text != "null" && text != GDEItemKeys.SkillEffect_SE_Null)
			{
				EffectTargetPanel.QuickLoad(text);
			}
			else
			{
				EffectTargetPanel.QuickLoad("SE_T_" + base.NowKeyID);
			}
			ChangeField("Effect_Target", EffectTargetPanel.NowKeyID);
			UpdateInfo();
			return;
		}
		base.confirmUI.Init("Delete " + EffectTargetPanel.Schema + " [" + EffectTargetPanel.NowKeyID + "]?", "", delegate
		{
			EffectTargetPanel.QuickDelete();
			ChangeField("Effect_Target", "null");
			UpdateInfo();
		});
		UpdateInfo();
	}

	public void UseEffectSelfChange(bool value)
	{
		if (value)
		{
			string text = (base.Main_Schema.GetFromGameData("Effect_Self") as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty() && text != "null" && text != GDEItemKeys.SkillEffect_SE_Null)
			{
				EffectSelfPanel.QuickLoad(text);
			}
			else
			{
				EffectSelfPanel.QuickLoad("SE_S_" + base.NowKeyID);
			}
			ChangeField("Effect_Self", EffectSelfPanel.NowKeyID);
			UpdateInfo();
			return;
		}
		base.confirmUI.Init("Delete " + EffectSelfPanel.Schema + " [" + EffectSelfPanel.NowKeyID + "]?", "", delegate
		{
			EffectSelfPanel.QuickDelete();
			ChangeField("Effect_Self", "null");
			UpdateInfo();
		});
		UpdateInfo();
	}

	public void ChangeSkillExtendedScript()
	{
		List<string> list = SkillExtendedScript_ListEditor.Get<string>();
		ChangeField("SkillExtended", list);
	}

	public void DeleteSkillExtendedScript()
	{
		DeleteField("SkillExtended");
	}

	public void AddSkillExtendedScript()
	{
		string text = SkillExtendedScriptDropdown.options[SkillExtendedScriptDropdown.value].text;
		if (!text.IsNullOrEmpty())
		{
			SkillExtendedScript_ListEditor.AddData(text);
			ChangeSkillExtendedScript();
		}
	}

	public void ChangeSkillExtendedItem()
	{
		List<string> list = SkillExtendedItem_ListEditor.Get<string>();
		ChangeField("SKillExtendedItem", list);
	}

	public void DeleteSKillExtendedItem()
	{
		DeleteField("SKillExtendedItem");
	}

	public void AddSKillExtendedItem()
	{
		string text = SkillExtendedItem_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			SkillExtendedItem_ListEditor.AddData(text);
			ChangeSkillExtendedItem();
		}
	}

	public void Choose_SkillExtendedItem()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Skill Extended (Data)", GDESchemaKeys.SkillExtended, delegate(string s)
		{
			SkillExtendedItem_InputField.text = s;
		});
	}

	public void LPlusSkillView_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("PlusSkillView", GDESchemaKeys.Skill, delegate(string s)
		{
			PlusSkillViewInputfield.text = s;
			PlusSkillViewChange(s);
		}, "Name", empty_option: true);
	}

	public void PlusSkillViewChange(string NewPlusSkillView)
	{
		ChangeField("PlusSkillView", NewPlusSkillView);
	}

	public void PlusSkillViewDelete()
	{
		DeleteField("PlusSkillView");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), base.NowKeyID, "Skill_Extended", GDESchemaKeys.Skill);
	}
}
