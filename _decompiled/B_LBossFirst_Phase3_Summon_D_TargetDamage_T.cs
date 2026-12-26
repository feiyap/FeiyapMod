using GameDataEditor;

public class B_LBossFirst_Phase3_Summon_D_TargetDamage_T : Buff
{
	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1)
			{
				BattleSystem.instance.EnemyTeam.AliveChars[i].BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_TargetDamage_T_0, BChar);
			}
		}
	}
}
