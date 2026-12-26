namespace EItem;

public class BeachShawl_SwimDLC : EquipBase, IP_DamageChange_sumoperation, IP_CriPerChange
{
	public void CriPerChange(Skill skill, BattleChar Target, ref float CriPer)
	{
		if (skill.Master == BChar && Target != null && Target.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count == 0)
		{
			CriPer += 33f;
		}
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (Target.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count > 0)
		{
			PlusDamage = (int)((float)Damage * 0.4f);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.dod = 10f;
		PlusStat.hit = 5f;
	}
}
