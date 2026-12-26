public class SkillExtended_PharosHighPriest_0 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.Heal(BChar, DMG, Cri: false);
		}
	}
}
