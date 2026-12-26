using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class WaterBomb : PassiveItemBase, IP_APChanged
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void APChanged(int OldValue, int NewValue, bool NewTurnRecover)
	{
		if (!NewTurnRecover && NewValue > OldValue)
		{
			int num = NewValue - OldValue;
			for (int i = 0; i < num; i++)
			{
				BattleSystem.DelayInput(Del());
			}
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForSeconds(0.1f);
		Skill skill = Skill.TempSkill("S_WaterBomb", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		skill.FreeUse = true;
		skill.PlusHit = true;
		if (BattleSystem.instance.EnemyList.Count != 0)
		{
			BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(skill, BattleSystem.instance.EnemyList.Random());
		}
	}
}
