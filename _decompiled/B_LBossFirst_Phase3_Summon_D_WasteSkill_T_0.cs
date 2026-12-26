public class B_LBossFirst_Phase3_Summon_D_WasteSkill_T_0 : Buff, IP_Dead
{
	public void Dead()
	{
		if (!BattleEvent_LBFirst.StopBattle && BattleSystem.instance.AllyTeam.Skills.Count >= 1)
		{
			BattleSystem.instance.AllyTeam.Skills[0].Delete();
		}
	}
}
