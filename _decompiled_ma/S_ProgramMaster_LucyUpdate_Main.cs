using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_ProgramMaster_LucyUpdate_Main : Skill_Extended
{
	public bool LucyUpdateMainFlag;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		if (!LucyUpdateMainFlag)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_1, BattleSystem.instance.AllyTeam.LucyChar));
		}
		else
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_2, BattleSystem.instance.AllyTeam.LucyChar));
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_3, BattleSystem.instance.AllyTeam.LucyChar));
		}
		if (list.Count != 0)
		{
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
		}
	}

	public void Del(SkillButton btn)
	{
		if (btn.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_1)
		{
			SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			List<string> list = new List<string>();
			for (int i = 0; i < PlayData.TSavedata.Passive_Itembase.Count; i++)
			{
				if (PlayData.TSavedata.Passive_Itembase[i] != null)
				{
					list.Add(PlayData.TSavedata.Passive_Itembase[i].itemkey);
				}
			}
			List<ItemBase> list2 = new List<ItemBase>();
			list2.AddRange(PlayData.GetPassive_NoOverlap(3, list, Duplicatepossible: true, combateffectonly: true, LockDrop: true));
			list2.ForEach(delegate(ItemBase v)
			{
				v.IsBattleTempItem = true;
			});
			component.Init(list2, GetEquipEffect);
		}
		else if (btn.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_2)
		{
			BattleSystem.instance.AllyTeam.Draw(1);
		}
		else if (btn.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Programmaster_LucyUpgrade_3)
		{
			BattleSystem.instance.AllyTeam.AP += 2;
		}
	}

	private void GetEquipEffect(ItemBase item)
	{
		item.IsBattleTempItem = true;
		PlayData.TSavedata.Passive_Itembase.Add(item);
		BattleSystem.DelayInputAfter(After(item));
	}

	private IEnumerator After(ItemBase item)
	{
		yield return new WaitForFixedUpdate();
		if (item is Item_Passive && (item as Item_Passive).ItemScript is IP_BattleStart_Ones iP_BattleStart_Ones)
		{
			iP_BattleStart_Ones.BattleStart(BattleSystem.instance);
		}
	}
}
