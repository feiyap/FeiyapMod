public class Extended_TheDeath : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit is BattleEnemy)
		{
			BattleEnemy battleEnemy = hit as BattleEnemy;
			if (!battleEnemy.Boss)
			{
				battleEnemy.Damage(BattleSystem.instance.DummyChar, 9999, false, true);
			}
		}
	}
}
