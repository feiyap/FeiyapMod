using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class SkillExtended_TheLight_4 : Skill_Extended, IP_DamageChange
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		PlusSkillStat.Penetration = 100f;
		BattleSystem.DelayInput(Start1());
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Target.HP >= 1)
		{
			return Target.HP - 1;
		}
		return Damage;
	}

	public IEnumerator Start1()
	{
		yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_3).Name, targetlook: true, -2);
		BattleAlly Phoenix = BChar.BattleInfo.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Phoenix);
		if (Phoenix != null)
		{
			yield return BattleText.InstBattleTextAlly_Co(Phoenix, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_3_Phoenix_0).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_3_Phoenix_1).Name, targetlook: true, -1);
			yield return BattleText.InstBattleTextAlly_Co(Phoenix, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_3_Phoenix_2).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
		}
	}
}
