using System.Collections.Generic;
using GameDataEditor;

public class Extended_Pierrot_Ballon_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<BattleEnemy> list = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_Ballon)
			{
				list.Add(enemy);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_BoomBalloon)
			{
				list.Add(enemy);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_HealBallon)
			{
				list.Add(enemy);
			}
		}
		foreach (BattleEnemy item in list)
		{
			item.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
		}
	}
}
