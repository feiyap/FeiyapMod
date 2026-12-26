using System.Collections;
using GameDataEditor;
using UnityEngine;

public class P_ProgramMaster_LucyAttack : Buff, IP_PlayerTurn, IP_DamageTake, IP_HPChange, IP_DamageTakeChange
{
	public int HP;

	public bool flag;

	public bool LucyAttackFlag;

	public bool LucyUpdateMainFlag;

	public BattleEnemy MainBE;

	public int MAXHP = 125;

	public bool LastAttackObjectfalse;

	public bool LastAttackOnes;

	private int getdamage;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!flag && getdamage < 900)
		{
			HP -= Dmg;
		}
		while (HP <= 0)
		{
			HP = MAXHP + HP;
			BattleSystem.DelayInput(Attacked());
			BattleSystem.DelayInput(AttackEnd());
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (!LastAttackOnes && BChar.HP <= 0)
		{
			BChar.HP = 1;
			LastAttackOnes = true;
			BattleSystem.DelayInputAfter(LastAttack());
		}
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}

	public IEnumerator LastAttack()
	{
		yield return BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LastAttack, BattleSystem.instance.AllyTeam.LucyAlly), BChar, UseButton: false, Debuff: false, Quick: true);
		yield return new WaitForSecondsRealtime(1f);
		LastAttackObjectfalse = true;
	}

	public IEnumerator AttackEnd()
	{
		yield return new WaitForFixedUpdate();
		flag = false;
	}

	public IEnumerator Attacked()
	{
		yield return new WaitForSeconds(0.3f);
		flag = true;
		if (LucyAttackFlag)
		{
			BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LucyAttack_2, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), BChar);
		}
		else
		{
			BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LucyAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), BChar);
		}
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LucyUpdate_Main, BattleSystem.instance.AllyTeam.LucyChar);
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is S_ProgramMaster_LucyUpdate_Main)
			{
				(allExtended as S_ProgramMaster_LucyUpdate_Main).LucyUpdateMainFlag = LucyUpdateMainFlag;
				LucyUpdateMainFlag = !LucyUpdateMainFlag;
			}
		}
		if (BChar != null && !BChar.IsDead)
		{
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
		LucyAttackFlag = !LucyAttackFlag;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", HP.ToString());
	}

	public override void Init()
	{
		base.Init();
		HP = MAXHP;
	}

	public void Turn()
	{
		HP = MAXHP;
		getdamage = 0;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainBE == null)
		{
			MainBE = BChar as BattleEnemy;
			MainBE.MasterBossSmallHPBar.gameObject.SetActive(value: true);
		}
		MainBE.MasterBossSmallHPBar.MainBar.fillAmount = Misc.NumToPer(MAXHP, HP) * 0.01f;
	}

	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (!Preview)
		{
			getdamage += Dmg;
			if (getdamage > 900)
			{
				getdamage = 900;
			}
		}
		return Dmg;
	}
}
