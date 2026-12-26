using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Samurai_1_S : Buff, IP_Hit, IP_Dodge
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			Counter(SP);
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		Counter(SP);
	}

	public void Counter(SkillParticle SP)
	{
		if (!SP.SkillData.PlusHit && SP.SkillData.CounterEnable && !SP.UseStatus.NullCheck())
		{
			CastingSkill castingSkill = new CastingSkill();
			castingSkill.skill = Skill.TempSkill(GDEItemKeys.Skill_S_Samurai_1_0, BChar, BChar.MyTeam);
			castingSkill.Target = SP.UseStatus;
			castingSkill.Usestate = BChar;
			castingSkill.skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.EnemyCounterAttack(castingSkill));
		}
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
	}
}
