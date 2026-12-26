using GameDataEditor;

public class B_LBossFirst_Summons_Taunt : Buff, IP_DeadAfter
{
	private Buff Taunt;

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if ((aliveChar as BattleEnemy).Boss)
			{
				Taunt = aliveChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
				break;
			}
		}
	}

	public void DeadAfter()
	{
		if (Taunt != null)
		{
			Taunt.SelfDestroy();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i] != BChar && !BattleSystem.instance.EnemyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_LBossFirst_Summons_Taunt_Shield))
			{
				BattleSystem.instance.EnemyTeam.AliveChars[i].BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Summons_Taunt_Shield, BChar);
			}
		}
	}
}
