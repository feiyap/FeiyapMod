public class B_Lian_11_T : Buff, IP_DamageChange
{
	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null)
		{
			Cri = true;
		}
		return Damage;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = 15f;
		PlusStat.Strength = true;
	}
}
