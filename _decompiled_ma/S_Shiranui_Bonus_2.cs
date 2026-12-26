using System.Collections;
using UnityEngine;

public class S_Shiranui_Bonus_2 : S_Shiranui_BonusBase
{
	public override IEnumerator Del(BattleChar bc, bool NOHP)
	{
		yield return new WaitForFixedUpdate();
		if (NOHP)
		{
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				aliveChar.BuffAdd("B_Shiranui_Bonus_2", BattleSystem.instance.DummyChar);
			}
			yield break;
		}
		bc.BuffAdd("B_Shiranui_Bonus_2", BattleSystem.instance.DummyChar);
	}
}
