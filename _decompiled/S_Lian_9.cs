using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Lian_9 : Skill_Extended
{
	public bool Parry;

	public override void ButtonInit()
	{
		base.ButtonInit();
		Parry = false;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", (MySkill.TargetDamage / 2 + 1).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(After(SkillD, Targets));
	}

	public IEnumerator After(Skill SkillD, List<BattleChar> Targets)
	{
		List<BattleChar> Temp = new List<BattleChar>();
		foreach (BattleChar aliveChar in Targets[0].MyTeam.AliveChars)
		{
			if (aliveChar != Targets[0])
			{
				Temp.Add(aliveChar);
			}
		}
		yield return new WaitForSecondsRealtime(0.1f);
		if (Temp.Count != 0)
		{
			foreach (BattleChar item in Temp)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Lian_9_0, BChar, BChar.MyTeam);
				skill.PlusHit = true;
				skill.FreeUse = true;
				Skill_Extended skill_Extended = new Skill_Extended();
				skill.ExtendedAdd(skill_Extended);
				skill_Extended.SkillBasePlus.Target_BaseDMG = MySkill.TargetDamage / 2;
				if (Parry)
				{
					BChar.ParticleOut(MySkill, skill, item);
				}
				else
				{
					BChar.ParticleOut(MySkill, skill, item);
				}
			}
		}
		if (Parry && SkillD.ExtendedFind(GDEItemKeys.SkillExtended_Ex_S_Lian_9) == null)
		{
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Lian_9, BChar, BChar.MyTeam);
			skill2.isExcept = true;
			skill2.NotCount = true;
			skill2.AutoDelete = 1;
			skill2.AP = 0;
			skill2.ExtendedAdd_Battle(GDEItemKeys.SkillExtended_Ex_S_Lian_9);
			BattleSystem.instance.AllyTeam.Add(skill2, NotDraw: true);
		}
		yield return null;
	}
}
