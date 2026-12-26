using System.Collections.Generic;
using GameDataEditor;

public class P_Guard_LifeShare : Buff, IP_HPChange, IP_DeadAfter, IP_PlayerTurn
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != Char && enemy.BuffFind(GDEItemKeys.Buff_P_Guard_LifeShare))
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
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && enemy.BuffFind(GDEItemKeys.Buff_P_Guard_LifeShare))
			{
				list.Add(enemy);
			}
		}
		foreach (BattleChar item in list)
		{
			item.Dead();
		}
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum != 1)
		{
			return;
		}
		int num = 0;
		if (BattleSystem.instance.GetBattleValue<BV_LifeShare>() == null)
		{
			int num2 = 0;
			foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
			{
				if (enemy.BuffFind(GDEItemKeys.Buff_P_Guard_LifeShare))
				{
					num2 += enemy.GetStat.maxhp;
					num++;
				}
			}
			BattleSystem.instance.BattleValues.Add(new BV_LifeShare
			{
				linkMaxHps = num2,
				count = num
			});
		}
		int linkMaxHps = BattleSystem.instance.GetBattleValue<BV_LifeShare>().linkMaxHps;
		int count = BattleSystem.instance.GetBattleValue<BV_LifeShare>().count;
		PlusStat.maxhp = linkMaxHps / count - BChar.GetStat.maxhp;
	}
}
