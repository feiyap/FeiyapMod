namespace EItem;

public class VikingsBlood : EquipBase, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (DMG != 0 && Misc.PerToNum(DMG, 15f) >= 1f)
		{
			BChar.Heal(BChar, Misc.PerToNum(DMG, 15f), Cri: false);
		}
	}

	public override void Init()
	{
		PlusPerStat.Damage = 10;
		PlusStat.def = 10f;
		PlusStat.cri = -10f;
		base.Init();
	}
}
