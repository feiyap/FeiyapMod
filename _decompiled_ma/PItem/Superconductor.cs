using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class Superconductor : PassiveItemBase, IP_TurnEndButtonEnemy
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void TurnEndButtonEnemy()
	{
		int num = 10 - BattleSystem.instance.AllyTeam.Skills.Count;
		for (int i = 0; i < num; i++)
		{
			BattleSystem.DelayInputAfter(Damage(2));
		}
	}

	public IEnumerator Damage(int damage)
	{
		yield return new WaitForSeconds(0.07f);
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count >= 1)
		{
			BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Random(BattleRandom.PassiveItem);
			AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Ilya_SnowFlakeEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character).transform.position = battleChar.GetTopPos();
			battleChar.Damage(BattleSystem.instance.DummyChar, damage, Cri: false);
		}
	}
}
