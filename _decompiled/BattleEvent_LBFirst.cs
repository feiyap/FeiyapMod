using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class BattleEvent_LBFirst : PassiveBase, IP_SomeOneDead, IP_BattleEnd, IP_EnemyAwake, IP_PlayerTurn, IP_TurnEndButtonEnemy
{
	public static BattleChar Boss;

	public static B_LBossFirst_P MainP;

	public static bool StopBattle;

	public static List<LbossFirst_Position> occupiedPositions = new List<LbossFirst_Position>();

	public static List<LbossFirst_Position> occupiedPositions1 = new List<LbossFirst_Position>();

	public static List<LbossFirst_Position> occupiedPositions2 = new List<LbossFirst_Position>();

	public override void Init()
	{
		base.Init();
		occupiedPositions.Clear();
		occupiedPositions1.Clear();
		occupiedPositions2.Clear();
		StopBattle = false;
	}

	public BattleEvent_LBFirst()
	{
		occupiedPositions.Clear();
		occupiedPositions1.Clear();
		occupiedPositions2.Clear();
		StopBattle = false;
	}

	private IEnumerator Del1()
	{
		yield return new WaitForSeconds(0.5f);
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Info.KeyData != GDEItemKeys.Enemy_LBossFirst)
			{
				BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Dead();
			}
		}
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (Boss != null && DeadChar == Boss)
		{
			for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
			{
				BattleSystem.instance.EnemyTeam.AliveChars_Vanish[0].Dead();
			}
			return;
		}
		LbossFirst_Position lbossFirst_Position = occupiedPositions.Find((LbossFirst_Position lbossFirst_Position2) => lbossFirst_Position2.Enemy == DeadChar);
		if (lbossFirst_Position != null)
		{
			occupiedPositions.Remove(lbossFirst_Position);
		}
		else
		{
			lbossFirst_Position = occupiedPositions1.Find((LbossFirst_Position lbossFirst_Position2) => lbossFirst_Position2.Enemy == DeadChar);
			if (lbossFirst_Position != null)
			{
				occupiedPositions1.Remove(lbossFirst_Position);
			}
			else
			{
				lbossFirst_Position = occupiedPositions2.Find((LbossFirst_Position lbossFirst_Position2) => lbossFirst_Position2.Enemy == DeadChar);
				if (lbossFirst_Position != null)
				{
					occupiedPositions2.Remove(lbossFirst_Position);
				}
			}
		}
		if (StopBattle)
		{
			BattleSystem.DelayInputAfter(Del1());
		}
	}

	public void BattleEnd()
	{
		occupiedPositions.Clear();
		occupiedPositions1.Clear();
		occupiedPositions2.Clear();
		Boss = null;
		MainP = null;
		StopBattle = false;
	}

	public bool EnemyCheck(BattleChar Enemy)
	{
		bool result = true;
		if (MainP != null)
		{
			if (MainP.Phase != 3)
			{
				if (BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0).Count > 4)
				{
					Enemy.Dead();
					result = false;
				}
			}
			else if (Enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1 || Enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1_0)
			{
				if (BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1 || i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1_0).Count > 2)
				{
					Enemy.Dead();
					result = false;
				}
			}
			else if (BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0).Count > 2)
			{
				Enemy.Dead();
				result = false;
			}
		}
		return result;
	}

	public void EnemyAwake(BattleChar Enemy)
	{
		if (StopBattle)
		{
			Enemy.Dead();
			return;
		}
		if (EnemyCheck(Enemy))
		{
			if (MainP != null && MainP.Phase != 3)
			{
				int num = 0;
				for (num = 0; num < 4 && occupiedPositions.Any((LbossFirst_Position i) => i.PosNum == num); num++)
				{
				}
				occupiedPositions.Add(new LbossFirst_Position
				{
					Enemy = Enemy,
					PosNum = num
				});
			}
			else
			{
				if (Enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0)
				{
					int num2 = 0;
					for (num2 = 0; occupiedPositions2.Any((LbossFirst_Position i) => i.PosNum == num2); num2++)
					{
					}
					if (num2 > 2)
					{
						Enemy.Dead();
					}
					else
					{
						occupiedPositions2.Add(new LbossFirst_Position
						{
							Enemy = Enemy,
							PosNum = num2
						});
					}
				}
				if (Enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1 || Enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1_0)
				{
					int num3 = 0;
					for (num3 = 0; occupiedPositions1.Any((LbossFirst_Position i) => i.PosNum == num3); num3++)
					{
					}
					if (num3 > 2)
					{
						Enemy.Dead();
					}
					else
					{
						occupiedPositions1.Add(new LbossFirst_Position
						{
							Enemy = Enemy,
							PosNum = num3
						});
					}
				}
			}
		}
		BattleSystem.DelayInputAfter(Del(Enemy));
	}

	private IEnumerator Del(BattleChar Enemy)
	{
		yield return EnemyCheck(Enemy);
		yield return new WaitForFixedUpdate();
		LBossFirst_Sword.PositionChange(null);
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			StopBattle = false;
		}
		LBossFirst_Sword.PositionChange(null);
	}

	public void TurnEndButtonEnemy()
	{
		if (StopBattle)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills.Find((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack);
			if (skill == null)
			{
				skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
			}
			if (Boss != null)
			{
				BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.instance.ForceAction(skill, Boss, UseButton: true, Debuff: false, Quick: false));
			}
		}
	}
}
