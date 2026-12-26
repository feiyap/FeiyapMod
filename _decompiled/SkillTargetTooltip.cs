using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class SkillTargetTooltip : MonoBehaviour
{
	public TextMeshProUGUI NameText;

	public TextMeshProUGUI InfoText;

	public string BuffCheckKey;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void deleteView()
	{
		base.gameObject.SetActive(value: false);
	}

	public void InputInfo(BattleChar bc, Skill useskill)
	{
		try
		{
			base.gameObject.SetActive(value: true);
			int num = useskill.TargetDamageView;
			if (num != 0)
			{
				int num2 = 0;
				foreach (IP_DamageChange_sumoperation item in useskill.Master.IReturn<IP_DamageChange_sumoperation>(useskill))
				{
					try
					{
						int PlusDamage = 0;
						if (item != null)
						{
							bool Cri = false;
							item.DamageChange_sumoperation(useskill, bc, num, ref Cri, View: true, ref PlusDamage);
							num2 += PlusDamage;
						}
					}
					catch
					{
					}
				}
				foreach (IP_DamageChange item2 in useskill.Master.IReturn<IP_DamageChange>(useskill))
				{
					bool Cri2 = false;
					if (item2 != null)
					{
						num = item2.DamageChange(useskill, bc, num, ref Cri2, View: true);
					}
				}
				num += num2;
				num += (int)Misc.PerToNum(num, (int)bc.GetStat.DMGTaken);
				if (num <= 0)
				{
					num = 1;
				}
				if (num <= 0)
				{
					num = 1;
				}
				int num3 = (int)useskill.Master.GetStat.Penetration + (int)useskill.PlusSkillStat.Penetration;
				if (num3 >= 100)
				{
					num3 = 100;
				}
				num = ((!(bc.GetStat.def > 0f)) ? ((int)Misc.PerToNum(num, 0f - bc.GetStat.def + 100f)) : ((int)Misc.PerToNum(num, 0f - Misc.PerToNum(bc.GetStat.def, -num3 + 100) + 100f)));
				if (num <= 0)
				{
					num = 1;
				}
				int num4 = 0;
				foreach (IP_DamageTakeChange_sumoperation item3 in bc.IReturn<IP_DamageTakeChange_sumoperation>())
				{
					if (item3 != null)
					{
						int PlusDmg = 0;
						item3.DamageTakeChange_sumoperation(bc, useskill.Master, num, Cri: false, ref PlusDmg, NODEF: false, NOEFFECT: true);
						num4 += PlusDmg;
					}
				}
				foreach (IP_DamageTakeChange item4 in bc.IReturn<IP_DamageTakeChange>())
				{
					if (item4 != null)
					{
						num = item4.DamageTakeChange(bc, useskill.Master, num, Cri: false, NODEF: false, NOEFFECT: false, Preview: true);
					}
				}
				num += num4;
			}
			if (bc.GetStat.invincibility)
			{
				num = 0;
			}
			int num5 = bc.HitPerNum(useskill.Master, useskill, view: true);
			if (useskill.MySkill.NODOD && !useskill.IsDamage)
			{
				num5 = 100;
			}
			int num6 = useskill.GetCriPer(bc);
			if (num5 >= 100 && useskill.Master.Info.Equip.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Equip_AgentSunglass) != null)
			{
				num6 += num5 - 100;
			}
			NameText.text = useskill.MySkill.Name;
			InfoText.text = string.Format(ScriptLocalization.UI_Battle_TargetTooltip.Dmg, num) + "\n" + string.Format(ScriptLocalization.UI_Battle_TargetTooltip.Hit, num5) + "\n" + string.Format(ScriptLocalization.UI_Battle_TargetTooltip.Crihit, num6);
			List<BuffTag> list = new List<BuffTag>();
			foreach (Skill_Extended allExtended in useskill.AllExtendeds)
			{
				list.AddRange(allExtended.TargetBuff);
			}
			List<BuffTag> list2 = Buff.BuffsSort(useskill.MySkill.Effect_Target, list);
			if (list2.Count != 0)
			{
				InfoText.text += "\n";
				BuffCheckKey = "";
				foreach (BuffTag item5 in list2)
				{
					if (!item5.BuffData.Hide && BuffCheckKey != item5.BuffData.Key && item5.BuffData.BuffTag != null && item5.BuffData.BuffTag.Key != "" && item5.BuffData.BuffTag.Key != "null" && item5.BuffData.Debuff)
					{
						int num7 = 0;
						int num8 = 0;
						BuffCheckKey = item5.BuffData.Key;
						if (item5.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
						{
							num8 = 2;
							num7 = (int)(useskill.Master.GetStat.HIT_CC + (float)item5.BuffData.TagPer + (float)item5.PlusTagPer + useskill.PlusSkillStat.HIT_CC) - (int)bc.GetStat.RES_CC;
						}
						if (item5.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
						{
							num8 = 0;
							num7 = (int)(useskill.Master.GetStat.HIT_DEBUFF + (float)item5.BuffData.TagPer + (float)item5.PlusTagPer + useskill.PlusSkillStat.HIT_DEBUFF) - (int)bc.GetStat.RES_DEBUFF;
						}
						if (item5.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
						{
							num8 = 1;
							num7 = (int)(useskill.Master.GetStat.HIT_DOT + (float)item5.BuffData.TagPer + (float)item5.PlusTagPer + useskill.PlusSkillStat.HIT_DOT) - (int)bc.GetStat.RES_DOT;
						}
						TextMeshProUGUI infoText = InfoText;
						infoText.text = infoText.text + "\n<sprite=" + num8 + "> " + item5.BuffData.Name + " " + string.Format(ScriptLocalization.UI_Battle_TargetTooltip.Hit, num7);
					}
				}
			}
			Canvas.ForceUpdateCanvases();
			InfoText.enabled = false;
			InfoText.enabled = true;
		}
		catch
		{
			Debug.Log("마우스 올림 catch");
		}
	}
}
