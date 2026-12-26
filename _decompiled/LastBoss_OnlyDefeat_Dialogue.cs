using GameDataEditor;

public class LastBoss_OnlyDefeat_Dialogue : EnemyComponent
{
	public Dialogue OnlyDefeat_BattleStart;

	public Dialogue OnlyDefeat_Turn1;

	public Dialogue OnlyDefeat_LastTurn;

	public void DialogueEnd()
	{
		P_LBossFirst_OnlyDefeat p_LBossFirst_OnlyDefeat = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.BuffReturn(GDEItemKeys.Buff_P_LBossFirst_OnlyDefeat) != null)
			{
				p_LBossFirst_OnlyDefeat = aliveChar.BuffReturn(GDEItemKeys.Buff_P_LBossFirst_OnlyDefeat) as P_LBossFirst_OnlyDefeat;
			}
		}
		if (p_LBossFirst_OnlyDefeat != null)
		{
			p_LBossFirst_OnlyDefeat.IsEnd = true;
		}
	}
}
