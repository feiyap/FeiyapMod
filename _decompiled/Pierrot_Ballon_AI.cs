using System.Collections.Generic;
using GameDataEditor;

public class Pierrot_Ballon_AI : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		List<Skill> list = new List<Skill>();
		List<BattleEnemy> list2 = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_Ballon)
			{
				list2.Add(enemy);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_BoomBalloon)
			{
				list2.Add(enemy);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_HealBallon)
			{
				list2.Add(enemy);
			}
		}
		if (list2.Count <= 1)
		{
			list.Add(BChar.Skills[0]);
		}
		if (list2.Count >= 1)
		{
			bool flag = false;
			foreach (BattleEnemy item in list2)
			{
				if ((object)item != null && item.istaunt)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(BChar.Skills[2]);
			}
		}
		list.Add(BChar.Skills[1]);
		return list.Random(BChar.GetRandomClass().SkillSelect);
	}
}
