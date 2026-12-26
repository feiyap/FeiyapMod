using System.Collections;
using GameDataEditor;
using UnityEngine;

public class Ex_FanaticBoss_A : Skill_Extended
{
	public class Ex_FanaticManaminus1 : Skill_Extended
	{
		public override void Init()
		{
			base.Init();
			APChange = -1;
		}
	}

	public class Ex_FanaticPenetration : Skill_Extended
	{
		public override void Init()
		{
			base.Init();
			PlusSkillStat.Penetration = 100f;
		}
	}

	public bool flag2;

	public string MyExtended;

	public BattleChar Enemy;

	public override void Init()
	{
		base.Init();
		flag2 = false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		flag2 = false;
	}

	public override void FixedUpdate()
	{
		if (flag2 || !(MySkill.MyButton != null) || MySkill.BasicSkill || MySkill.MyButton.AlreadyWasted)
		{
			return;
		}
		bool flag = false;
		int num = -9;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
			}
		}
		int mynum = -9;
		for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills.Count; j++)
		{
			if ((j == num - 1 || j == num + 1) && BattleSystem.instance.AllyTeam.Skills[j].ExtendedFind_DataName(MyExtended) != null)
			{
				(BattleSystem.instance.AllyTeam.Skills[j].ExtendedFind_DataName(MyExtended) as Ex_FanaticBoss_A).flag2 = true;
				mynum = j;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			flag2 = true;
			if (MyExtended == GDEItemKeys.SkillExtended_Ex_FanaticBoss_D)
			{
				BattleSystem.DelayInput(DeathEffect(num, mynum));
			}
			else
			{
				BattleSystem.DelayInput(Effect(num, mynum));
			}
		}
	}

	public IEnumerator DeathEffect(int Mynum, int Mynum2)
	{
		BattleChar enemy = Enemy;
		if (enemy == null || enemy.IsDead)
		{
			yield break;
		}
		BattleSystem.instance.AllyTeam.Skills[Mynum].ExtendedDelete_Dataname(MyExtended);
		BattleSystem.instance.AllyTeam.Skills[Mynum2].ExtendedDelete_Dataname(MyExtended);
		if (!(Enemy != null) || Enemy.IsDead)
		{
			yield break;
		}
		yield return new WaitForSeconds(0.1f);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.NullCheck())
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_2, Enemy, BattleSystem.instance.EnemyTeam);
				if (skill != null)
				{
					Enemy.ParticleOut(skill, aliveChar);
				}
			}
		}
	}

	public IEnumerator Effect(int Mynum, int Mynum2)
	{
		BattleSystem.instance.AllyTeam.Skills[Mynum].ExtendedDelete_Dataname(MyExtended);
		BattleSystem.instance.AllyTeam.Skills[Mynum2].ExtendedDelete_Dataname(MyExtended);
		BattleSystem.instance.AllyTeam.Skills[Mynum].ExtendedAdd(new Ex_FanaticManaminus1());
		BattleSystem.instance.AllyTeam.Skills[Mynum2].ExtendedAdd(new Ex_FanaticManaminus1());
		BattleSystem.instance.AllyTeam.Draw();
		yield return new WaitForSeconds(0.1f);
		if (Enemy != null && !Enemy.IsDead)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_LucyAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
			skill.ExtendedAdd(new Ex_FanaticPenetration());
			BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(skill, Enemy);
		}
		else
		{
			BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_LucyAttack2, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), BattleSystem.instance.EnemyTeam.AliveChars.Random());
		}
	}
}
