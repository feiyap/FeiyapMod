using System.Collections.Generic;

public class P_S4_MagicDochi : Buff, IP_SkillUse_PlayerTeam_BuffOnly
{
	public void SkillUsePlayer_Buff(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.FreeUse && !SkillD.PlusHit)
		{
			CastingSkill castingSkill = new CastingSkill();
			castingSkill.skill = BChar.Skills[1];
			castingSkill.skill.FreeUse = true;
			castingSkill.Target = (BChar as BattleEnemy).Ai.TargetSelect(castingSkill.skill)[0];
			castingSkill.Usestate = BChar;
			castingSkill.skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.EnemyCounterAttack(castingSkill));
		}
	}
}
