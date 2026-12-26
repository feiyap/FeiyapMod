using System.Collections;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_Sizz_0 : Buff, IP_SkillUse_Target, IP_SkillMiss_User, IP_Hit, IP_Dodge
{
	public int PlusDamageStack;

	public bool AttackC
	{
		get
		{
			if (Stack >= 1)
			{
				return true;
			}
			return false;
		}
	}

	public int Stack
	{
		get
		{
			return P_Sizz.stack;
		}
		set
		{
			if (value >= 2)
			{
				value = 2;
			}
			P_Sizz.stack = value;
		}
	}

	public virtual void AttackStack()
	{
		Stack++;
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10;
		if (!View)
		{
			AttackStack();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_L != null)
		{
			if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_2_S))
			{
				PlusStat.Strength = true;
			}
			else
			{
				PlusStat.Strength = false;
			}
		}
		if (BE != null && BE.GetComponent<Animator>() != null)
		{
			BE.GetComponent<Animator>().SetBool("AttackOn", AttackC);
			bool value = false;
			if (Stack >= 2)
			{
				value = true;
			}
			BE.GetComponent<Animator>().SetBool("StackOn", value);
		}
	}

	public override string DescExtended()
	{
		if (AttackC)
		{
			return base.DescExtended() + "\n" + ScriptLocalization.CharText_Sizz.EveAttack;
		}
		return base.DescExtended();
	}

	public virtual void EveAttack(BattleChar hit, SkillParticle SP)
	{
		if (!AttackC || SP.ALLTARGET.Count != 1 || !SP.LastHit || SP.SkillData.PlusHit || SP.SkillData.TargetDamage < 1 || (hit.Info.Ally && SP.SkillData.IsHeal))
		{
			return;
		}
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Sizz_P, base.Usestate_L, BChar.MyTeam);
		skill.PlusHit = true;
		skill.ExtendedAdd(new Extended_Sizz_P());
		if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_1_S) || SP.SkillKey == GDEItemKeys.Skill_S_Sizz_1 || BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_0_T))
		{
			Skill_Extended skill_Extended = new Skill_Extended();
			if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_1_S) || SP.SkillKey == GDEItemKeys.Skill_S_Sizz_1)
			{
				skill_Extended.PlusSkillPerStat.Damage += 45;
			}
			if (BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_0_T))
			{
				skill_Extended.PlusSkillPerStat.Damage += BChar.BuffReturn(GDEItemKeys.Buff_B_Sizz_0_T).StackNum * 20;
			}
			skill.ExtendedAdd(skill_Extended);
		}
		BattleSystem.DelayInput(EveAttack(skill, hit));
		Stack--;
	}

	public virtual void EveAttackFree(BattleChar hit)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Sizz_P, base.Usestate_L, BChar.MyTeam);
		skill.PlusHit = true;
		skill.ExtendedAdd(new Extended_Sizz_P());
		if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_1_S))
		{
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.PlusSkillPerStat.Damage = 45;
			skill.ExtendedAdd(skill_Extended);
		}
		BattleSystem.DelayInput(EveAttack(skill, hit));
	}

	public IEnumerator EveAttack(Skill skill, BattleChar hit)
	{
		base.Usestate_L.ParticleOut(skill, hit);
		yield return null;
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		EveAttack(hit, SP);
	}

	public void MissEffect(BattleChar hit, SkillParticle SP)
	{
		EveAttack(hit, SP);
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && Dmg >= 1 && base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_6_1_T))
		{
			EveAttackFree(SP.UseStatus);
		}
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar && SP.UseStatus.Info.Ally != BChar.Info.Ally && base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Sizz_6_1_T))
		{
			EveAttackFree(SP.UseStatus);
		}
	}
}
