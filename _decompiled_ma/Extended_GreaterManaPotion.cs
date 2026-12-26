public class Extended_GreaterManaPotion : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.MyTeam.AP += 2;
		hit.Overload--;
	}
}
