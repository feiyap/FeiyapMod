public class ITS_TheAngel : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		_ = hit is BattleAlly;
	}
}
