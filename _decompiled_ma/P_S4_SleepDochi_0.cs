using GameDataEditor;

public class P_S4_SleepDochi_0 : Buff
{
	private BattleChar Summoner;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Summoner == null)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S4_Summoner)
				{
					Summoner = enemy;
					break;
				}
			}
		}
		if (Summoner != null && !Summoner.BuffFind(GDEItemKeys.Buff_B_Common_Protection_Enemy))
		{
			Summoner.BuffAdd(GDEItemKeys.Buff_B_Common_Protection_Enemy, BChar);
		}
	}
}
