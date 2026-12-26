using System;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class BattlePresetSmallPanel : ModEditorPanel_SchemaSmall
{
	public ListEditorV2 PartyEditor;

	public ListEditorV2 ConsumeItems_ListEditor;

	public TMP_InputField ConsumeItems_InputField;

	public ListEditorV2 Passive_ListEditor;

	public TMP_InputField Passive_InputField;

	public ListEditorV2 LucySkill_ListEditor;

	public TMP_InputField LucySkill_InputField;

	public TMP_InputField APInputfield;

	public TMP_InputField LevelInputfield;

	public override string PanelTitle => "Battle Preset";

	public override string Schema => GDESchemaKeys.Preset;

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
				QuickLoad(GDEItemKeys.Preset_BattleTestPreset2);
				return;
			}
			List<string> list = new List<string>();
			foreach (JToken item in (Get("Party", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item is JValue)
				{
					string text = (item as JValue).Value<string>();
					if (!text.IsNullOrEmpty())
					{
						list.Add(text);
					}
					else
					{
						list.Add(GDEItemKeys.Character_LucyC);
					}
				}
			}
			List<string> list2 = new List<string>();
			foreach (JToken item2 in (Get("PartyBasicSkill", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item2 is JValue)
				{
					string text2 = (item2 as JValue).Value<string>();
					if (!text2.IsNullOrEmpty())
					{
						list2.Add(text2);
					}
					else
					{
						list2.Add(GDEItemKeys.Skill_S_LucyC_2);
					}
				}
			}
			List<List<string>> list3 = new List<List<string>>();
			foreach (JToken item3 in (Get("PartySkills", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				List<string> list4 = new List<string>();
				if (item3 is JArray)
				{
					foreach (JToken item4 in (item3 as JArray)?.ToList() ?? new List<JToken>())
					{
						if (item4 is JValue)
						{
							string text3 = (item4 as JValue).Value<string>();
							if (!text3.IsNullOrEmpty())
							{
								list4.Add(text3);
							}
						}
					}
				}
				list3.Add(list4);
			}
			List<List<string>> list5 = new List<List<string>>();
			foreach (JToken item5 in (Get("PartyEquip", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				List<string> list6 = new List<string>();
				if (item5 is JArray)
				{
					foreach (JToken item6 in (item5 as JArray)?.ToList() ?? new List<JToken>())
					{
						if (item6 is JValue)
						{
							string text4 = (item6 as JValue).Value<string>();
							if (!text4.IsNullOrEmpty())
							{
								list6.Add(text4);
							}
						}
					}
				}
				list5.Add(list6);
			}
			List<BattlePresetParty> list7 = new List<BattlePresetParty>();
			for (int i = 0; i < list.Count; i++)
			{
				BattlePresetParty battlePresetParty = new BattlePresetParty();
				battlePresetParty.Character = list[i];
				if (i < list2.Count)
				{
					battlePresetParty.BasicSkill = list2[i];
				}
				if (i < list3.Count)
				{
					battlePresetParty.Skill = list3[i];
				}
				if (i < list5.Count)
				{
					battlePresetParty.Equip = list5[i];
				}
				list7.Add(battlePresetParty);
			}
			PartyEditor.SetDatas(list7);
			List<string> list8 = new List<string>();
			foreach (JToken item7 in (Get("ConsumeItems", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item7 is JValue)
				{
					string text5 = (item7 as JValue).Value<string>();
					if (!text5.IsNullOrEmpty())
					{
						list8.Add(text5);
					}
				}
			}
			ConsumeItems_ListEditor.SetDatas(list8);
			List<string> list9 = new List<string>();
			foreach (JToken item8 in (Get("Passive", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item8 is JValue)
				{
					string text6 = (item8 as JValue).Value<string>();
					if (!text6.IsNullOrEmpty())
					{
						list9.Add(text6);
					}
				}
			}
			Passive_ListEditor.SetDatas(list9);
			List<string> list10 = new List<string>();
			foreach (JToken item9 in (Get("LucySkill", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item9 is JValue)
				{
					string text7 = (item9 as JValue).Value<string>();
					if (!text7.IsNullOrEmpty())
					{
						list10.Add(text7);
					}
				}
			}
			LucySkill_ListEditor.SetDatas(list10);
			int num = (Get("AP", includeGame: true) as JValue)?.Value<int>() ?? 6;
			APInputfield.text = num.ToString();
			int num2 = (Get("Level", includeGame: true) as JValue)?.Value<int>() ?? 3;
			LevelInputfield.text = num2.ToString();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void ChangeParty()
	{
		List<BattlePresetParty> source = PartyEditor.Get<BattlePresetParty>();
		ChangeField("Party", source.Select((BattlePresetParty b) => b.Character).ToList());
		ChangeField("PartyBasicSkill", source.Select((BattlePresetParty b) => b.BasicSkill).ToList());
		ChangeField("PartySkills", source.Select((BattlePresetParty b) => b.Skill).ToList());
		ChangeField("PartyEquip", source.Select((BattlePresetParty b) => b.Equip).ToList());
	}

	public void AddParty()
	{
		if (PartyEditor.Count >= 4)
		{
			base.confirmUI.Init("Too many characters", "", null);
			return;
		}
		PartyEditor.AddData(new BattlePresetParty
		{
			Character = GDEItemKeys.Character_LucyC,
			BasicSkill = GDEItemKeys.Skill_S_LucyC_2,
			Skill = new List<string> { GDEItemKeys.Skill_S_DebugSkill }
		});
		ChangeParty();
	}

	public void ChangeConsumeItems()
	{
		List<string> list = ConsumeItems_ListEditor.Get<string>();
		ChangeField("ConsumeItems", list);
	}

	public void AddConsumeItems()
	{
		string text = ConsumeItems_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			ConsumeItems_ListEditor.AddData(text);
			ChangeConsumeItems();
		}
	}

	public void Choose_ConsumeItems()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Consume, GDESchemaKeys.Item_Consume, delegate(string s)
		{
			ConsumeItems_InputField.text = s;
		}, "name");
	}

	public void ChangePassive()
	{
		List<string> list = Passive_ListEditor.Get<string>();
		ChangeField("Passive", list);
	}

	public void AddPassive()
	{
		string text = Passive_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Passive_ListEditor.AddData(text);
			ChangePassive();
		}
	}

	public void Choose_Passive()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Passive, GDESchemaKeys.Item_Passive, delegate(string s)
		{
			Passive_InputField.text = s;
		}, "name");
	}

	public void ChangeLucySkill()
	{
		List<string> list = LucySkill_ListEditor.Get<string>();
		ChangeField("LucySkill", list);
	}

	public void AddLucySkill()
	{
		string newItem = LucySkill_InputField.text;
		if (newItem.IsNullOrEmpty())
		{
			return;
		}
		if ((ModEditorV2.instance.GetPanel(GDESchemaKeys.Skill).Get("Category", includeGame: true, newItem) as JValue)?.Value<string>() != GDEItemKeys.SkillCategory_LucySkill)
		{
			base.confirmUI.Init("[" + newItem + "] is not LucySkill", "Are you sure to add?", delegate
			{
				LucySkill_ListEditor.AddData(newItem);
				ChangeLucySkill();
			});
		}
		else
		{
			LucySkill_ListEditor.AddData(newItem);
			ChangeLucySkill();
		}
	}

	public void Choose_LucySkill()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_CharStat.LucySkill_Main, GDESchemaKeys.Skill, delegate(string s)
		{
			LucySkill_InputField.text = s;
		});
	}

	public void APChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("AP", result);
		}
	}

	public void LevelChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("Level", result);
		}
	}
}
