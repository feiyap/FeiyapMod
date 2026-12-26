namespace EItem;

public class ShadowDagger : EquipBase, IP_DamageChange_sumoperation
{
	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (!Target.Info.Ally && (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null))
		{
			PlusDamage = (int)((float)Damage * 0.5f);
		}
	}

	public override void Init()
	{
		base.Init();
	}
}
