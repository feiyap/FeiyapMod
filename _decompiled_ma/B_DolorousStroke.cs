public class B_DolorousStroke : Buff, IP_Hit, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if ((SP.SkillData.IsDamage || SP.SkillData.IsHeal) && Cri)
		{
			SelfDestroy();
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if ((SP.SkillData.IsDamage || SP.SkillData.IsHeal) && Cri)
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.cri = 10 * base.StackNum;
		PlusStat.crihit = 10 * base.StackNum;
		PlusStat.PlusCriDmg = 25 * base.StackNum;
	}
}
