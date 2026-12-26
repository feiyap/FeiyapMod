public class Extended_ManaPotion : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.MyTeam.AP++;
		hit.Overload--;
	}
}
