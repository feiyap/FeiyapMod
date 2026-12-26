namespace EItem;

public class FoxOrb_0 : EquipBase, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (Misc.IsFemale(BChar.Info.KeyData) && DMG != 0 && Misc.PerToNum(DMG, 20f) >= 1f)
		{
			BChar.Heal(BChar, Misc.PerToNum(DMG, 20f), Cri: false);
		}
	}

	public override void Init()
	{
		PlusPerStat.MaxHP = -20;
		PlusPerStat.Damage = 20;
		PlusStat.dod = 9f;
		PlusStat.Penetration = 25f;
		PlusStat.hit = 4f;
		base.Init();
	}
}
