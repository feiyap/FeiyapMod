using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Lucy_CasinoDLC_8 : Skill_Extended
{
	private int sel_AP = -1;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_1, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_2, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_3plus, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.Cost, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_0)
		{
			sel_AP = 0;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_1)
		{
			sel_AP = 1;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_2)
		{
			sel_AP = 2;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_8_Sel_3plus)
		{
			sel_AP = 3;
		}
		BattleSystem.DelayInput(Del2());
	}

	private IEnumerator Del2()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		List<Skill> skills2 = new List<Skill>();
		for (int i = 0; i < 1 && list.Count > i; i++)
		{
			skills2.Add(list[i]);
		}
		if (skills2.Count == 0)
		{
			yield return null;
		}
		BattleSystem.instance.AllyTeam.Draw(skills2[0], drawuse);
		if (sel_AP == -1)
		{
			yield return null;
		}
		bool flag = false;
		if (sel_AP == 3)
		{
			if (skills2[0].AP >= 3)
			{
				flag = true;
			}
		}
		else if (skills2[0].AP == sel_AP)
		{
			flag = true;
		}
		if (skills2[0] == null || skills2[0].Master.NullCheck())
		{
			yield break;
		}
		int num = ((!flag) ? 1 : 3);
		for (int j = 0; j < num; j++)
		{
			if (j != 0)
			{
				Skill skill = skills2[0].CloneSkill(Perfect: true, null, null, NewCharinfo: true);
				skill.isExcept = true;
				skill.FreeUse = true;
				BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill, Debuff: false, Quick: false, UseButton: false));
			}
		}
	}

	public void drawuse(Skill skill)
	{
		BattleTeam.SkillRandomUse(BChar, skill);
	}
}
