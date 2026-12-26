using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class Extended_Joey_7_7 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(BChar.GetStat.HIT_CC + 100f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Effect());
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		List<BattleChar> list = BattleSystem.instance.EnemyTeam.AliveChars.FindAll((BattleChar bc) => !bc.BuffFind(GDEItemKeys.Buff_B_Common_Rest));
		if (list.Count == 0)
		{
			list = BattleSystem.instance.EnemyTeam.AliveChars;
		}
		int count = list.Count;
		if (count <= 0)
		{
			yield break;
		}
		if (count == 1)
		{
			list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 100);
			list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 100);
		}
		if (count < 2)
		{
			yield break;
		}
		List<int> list2 = Enumerable.Range(0, count).ToList();
		for (int num = 0; num < 2; num++)
		{
			int num2 = list2.Random(BChar.GetRandomClass().Main);
			list2.Remove(num2);
			if (list[num2] != null && !list[num2].IsDead)
			{
				list[num2].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 100);
			}
		}
	}
}
