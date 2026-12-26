namespace EItem;

public class PyonHammer : EquipBase, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		PlusStat.HEALTaken = 25f;
		PlusStat.DMGTaken = -20f;
		PlusStat.hit = 5f;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
		{
			PlusDamage = (int)((float)Damage * 0.4f);
		}
	}
}
