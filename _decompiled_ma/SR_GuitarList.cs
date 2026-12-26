using GameDataEditor;

public class SR_GuitarList : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		bool flag = false;
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.BuffFind(GDEItemKeys.Buff_B_GuitarList_1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return BChar.Skills[0];
		}
		return BChar.Skills[1];
	}
}
