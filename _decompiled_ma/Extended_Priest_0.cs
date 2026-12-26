public class Extended_Priest_0 : PriestPBase
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (PassiveDraw && hit != SP.UseStatus)
		{
			if (DMG >= 1)
			{
				BChar.Heal(BChar, (float)DMG / 2f, Cri: false);
			}
			else
			{
				BChar.Heal(BChar, (float)Heal / 2f, Cri: false);
			}
		}
	}
}
