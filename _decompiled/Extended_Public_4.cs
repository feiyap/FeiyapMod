public class Extended_Public_4 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		SP.UseStatus.MyTeam.Draw();
	}
}
