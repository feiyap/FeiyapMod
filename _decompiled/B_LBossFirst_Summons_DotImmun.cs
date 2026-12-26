using GameDataEditor;

public class B_LBossFirst_Summons_DotImmun : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (!BattleSystem.instance.EnemyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_LBossFirst_Summons_DotImmun_Ally))
			{
				BattleSystem.instance.EnemyTeam.AliveChars[i].BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Summons_DotImmun_Ally, BChar);
			}
		}
	}
}
