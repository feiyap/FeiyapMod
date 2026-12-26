public class B_DorchiX_P : Buff, IP_DamageTake
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", "5");
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && User.Info.Ally != BChar.Info.Ally && !NODEF)
		{
			User.Damage(BChar, 5, Cri: false, Pain: true);
			SelfDestroy();
		}
	}
}
