using System;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class SkillEffectSmallPanel : ModEditorPanel_SchemaSmall
{
	public string SkillEffectType;

	public TMP_Dropdown TypeDropdown;

	public GameObject DMGPer_GameObject;

	public GameObject DMGBase_GameObject;

	public GameObject Hit_GameObject;

	public GameObject HealPer_GameObject;

	public GameObject HealBase_GameObject;

	public GameObject HealMaxHP_GameObject;

	public GameObject HealType_GameObject;

	public TMP_InputField DMG_PerInputfield;

	public TMP_InputField DMG_BaseInputfield;

	public TMP_InputField CRIInputfield;

	public TMP_InputField HITInputfield;

	public TMP_InputField HEAL_PerInputfield;

	public TMP_InputField HEAL_BaseInputfield;

	public TMP_InputField HEAL_MaxHpPerInputfield;

	public TMP_Dropdown HealTypeDropdown;

	public ListEditorV2 Buffs_ListEditor;

	public override string PanelTitle => "SkillEffect";

	public override string Schema => GDESchemaKeys.SkillEffect;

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
				base.gameObject.SetActive(value: false);
				return;
			}
			base.gameObject.SetActive(value: true);
			if (SkillEffectType == "Target")
			{
				TMP_Dropdown typeDropdown = TypeDropdown;
				if ((object)typeDropdown != null && typeDropdown.options.Count == 0)
				{
					TypeDropdown?.AddOptions(new List<string>
					{
						"Damage",
						"Heal(" + ScriptLocalization.UI_Collections_CharacterInfo.HEAL + ")",
						"Heal(Max HP)"
					});
				}
				int num = (Get("DMG_Per", includeGame: true) as JValue)?.Value<int>() ?? 0;
				int num2 = (Get("DMG_Base", includeGame: true) as JValue)?.Value<int>() ?? 0;
				DMG_PerInputfield?.SetTextWithoutNotify(num.ToString());
				DMG_BaseInputfield?.SetTextWithoutNotify(num2.ToString());
				if (num != 0 || num2 != 0)
				{
					TypeDropdown?.SetValueWithoutNotify(0);
				}
				int num3 = (Get("CRI", includeGame: true) as JValue)?.Value<int>() ?? 0;
				CRIInputfield?.SetTextWithoutNotify(num3.ToString());
				int num4 = (Get("HIT", includeGame: true) as JValue)?.Value<int>() ?? 100;
				if (num4 == 100)
				{
					HITChange("100");
				}
				HITInputfield?.SetTextWithoutNotify(num4.ToString());
				int num5 = (Get("HEAL_Per", includeGame: true) as JValue)?.Value<int>() ?? 0;
				int num6 = (Get("HEAL_Base", includeGame: true) as JValue)?.Value<int>() ?? 0;
				HEAL_PerInputfield?.SetTextWithoutNotify(num5.ToString());
				HEAL_BaseInputfield?.SetTextWithoutNotify(num6.ToString());
				if (num5 != 0 || num6 != 0)
				{
					TypeDropdown?.SetValueWithoutNotify(1);
				}
				int num7 = (Get("HEAL_MaxHpPer", includeGame: true) as JValue)?.Value<int>() ?? 0;
				HEAL_MaxHpPerInputfield?.SetTextWithoutNotify(num7.ToString());
				if (num7 != 0)
				{
					TypeDropdown?.SetValueWithoutNotify(2);
				}
				HealTypeDropdown?.ClearOptions();
				HealTypeDropdown?.AddOptions(new List<string>
				{
					"",
					ScriptLocalization.Battle_SkillTooltip.ForceHeal,
					new GDESkillKeywordData(GDEItemKeys.SkillKeyword_KeyWord_ChainHeal).Name
				});
				HealTypeDropdown?.SetValueWithoutNotify(0);
				JValue obj = Get("ForceHeal", includeGame: true) as JValue;
				if (obj != null && obj.Value<bool>())
				{
					HealTypeDropdown?.SetValueWithoutNotify(1);
				}
				JValue obj2 = Get("ChainHeal", includeGame: true) as JValue;
				if (obj2 != null && obj2.Value<bool>())
				{
					HealTypeDropdown?.SetValueWithoutNotify(2);
				}
				SetTypeShow(TypeDropdown?.value ?? 0);
			}
			if (SkillEffectType == "Tick")
			{
				int num8 = (Get("DMG_Per", includeGame: true) as JValue)?.Value<int>() ?? 0;
				int num9 = (Get("DMG_Base", includeGame: true) as JValue)?.Value<int>() ?? 0;
				DMG_PerInputfield?.SetTextWithoutNotify(num8.ToString());
				DMG_BaseInputfield?.SetTextWithoutNotify(num9.ToString());
				int num10 = (Get("HEAL_Per", includeGame: true) as JValue)?.Value<int>() ?? 0;
				int num11 = (Get("HEAL_Base", includeGame: true) as JValue)?.Value<int>() ?? 0;
				HEAL_PerInputfield?.SetTextWithoutNotify(num10.ToString());
				HEAL_BaseInputfield?.SetTextWithoutNotify(num11.ToString());
				int num12 = (Get("HEAL_MaxHpPer", includeGame: true) as JValue)?.Value<int>() ?? 0;
				HEAL_MaxHpPerInputfield?.SetTextWithoutNotify(num12.ToString());
			}
			if (!(SkillEffectType != "Tick"))
			{
				return;
			}
			List<Buff_PlusTag> list = new List<Buff_PlusTag>();
			List<JToken> list2 = (Get("Buffs", includeGame: true) as JArray)?.ToList() ?? new List<JToken>();
			List<JToken> list3 = (Get("BuffPlusTagPer", includeGame: true) as JArray)?.ToList() ?? new List<JToken>();
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i] is JValue)
				{
					Buff_PlusTag buff_PlusTag = Buff_PlusTag_ListEditorElement.GetBuff_PlusTag((list2[i] as JValue).Value<string>());
					if (i < list3.Count && list3[i] is JValue)
					{
						buff_PlusTag.TagPlus = (list3[i] as JValue).Value<int>();
					}
					list.Add(buff_PlusTag);
				}
			}
			Buffs_ListEditor.SetDatas(list);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void TypeDropdownChange(int index)
	{
		DMG_PerChange("0");
		DMG_BaseChange("0");
		HITChange("100");
		HEAL_MaxHpPerChange("0");
		HEAL_PerChange("0");
		HEAL_BaseChange("0");
		CRIChange("0");
		HealTypeDropdownChange(0);
		TypeDropdown.SetValueWithoutNotify(index);
		SetTypeShow(index);
	}

	public void DeleteAndReload()
	{
		base.confirmUI.Init("Delete all contents of [" + base.NowKeyID + "]?", "", delegate
		{
			string nowKeyID = base.NowKeyID;
			QuickDelete();
			QuickLoad(nowKeyID);
		});
	}

	public void SetTypeShow(int index)
	{
		if (SkillEffectType == "Target")
		{
			DMGPer_GameObject?.SetActive(index == 0);
			DMGBase_GameObject?.SetActive(index == 0);
			Hit_GameObject?.SetActive(index == 0);
			HealPer_GameObject?.SetActive(index == 1);
			HealBase_GameObject?.SetActive(index == 1);
			HealMaxHP_GameObject?.SetActive(index == 2);
			HealType_GameObject?.SetActive(index > 0);
		}
	}

	public void DMG_PerChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("DMG_Per", result);
		}
	}

	public void DMG_PerDelete()
	{
		DeleteField("DMG_Per");
	}

	public void DMG_BaseChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("DMG_Base", result);
		}
	}

	public void DMG_BaseDelete()
	{
		DeleteField("DMG_Base");
	}

	public void CRIChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("CRI", result);
		}
	}

	public void CRIDelete()
	{
		DeleteField("CRI");
	}

	public void HITChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("HIT", result);
		}
	}

	public void HITDelete()
	{
		DeleteField("HIT");
	}

	public void HEAL_PerChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("HEAL_Per", result);
		}
	}

	public void HEAL_PerDelete()
	{
		DeleteField("HEAL_Per");
	}

	public void HEAL_BaseChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("HEAL_Base", result);
		}
	}

	public void HEAL_BaseDelete()
	{
		DeleteField("HEAL_Base");
	}

	public void HEAL_MaxHpPerChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("HEAL_MaxHpPer", result);
		}
	}

	public void HEAL_MaxHpPerDelete()
	{
		DeleteField("HEAL_MaxHpPer");
	}

	public void HealTypeDropdownChange(int index)
	{
		ChangeField("ForceHeal", index == 1);
		ChangeField("ChainHeal", index == 2);
	}

	public void HealTypeDropdownDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [ForceHeal,ChainHeal]?", "", delegate
		{
			Remove("ForceHeal");
			Remove("ChainHeal");
			UpdateInfo();
		});
	}

	public void BuffsChange()
	{
		List<Buff_PlusTag> source = Buffs_ListEditor.Get<Buff_PlusTag>();
		List<string> list = source.Select((Buff_PlusTag bpt) => bpt.BuffKey).ToList();
		List<int> list2 = source.Select((Buff_PlusTag bpt) => bpt.TagPlus).ToList();
		ChangeField("Buffs", list);
		ChangeField("BuffPlusTagPer", list2);
	}

	public void DeleteBuffs()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Buffs,BuffPlusTagPer]?", "", delegate
		{
			Remove("Buffs");
			Remove("BuffPlusTagPer");
			UpdateInfo();
		});
	}

	public void CreateNewBuff()
	{
		Buffs_ListEditor.AddData(default(Buff_PlusTag));
		BuffsChange();
	}
}
