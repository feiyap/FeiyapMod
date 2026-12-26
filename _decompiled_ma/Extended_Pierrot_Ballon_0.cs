using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Pierrot_Ballon_0 : Skill_Extended
{
	private Pierrot_Ballon_AI MyAI;

	public override void Init()
	{
		base.Init();
		MyAI = (BChar as BattleEnemy).Ai as Pierrot_Ballon_AI;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (MyAI == null)
		{
			MyAI = (BChar as BattleEnemy).Ai as Pierrot_Ballon_AI;
		}
		List<string> list = new List<string>();
		list.Add(GDEItemKeys.Enemy_S2_Ballon);
		list.Add(GDEItemKeys.Enemy_S2_BoomBalloon);
		list.Add(GDEItemKeys.Enemy_S2_HealBallon);
		List<BattleEnemy> list2 = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_Ballon)
			{
				list2.Add(enemy);
				list.Remove(GDEItemKeys.Enemy_S2_Ballon);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_BoomBalloon)
			{
				list2.Add(enemy);
				list.Remove(GDEItemKeys.Enemy_S2_BoomBalloon);
			}
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_HealBallon)
			{
				list2.Add(enemy);
				list.Remove(GDEItemKeys.Enemy_S2_HealBallon);
			}
		}
		Vector3 localPosition = (BChar as BattleEnemy).CharObject.transform.localPosition;
		if (list2.Count == 0)
		{
			localPosition += new Vector3(-3f, 1f, -0.5f);
		}
		else if (list2.Count >= 1)
		{
			localPosition += new Vector3(3f, 1f, -0.5f);
		}
		if (list.Count != 0)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(list.Random(BChar.GetRandomClass().Main)));
		}
	}
}
