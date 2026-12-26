using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Ilya_9_Rare : SkillExtedned_IlyaP
{
	public int Num;

	public override void Init()
	{
		base.Init();
		PlusSkillStat.Penetration = 100f;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BChar.GetStat.atk.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < Num; i++)
		{
			BattleSystem.DelayInput(Damage(Targets[0]));
		}
		Num = 0;
	}

	public IEnumerator Damage(BattleChar Target)
	{
		if (BChar.BattleInfo.EnemyList.Count == 0)
		{
			yield break;
		}
		yield return new WaitForSecondsRealtime(0.3f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_9_Rare_0, BChar, BChar.MyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill.FreeUse = true;
		skill.PlusHit = true;
		skill_Extended.PlusSkillStat.Penetration = 100f;
		skill_Extended.Fatal = true;
		skill.ExtendedAdd(skill_Extended);
		if (MySkill.AllExtendeds.Count > 0)
		{
			foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
			{
				skill.ExtendedAdd(allExtended);
			}
		}
		if (Target.IsDead)
		{
			BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		}
		else
		{
			BChar.ParticleOut(MySkill, skill, Target);
		}
	}

	public override void IlyaWaste()
	{
		base.IlyaWaste();
		if (!MySkill.isExcept)
		{
			BattleSystem.DelayInput(Draw());
		}
	}

	public IEnumerator Draw()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata) == null)
		{
			BattleSystem.instance.AllyTeam.ForceDrawF(MySkill.CharinfoSkilldata, DrawInput);
		}
		else
		{
			BattleSystem.DelayInputAfter(AlreadyHand());
		}
		yield return null;
	}

	public IEnumerator AlreadyHand()
	{
		yield return new WaitForFixedUpdate();
		DrawInput(BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata));
	}

	public void DrawInput(Skill skill)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is S_Ilya_9_Rare)
			{
				if ((allExtended as S_Ilya_9_Rare).Num == Num + 1)
				{
					(allExtended as S_Ilya_9_Rare).Num++;
					skill.MySkill.Name = new GDESkillData(GDEItemKeys.Skill_S_Ilya_9_Rare).Name + " - " + ((allExtended as S_Ilya_9_Rare).Num + 1) + ScriptLocalization.CharText_Ilya.Ilya_Skill;
				}
				else
				{
					(allExtended as S_Ilya_9_Rare).Num = Num + 1;
					skill.MySkill.Name = new GDESkillData(GDEItemKeys.Skill_S_Ilya_9_Rare).Name + " - " + (Num + 2) + ScriptLocalization.CharText_Ilya.Ilya_Skill;
				}
				skill.MyButton.InputData(skill);
			}
		}
	}

	public IEnumerator IenumDrawinput(Skill skill)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is S_Ilya_9_Rare)
			{
				(allExtended as S_Ilya_9_Rare).Num = Num + 1;
				skill.MySkill.Name = new GDESkillData(GDEItemKeys.Skill_S_Ilya_9_Rare).Name + " - " + (Num + 2) + ScriptLocalization.CharText_Ilya.Ilya_Skill;
				skill.MyButton.InputData(skill);
			}
		}
		yield return null;
	}
}
