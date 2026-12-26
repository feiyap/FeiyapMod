using GameDataEditor;

public class B_LBossFirst_Phase3_Summon_D_Stun_T_0 : Buff, IP_Dead
{
	public void Dead()
	{
		if (!BattleEvent_LBFirst.StopBattle)
		{
			BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 70);
		}
	}
}
