using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class P_Lian : Passive_Char, IP_Hit, IP_Dodge
{
	public bool CounterAttack;

	public bool DodgeBuff;

	public bool Cri;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		CounterAttack = false;
		DodgeBuff = false;
	}

	public override void FixedUpdate()
	{
		if (Cri)
		{
			PlusStat.cri = 100f;
		}
		else
		{
			PlusStat.cri = 0f;
		}
		if (DodgeBuff)
		{
			PlusStat.dod = 33f;
			if (BChar.BuffFind(GDEItemKeys.Buff_B_Lian_P_0))
			{
				BChar.BuffRemove(GDEItemKeys.Buff_B_Lian_P_0);
			}
			return;
		}
		PlusStat.dod = 0f;
		if (BattleSystem.instance.AllyTeam.Skills.Find((Skill skill) => ParrySkill(skill)) != null)
		{
			if (!BChar.BuffFind(GDEItemKeys.Buff_B_Lian_P_0))
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_Lian_P_0, BChar);
			}
		}
		else if (BChar.BuffFind(GDEItemKeys.Buff_B_Lian_P_0))
		{
			BChar.BuffReturn(GDEItemKeys.Buff_B_Lian_P_0).SelfDestroy();
		}
	}

	public bool ParrySkill(Skill skill)
	{
		if ((skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy) && skill.IsDamage && skill.Master == BChar)
		{
			return true;
		}
		return false;
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			Counter(SP.UseStatus, SP);
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (!DodgeBuff && Dmg >= 1)
		{
			Counter(SP.UseStatus, SP);
		}
	}

	public void Counter(BattleChar target, SkillParticle SP)
	{
		if (!BChar.BuffFind(GDEItemKeys.Buff_B_Lian_P_0))
		{
			return;
		}
		if (target.Info.Ally)
		{
			List<Skill> list = new List<Skill>();
			foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
			{
				if (ParrySkill(skill2))
				{
					list.Add(skill2);
				}
			}
			if (list.Count != 0)
			{
				list[0].Delete();
			}
		}
		else
		{
			if (target.Info.Ally || target.IsDead)
			{
				return;
			}
			List<Skill> list2 = new List<Skill>();
			foreach (Skill skill3 in BattleSystem.instance.AllyTeam.Skills)
			{
				if (ParrySkill(skill3))
				{
					list2.Add(skill3);
				}
			}
			if (list2.Count != 0)
			{
				CounterAttack = true;
				Skill skill = list2[0];
				if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Lian_1)
				{
					CounterAttack = false;
					skill.MySkill.Effect_Target.CRI = 100;
				}
				else
				{
					skill.MySkill.Effect_Target.DMG_Per = (int)Misc.PerToNum(skill.MySkill.Effect_Target.DMG_Per, 60f);
					skill.MySkill.Effect_Target.CRI = 15;
				}
				skill.PlusHit = true;
				BattleSystem.DelayInput(Wait());
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, target, UseButton: true, Debuff: false, Quick: true));
				BattleSystem.DelayInput(CounterAfter());
			}
		}
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
	}

	public IEnumerator CounterAfter()
	{
		CounterAttack = false;
		Cri = false;
		yield return null;
	}
}
