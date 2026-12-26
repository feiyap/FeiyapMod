using GameDataEditor;

public class P_S2_MainBoss_1 : Buff, IP_HPChange, IP_DeadAfter
{
	public override void Init()
	{
		base.Init();
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != Char && (enemy.BuffFind(GDEItemKeys.Buff_B_S2_MainBoss_1_Left_P) || enemy.BuffFind(GDEItemKeys.Buff_B_S2_MainBoss_1_Right_P)))
			{
				enemy.Info.Hp = Char.HP;
				if (enemy.Info.Hp == 0)
				{
					enemy.Dead();
				}
			}
		}
	}

	public void DeadAfter()
	{
		BattleChar battleChar = null;
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && (enemy.BuffFind(GDEItemKeys.Buff_B_S2_MainBoss_1_Left_P) || enemy.BuffFind(GDEItemKeys.Buff_B_S2_MainBoss_1_Right_P)))
			{
				battleChar = enemy;
				break;
			}
		}
		if (battleChar != null)
		{
			battleChar.Dead();
		}
	}
}
