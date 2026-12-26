public class SkillExtended_ShadowPriest_5 : SkillExtended_ShadowPriest, IP_DamageTake, IP_TurnEnd
{
	public bool Flag;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (BChar.Info.Ally == User.Info.Ally && !User.Dummy)
		{
			Flag = true;
		}
	}

	public override bool Terms()
	{
		return Flag;
	}

	public void TurnEnd()
	{
		Flag = false;
	}
}
