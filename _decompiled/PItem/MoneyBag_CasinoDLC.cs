namespace PItem;

public class MoneyBag_CasinoDLC : PassiveItemBase, IP_DamageChange_sumoperation
{
	private float Rate => (float)(PlayData.Gold / 200) * 0.01f;

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		PlusDamage = (int)(Rate * (float)Damage);
	}
}
