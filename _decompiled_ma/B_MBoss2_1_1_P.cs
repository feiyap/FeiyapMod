using GameDataEditor;

public class B_MBoss2_1_1_P : Buff, IP_Dead
{
	public void Dead()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Boss)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_MBoss2_1_2, BChar);
			}
		}
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_MBoss2_1_3, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
	}
}
