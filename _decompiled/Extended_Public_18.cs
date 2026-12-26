public class Extended_Public_18 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.Overload++;
	}
}
