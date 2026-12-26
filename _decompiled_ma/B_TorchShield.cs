public class B_TorchShield : Buff, IP_FogDamageChange
{
	public void FogDamageChange(BattleChar Char, ref int FogDamage)
	{
		if (!base.Usestate_L.IsDead && base.Usestate_L.HP >= 1)
		{
			FogDamage = 0;
		}
	}
}
