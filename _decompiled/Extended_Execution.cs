using DarkTonic.MasterAudio;

public class Extended_Execution : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 90))
		{
			MasterAudio.PlaySound("Clap");
			if (!(hit as BattleEnemy).Boss)
			{
				hit.HP = 0;
			}
		}
	}
}
