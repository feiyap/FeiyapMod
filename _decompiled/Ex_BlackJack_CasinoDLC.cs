public class Ex_BlackJack_CasinoDLC : Skill_Extended, IP_DamageChange_sumoperation
{
	private int allAp;

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			num += skill.AP;
		}
		allAp = num;
		if (allAp < 7)
		{
			PlusDamage = (int)((float)Damage * ((float)allAp * 0.1f));
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			num += skill.AP;
		}
		allAp = num;
	}
}
