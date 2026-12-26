using System.Collections;
using GameDataEditor;
using UnityEngine;

public class P_ProgramMaster_LucyAttack2 : Buff, IP_PlayerTurn, IP_DamageTake, IP_HPChange
{
	public int HP;

	public bool flag;

	public bool LucyAttackFlag;

	public bool LucyUpdateMainFlag;

	public BattleEnemy MainBE;

	public int MAXHP = 100;

	public bool LastAttackObjectfalse;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!flag)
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
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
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
}
