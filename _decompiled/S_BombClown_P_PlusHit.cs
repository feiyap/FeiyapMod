using DarkTonic.MasterAudio;

public class S_BombClown_P_PlusHit : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		if (Misc.RandomPer(100, 50))
		{
			MasterAudio.PlaySound("BombClown_Kill1");
		}
		else
		{
			MasterAudio.PlaySound("BombClown_Kill0");
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit.HP <= 0 && !BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound)
		{
			MasterAudio.PlaySound("BombClown_1");
			BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound = true;
		}
	}
}
