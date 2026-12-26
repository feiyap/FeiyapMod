using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Mement_6 : Skill_Extended
{
	private bool Wastelast;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.65f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (MySkill.ExtendedFind<Ex_Mement_6>() == null)
		{
			base.SkillUseSingle(SkillD, Targets);
			List<Skill> list = new List<Skill>();
			list.Add(Skill.TempSkill("S_Mement_6_0", MySkill.Master, MySkill.Master.MyTeam));
			list.Add(Skill.TempSkill("S_Mement_6_1", MySkill.Master, MySkill.Master.MyTeam));
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == "S_Mement_6_0")
		{
			Wastelast = false;
		}
		if (Mybutton.Myskill.MySkill.KeyID == "S_Mement_6_1")
		{
			Wastelast = true;
		}
		BattleSystem.DelayInputAfter(Useeffect());
	}

	public IEnumerator Useeffect()
	{
		int count = BattleSystem.instance.AllyTeam.Skills.Count;
		for (int i = 0; i < count; i++)
		{
			BattleSystem.DelayInput(Ienum());
		}
		BattleSystem.DelayInput(Waste());
		yield return null;
	}

	public IEnumerator Ienum()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Mement_6, BChar, BChar.MyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.PlusPerStat.Damage = -100;
		skill.ExtendedAdd(skill_Extended);
		skill.ExtendedAdd(new Ex_Mement_6());
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		skill_Extended.SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.65f);
		BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator Waste()
	{
		List<Skill> list = new List<Skill>();
		if (Wastelast)
		{
			list.AddRange(BattleSystem.instance.AllyTeam.Skills.FindAll((Skill i) => i != MySkill));
			List<Skill> list2 = list.Skip(Math.Max(0, list.Count - 2)).Take(2).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				list2[num].Delete();
			}
		}
		else
		{
			list.AddRange(BattleSystem.instance.AllyTeam.Skills);
			int num2 = list.Count;
			if (num2 >= 2)
			{
				num2 = 2;
			}
			Skill skill = null;
			for (int num3 = 0; num3 < num2; num3++)
			{
				int num4 = -99;
				int index = 0;
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					if (list[num5].AP > num4)
					{
						skill = list[num5];
						num4 = list[num5].AP;
						index = num5;
					}
				}
				if (skill != null)
				{
					skill.Delete();
					list.RemoveAt(index);
				}
			}
		}
		yield return null;
	}
}
