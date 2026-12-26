using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillEn_Hein_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsHeal)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!MySkill.FreeUse)
		{
			Skill skill = MySkill.CloneSkill();
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.PlusSkillPerFinal.Heal = -50;
			skill.ExtendedAdd(skill_Extended);
			skill.NotCount = true;
			skill.AP = 0;
			skill.Counting = -99;
			BattleSystem.DelayInputAfter(PassiveAttack(skill, Targets[0]));
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
	}

	public IEnumerator PassiveAttack(Skill AttackSkill, BattleChar Target)
	{
		yield return new WaitForSeconds(0.2f);
		if (!Target.IsDead)
		{
			yield return BattleSystem.instance.ForceAction(AttackSkill, Target, UseButton: false, Debuff: false, Quick: true);
		}
		else if (Target.Info.Ally)
		{
			yield return BattleSystem.instance.ForceAction(AttackSkill, BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: true);
		}
		else
		{
			yield return BattleSystem.instance.ForceAction(AttackSkill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: true);
		}
	}
}
