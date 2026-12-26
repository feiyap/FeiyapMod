using GameDataEditor;

public class B_Armor_0_S : Buff, IP_Hit, IP_Dodge
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar && SP.UseStatus.Info.Ally != BChar.Info.Ally && SP.SkillData.CounterEnable)
		{
			CastingSkill castingSkill = new CastingSkill();
			castingSkill.skill = Skill.TempSkill(GDEItemKeys.Skill_S_Armor_1, BChar, BChar.MyTeam);
			castingSkill.Target = SP.UseStatus;
			castingSkill.Usestate = BChar;
			castingSkill.skill.PlusHit = true;
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyCounterAttack(castingSkill));
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && SP.SkillData.CounterEnable)
		{
			CastingSkill castingSkill = new CastingSkill();
			castingSkill.skill = Skill.TempSkill(GDEItemKeys.Skill_S_Armor_1, BChar, BChar.MyTeam);
			castingSkill.Target = SP.UseStatus;
			castingSkill.Usestate = BChar;
			castingSkill.skill.PlusHit = true;
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyCounterAttack(castingSkill));
		}
	}
}
