using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_BattleClose : DialogueEvent
{
	[SerializeField]
	public string EnemyKey;

	public override string returnName()
	{
		return "[전투] 적 클로즈업 : " + EnemyKey;
	}

	public override IEnumerator EventOn()
	{
		if (BattleSystem.instance != null)
		{
			BattleChar actingA = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == EnemyKey);
			BattleSystem.instance.BattleCameraLook(actingA);
		}
		return base.EventOn();
	}
}
