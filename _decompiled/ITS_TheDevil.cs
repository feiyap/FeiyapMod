public class ITS_TheDevil : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit is BattleEnemy)
		{
			BattleEnemy battleEnemy = hit as BattleEnemy;
			if (!battleEnemy.Boss)
			{
				battleEnemy.Damage(battleEnemy.BattleInfo.DummyChar, battleEnemy.Info.Hp, false, true, true);
			}
		}
	}
}
