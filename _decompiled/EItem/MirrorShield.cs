using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class MirrorShield : EquipBase, IP_EnemyAwake
{
	public void EnemyAwake(BattleChar Enemy)
	{
		BattleSystem.DelayInputAfter(Del(Enemy));
	}

	private IEnumerator Del(BattleChar Enemy)
	{
		yield return new WaitForFixedUpdate();
		if (!(Enemy != null) || Enemy.IsDead)
		{
			yield break;
		}
		if ((Enemy as BattleEnemy).istaunt)
		{
			foreach (Buff buff in Enemy.Buffs)
			{
				if (buff.BuffData.TauntStat)
				{
					buff?.SelfDestroy();
				}
			}
			yield break;
		}
		Enemy.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, Enemy);
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10;
		PlusPerStat.MaxHP = 20;
		PlusStat.RES_CC = 33f;
	}
}
