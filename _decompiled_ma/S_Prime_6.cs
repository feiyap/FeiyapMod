public class S_Prime_6 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (!MySkill.FreeUse && MySkill.UsedApNum >= 1 && hit is BattleEnemy)
		{
			BattleEnemy battleEnemy = hit as BattleEnemy;
			if (battleEnemy.SkillQueue.Count != 0 && (battleEnemy.SkillQueue[0].CastSpeed == 0 || battleEnemy.SkillQueue[0].CastSpeed == 1 || battleEnemy.SkillQueue[0].CastSpeed >= 9))
			{
				BattleSystem.instance.AllyTeam.AP += MySkill.UsedApNum;
			}
		}
	}
}
