using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class ProgramMaster_Ex : Skill_Extended, IP_TurnEnd
{
	public void TurnEnd()
	{
		int dmg = 16;
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
		{
			if (BattleSystem.instance.AllyList[i].Info.KeyData != GDEItemKeys.Character_Phoenix && !BattleSystem.instance.AllyList[i].BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				list.Add(BattleSystem.instance.AllyList[i]);
			}
		}
		BattleSystem.DelayInput(ShareDamage(dmg, list));
	}

	public IEnumerator ShareDamage(int dmg, List<BattleChar> AllyList)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		int num = dmg / AllyList.Count;
		if (num == 0)
		{
			num = 1;
		}
		foreach (BattleChar Ally in AllyList)
		{
			Ally.Damage(BChar, num, Cri: false, Pain: true);
		}
	}
}
