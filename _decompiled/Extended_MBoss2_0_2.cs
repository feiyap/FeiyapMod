using System.Collections.Generic;
using GameDataEditor;

public class Extended_MBoss2_0_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		((BChar as BattleEnemy).Ai as AI_MBoss2_0_0).Ready++;
		if (BattleSystem.instance.EnemyList.Count <= 1)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_MBoss2_0_Summons));
		}
	}
}
