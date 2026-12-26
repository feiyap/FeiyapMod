public class S_Heal100Per : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.Heal(SP.UseStatus, (int)Misc.PerToNum(100f, hit.GetStat.maxhp), Cri: false);
	}
}
