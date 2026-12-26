using GameDataEditor;

public class Ally_Protection : Buff, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && !enemy.BuffFind(GDEItemKeys.Buff_B_Pharos_Tanker_P_1))
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_Pharos_Tanker_P_1, BChar);
			}
		}
	}

	public override void TurnUpdate()
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && !enemy.BuffFind(GDEItemKeys.Buff_B_Pharos_Tanker_P_1))
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_Pharos_Tanker_P_1, BChar);
			}
		}
	}
}
