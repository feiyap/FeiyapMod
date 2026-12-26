using System.Collections.Generic;
using GameDataEditor;

public class P_Control : Passive_Char, IP_PlayerTurn_EnemyAfter
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void PlayerTurn_EnemyAfter()
	{
		if (BattleSystem.instance.EnemyList.Count == 0)
		{
			return;
		}
		bool flag = false;
		List<BattleEnemy> list = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Boss)
			{
				flag = true;
			}
			if (enemy.SkillQueue.Count != 0)
			{
				list.Add(enemy);
			}
		}
		if (flag)
		{
			if (list.Count != 0)
			{
				list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
			}
		}
		else
		{
			if (list.Count == 0)
			{
				return;
			}
			int num = 1;
			BattleEnemy battleEnemy = list.Random(BChar.GetRandomClass().Main);
			foreach (BattleEnemy item in list)
			{
				if (item.SkillQueue[0].CastSpeed > num)
				{
					battleEnemy = item;
					num = item.SkillQueue[0].CastSpeed;
				}
			}
			battleEnemy.BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
	}
}
