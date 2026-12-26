using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Extended_Witch_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (SaveManager.Difficalty == 2)
		{
			switch (RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 3))
			{
			case 0:
				BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Witch_S1));
				break;
			case 1:
				BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Witch_S2));
				break;
			case 2:
				BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Witch_S3));
				break;
			}
		}
		else
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Witch_S1));
		}
	}

	public IEnumerator BuffInput()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy != BChar)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_Witch_0_S_T, BChar);
			}
		}
		yield return null;
	}
}
