using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Phoenix_6_1 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)MySkill.TargetDamage * 0.33f)).ToString());
	}

	public override bool ButtonSelectTerms()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) == 0 || BattleSystem.instance.AllyTeam.AP <= 0)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		PlayData.TSavedata.Phoenix6 = true;
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
		BattleSystem.DelayInputAfter(AllyAttack(BChar, null, FirstShot: true));
	}

	public static IEnumerator EnemyAttack(BattleChar BChar, BattleChar BeforeTarget, bool FirstShot = false)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		if ((FirstShot || !(BeforeTarget == null)) && (!(BeforeTarget != null) || !BeforeTarget.IsDead))
		{
			yield return new WaitForSecondsRealtime(0.3f);
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_6_1_0, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			skill.PlusHit = true;
			BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
	}

	public static IEnumerator AllyAttack(BattleChar BChar, BattleChar BeforeTarget, bool FirstShot = false)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		if ((FirstShot || !(BeforeTarget == null)) && (!(BeforeTarget != null) || !BeforeTarget.IsDead))
		{
			yield return new WaitForSecondsRealtime(0.3f);
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_6_1_0, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			skill.PlusHit = true;
			skill.ExtendedAdd(Skill_Extended.DataToExtendedC("S_Phoenix_6_1_0_ally"));
			BChar.ParticleOut(skill, BChar.MyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
	}
}
