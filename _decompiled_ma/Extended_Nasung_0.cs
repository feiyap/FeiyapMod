public class Extended_Nasung_0 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.Damage(BChar, 500, Cri: true);
	}
}
