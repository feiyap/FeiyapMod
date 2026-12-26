namespace EItem;

public class ShieldBreaker_Spear : EquipBase, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		PlusStat.Penetration = 20f;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
		{
			PlusDamage = (int)((float)Damage * 0.33f);
		}
	}
}
