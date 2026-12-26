using GameDataEditor;
using UnityEngine;

public class B_S4_King_minion_0_0_T : Buff, IP_TurnEnd, IP_Awake
{
	private BattleEnemy MainEnemy;

	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
	}

	public void TurnEnd()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_S4_King_minion_0_0_T, base.Usestate_L);
		if (base.StackNum >= 4)
		{
			BChar.Dead();
			MainEnemy.Dead();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainEnemy == null)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S4_King_minion_0)
				{
					MainEnemy = enemy;
				}
			}
		}
		if (MainEnemy != null && MainEnemy.IsDead)
		{
			SelfDestroy();
		}
		if (base.StackNum == 3)
		{
			BE.GetComponent<Animator>().SetBool("Warning", value: true);
		}
	}

	public void Awake()
	{
		if (base.StackNum == 1 && MainEnemy == null)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S4_King_minion_0));
		}
	}
}
